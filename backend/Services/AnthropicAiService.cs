using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using AiDoctorAssistant.Api.DTOs;

namespace AiDoctorAssistant.Api.Services;

// Real implementation that calls the Anthropic Messages API directly with
// HttpClient + System.Text.Json - both part of the base class library, so
// this needs no NuGet SDK to compile. It activates automatically once
// Anthropic:ApiKey is set (appsettings.Development.json, user-secrets, or
// the ANTHROPIC_API_KEY environment variable) - see Program.cs.
public class AnthropicAiService : IAiService
{
    private readonly HttpClient _http;
    private readonly string _model;
    private const string ApiUrl = "https://api.anthropic.com/v1/messages";

    public AnthropicAiService(HttpClient http, IConfiguration config)
    {
        _http = http;
        var apiKey = config["Anthropic:ApiKey"]
            ?? Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY")
            ?? throw new InvalidOperationException("Anthropic:ApiKey is not configured.");

        _model = config["Anthropic:Model"] ?? "claude-sonnet-4-6";

        _http.DefaultRequestHeaders.Clear();
        _http.DefaultRequestHeaders.Add("x-api-key", apiKey);
        _http.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");
        _http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public async Task<DocumentExtractionResult> ExtractFromDocumentAsync(string rawText, string fileName)
    {
        var prompt =
            $"Extract structured medical measurements from this document text as JSON only " +
            $"(no prose, no markdown fences). Schema: " +
            "{{\"summary\": string, \"values\": [{{\"label\": string, \"value\": string, " +
            "\"unit\": string|null, \"referenceRange\": string|null, \"date\": string|null}}]}}\n\n" +
            $"Document '{fileName}':\n{rawText}";

        var json = await CallClaudeAsync(AiSafetyPolicy.SystemPrompt, prompt);

        try
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            var summary = root.GetProperty("summary").GetString() ?? "";
            var values = new List<ExtractedValue>();
            if (root.TryGetProperty("values", out var arr))
            {
                foreach (var v in arr.EnumerateArray())
                {
                    DateOnly? date = null;
                    if (v.TryGetProperty("date", out var d) && d.ValueKind == JsonValueKind.String
                        && DateOnly.TryParse(d.GetString(), out var parsedDate))
                        date = parsedDate;

                    values.Add(new ExtractedValue(
                        v.GetProperty("label").GetString() ?? "",
                        v.GetProperty("value").GetString() ?? "",
                        v.TryGetProperty("unit", out var u) ? u.GetString() : null,
                        v.TryGetProperty("referenceRange", out var r) ? r.GetString() : null,
                        date));
                }
            }
            return new DocumentExtractionResult(summary, values);
        }
        catch (Exception)
        {
            // Model didn't return clean JSON - fall back to treating the whole
            // response as a plain-text summary rather than losing the answer.
            return new DocumentExtractionResult(json, new List<ExtractedValue>());
        }
    }

    public async Task<AskAiResponse> AnswerQuestionAsync(string question, PatientContext context)
    {
        var contextText = BuildContextText(context);
        var prompt = $"Patient record data:\n{contextText}\n\nPatient's question: {question}";

        var answer = await CallClaudeAsync(AiSafetyPolicy.SystemPrompt, prompt);

        var sourceIds = context.Documents.Select(d => d.Id).ToList();
        return new AskAiResponse(answer, sourceIds, AiSafetyPolicy.Disclaimer);
    }

    public async Task<GenerateReportResponse> GenerateAppointmentReportAsync(PatientContext context)
    {
        var contextText = BuildContextText(context);
        var prompt =
            "Using ONLY the patient data below, produce a one-page pre-appointment summary as JSON only " +
            "(no prose, no markdown fences). Schema: {{\"summary\": string, \"keyPoints\": string[], " +
            "\"questionsForDoctor\": string[]}}\n\n" + contextText;

        var json = await CallClaudeAsync(AiSafetyPolicy.SystemPrompt, prompt);

        try
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            var summary = root.GetProperty("summary").GetString() ?? "";
            var keyPoints = root.GetProperty("keyPoints").EnumerateArray()
                .Select(x => x.GetString() ?? "").ToList();
            var questions = root.GetProperty("questionsForDoctor").EnumerateArray()
                .Select(x => x.GetString() ?? "").ToList();
            return new GenerateReportResponse(summary, keyPoints, questions, AiSafetyPolicy.Disclaimer);
        }
        catch (Exception)
        {
            return new GenerateReportResponse(json, new List<string>(), new List<string>(), AiSafetyPolicy.Disclaimer);
        }
    }

    private static string BuildContextText(PatientContext context)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Patient: {context.Patient.FullName}, DOB {context.Patient.DateOfBirth}");
        sb.AppendLine("Timeline events:");
        foreach (var e in context.Events.OrderBy(e => e.EventDate))
            sb.AppendLine($"- {e.EventDate}: {e.Label} = {e.Value}{e.Unit} (range {e.ReferenceRange ?? "n/a"})" +
                          (e.IsOutOfRange ? " [OUT OF RANGE]" : ""));
        sb.AppendLine("Medications:");
        foreach (var m in context.Medications)
            sb.AppendLine($"- {m.DrugName} {m.Dose} {m.Frequency}, from {m.StartDate}" +
                          (m.EndDate.HasValue ? $" to {m.EndDate}" : " (ongoing)"));
        return sb.ToString();
    }

    private async Task<string> CallClaudeAsync(string system, string userMessage)
    {
        var body = new
        {
            model = _model,
            max_tokens = 1024,
            system,
            messages = new[] { new { role = "user", content = userMessage } }
        };

        var content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
        var response = await _http.PostAsync(ApiUrl, content);
        var responseBody = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException($"Anthropic API error {response.StatusCode}: {responseBody}");

        using var doc = JsonDocument.Parse(responseBody);
        var textBlock = doc.RootElement.GetProperty("content")
            .EnumerateArray()
            .FirstOrDefault(b => b.GetProperty("type").GetString() == "text");

        return textBlock.ValueKind != JsonValueKind.Undefined
            ? textBlock.GetProperty("text").GetString() ?? ""
            : "";
    }
}

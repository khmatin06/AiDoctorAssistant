using System.Text.RegularExpressions;
using AiDoctorAssistant.Api.DTOs;

namespace AiDoctorAssistant.Api.Services;

// Rule-based stand-in for a real LLM. It's intentionally simple, but it
// does real work: regex extraction of "Label: value unit (range)" lines,
// keyword-matched trend lookups across the timeline, and a templated
// appointment summary. This is what runs when no API key is configured,
// so the app is fully demoable without any external AI account.
public class MockAiService : IAiService
{
    // Matches lines like: "Total Cholesterol: 5.8 mmol/L (3.0 - 5.0)"
    // Requires a colon separator (not a bare hyphen) so date lines like
    // "Lab Report 2025-01-10" are never mistaken for a label:value pair.
    private static readonly Regex ValueLineRegex = new(
        @"^\s*(?<label>[A-Za-z][A-Za-z0-9 /]*?)\s*:\s*(?<value>[\d.]+)\s*(?<unit>[A-Za-z%/µμ]+)?\s*(?:\((?<range>[^)]+)\))?\s*$",
        RegexOptions.Multiline | RegexOptions.Compiled);

    private static readonly Regex DateRegex = new(
        @"\b(\d{4}-\d{2}-\d{2})\b", RegexOptions.Compiled);

    public Task<DocumentExtractionResult> ExtractFromDocumentAsync(string rawText, string fileName)
    {
        var values = new List<ExtractedValue>();
        DateOnly? date = null;

        var dateMatch = DateRegex.Match(rawText);
        if (dateMatch.Success && DateOnly.TryParse(dateMatch.Groups[1].Value, out var parsed))
            date = parsed;

        foreach (Match m in ValueLineRegex.Matches(rawText))
        {
            values.Add(new ExtractedValue(
                Label: m.Groups["label"].Value.Trim(),
                Value: m.Groups["value"].Value.Trim(),
                Unit: m.Groups["unit"].Success ? m.Groups["unit"].Value.Trim() : null,
                ReferenceRange: m.Groups["range"].Success ? m.Groups["range"].Value.Trim() : null,
                Date: date));
        }

        var summary = values.Count > 0
            ? $"Extracted {values.Count} measurement(s) from '{fileName}': " +
              string.Join(", ", values.Select(v => $"{v.Label} = {v.Value}{v.Unit}"))
            : $"No structured lab values were recognised in '{fileName}'. " +
              "It has been stored as free text and can still be searched and summarised.";

        return Task.FromResult(new DocumentExtractionResult(summary, values));
    }

    public Task<AskAiResponse> AnswerQuestionAsync(string question, PatientContext context)
    {
        var lowerQ = question.ToLowerInvariant();

        // Match on individual significant words in the label ("cholesterol" should
        // match a label of "Total Cholesterol"), not just an exact substring of the
        // whole label - patients rarely phrase questions using the full lab name.
        var matchedLabel = context.Events
            .Select(e => e.Label)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault(label => label.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Any(word => word.Length >= 4 && lowerQ.Contains(word.ToLowerInvariant())));

        string answer;
        var sourceIds = new List<Guid>();

        if (matchedLabel != null)
        {
            var series = context.Events
                .Where(e => e.Label.Equals(matchedLabel, StringComparison.OrdinalIgnoreCase))
                .OrderBy(e => e.EventDate)
                .ToList();

            sourceIds = series.Where(e => e.SourceDocumentId.HasValue)
                .Select(e => e.SourceDocumentId!.Value).Distinct().ToList();

            if (series.Count == 0)
            {
                answer = $"I don't have any recorded values for '{matchedLabel}' yet. " +
                          "Upload a report that includes it and I can track it over time.";
            }
            else
            {
                var trend = string.Join(" -> ", series.Select(e => $"{e.EventDate}: {e.Value}{e.Unit}"));
                var direction = series.Count >= 2 &&
                    double.TryParse(series.First().Value, out var first) &&
                    double.TryParse(series.Last().Value, out var last)
                        ? (last > first ? "an upward trend" : last < first ? "a downward trend" : "no significant change")
                        : "not enough data points for a trend";

                answer = $"Here's what your records show for {matchedLabel}: {trend}. " +
                          $"Overall this looks like {direction}. " +
                          (series.Any(e => e.IsOutOfRange)
                              ? "Some of these values fell outside the reference range on the report - "
                              : "All recorded values were within the reference range on the report - ") +
                          "worth raising with your doctor either way, since reference ranges vary by lab.";
            }
        }
        else if (lowerQ.Contains("medication") || lowerQ.Contains("drug") || lowerQ.Contains("prescri"))
        {
            answer = context.Medications.Count == 0
                ? "I don't have any medications on file for you yet."
                : "Your recorded medications: " + string.Join("; ",
                    context.Medications.Select(m =>
                        $"{m.DrugName} {m.Dose} ({m.Frequency}), started {m.StartDate}" +
                        (m.EndDate.HasValue ? $" to {m.EndDate}" : ", ongoing")));
        }
        else if (lowerQ.Contains("question") && lowerQ.Contains("doctor"))
        {
            answer = BuildDoctorQuestions(context);
        }
        else
        {
            answer = "I can answer questions about specific values in your history " +
                     "(e.g. \"when did my cholesterol start increasing?\"), your medications, " +
                     "or suggest questions to ask your doctor. I couldn't match this question " +
                     "to a specific value in your records yet - try naming the test or medication directly, " +
                     "or connect a real language model for open-ended questions (see appsettings.json).";
        }

        return Task.FromResult(new AskAiResponse(answer, sourceIds, AiSafetyPolicy.Disclaimer));
    }

    public Task<GenerateReportResponse> GenerateAppointmentReportAsync(PatientContext context)
    {
        var keyPoints = new List<string>();

        var byLabel = context.Events.GroupBy(e => e.Label, StringComparer.OrdinalIgnoreCase);
        foreach (var group in byLabel)
        {
            var ordered = group.OrderBy(e => e.EventDate).ToList();
            var latest = ordered.Last();
            keyPoints.Add($"{latest.Label}: latest value {latest.Value}{latest.Unit} on {latest.EventDate}" +
                          (latest.IsOutOfRange ? " (outside reference range)" : ""));
        }

        if (context.Medications.Count > 0)
        {
            keyPoints.Add("Current medications: " + string.Join(", ",
                context.Medications.Where(m => m.EndDate == null).Select(m => $"{m.DrugName} {m.Dose}")));
        }

        var summary = $"{context.Patient.FullName} has {context.Documents.Count} document(s) on file " +
                       $"spanning {context.Events.Select(e => e.EventDate).DefaultIfEmpty().Min()} to " +
                       $"{context.Events.Select(e => e.EventDate).DefaultIfEmpty().Max()}, with " +
                       $"{keyPoints.Count} tracked measurement(s)/medication group(s).";

        return Task.FromResult(new GenerateReportResponse(
            summary,
            keyPoints,
            BuildDoctorQuestions(context).Split('\n').Where(l => l.Trim().Length > 0).ToList(),
            AiSafetyPolicy.Disclaimer));
    }

    private static string BuildDoctorQuestions(PatientContext context)
    {
        var outOfRange = context.Events.Where(e => e.IsOutOfRange)
            .Select(e => e.Label).Distinct().ToList();

        var lines = new List<string>();
        if (outOfRange.Count > 0)
            lines.Add($"- My {string.Join(" and ", outOfRange)} showed as outside range recently - what does that mean for me?");
        if (context.Medications.Any(m => m.EndDate == null))
            lines.Add("- Should any of my current medications or doses be reviewed given my recent results?");
        lines.Add("- Are there any tests I should repeat or add at my next visit?");
        lines.Add("- Is there anything in my history that I should be tracking more closely at home?");

        return string.Join("\n", lines);
    }
}

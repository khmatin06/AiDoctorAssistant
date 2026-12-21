using AiDoctorAssistant.Api.DTOs;

namespace AiDoctorAssistant.Api.Services;

// Everything the "AI" layer of the app can do. Two implementations exist:
//   - MockAiService: rule-based, deterministic, zero external calls.
//     Runs out of the box, good for demos / offline dev.
//   - AnthropicAiService: real calls to the Anthropic Messages API.
//     Activates automatically once an API key is present in config.
//
// Controllers never know or care which one is active.
public interface IAiService
{
    Task<DocumentExtractionResult> ExtractFromDocumentAsync(string rawText, string fileName);
    Task<AskAiResponse> AnswerQuestionAsync(string question, PatientContext context);
    Task<GenerateReportResponse> GenerateAppointmentReportAsync(PatientContext context);
}

// Safety rules every AI implementation must bake into its prompts/output.
// A medical assistant that confidently invents things is worse than none.
public static class AiSafetyPolicy
{
    public const string SystemPrompt =
        "You are a medical INFORMATION assistant inside a personal health record app. " +
        "You help a patient understand their own historical medical documents and data. " +
        "Strict rules: " +
        "1) Never provide a diagnosis or tell the user what disease they have. " +
        "2) Never recommend a specific dose or change to medication. " +
        "3) Always ground answers only in the provided patient data - do not invent values. " +
        "4) If the data doesn't answer the question, say so plainly. " +
        "5) Always close with a short reminder to discuss findings with a licensed clinician. " +
        "6) Explain medical terms in plain language a non-expert can understand.";

    public const string Disclaimer =
        "This is not medical advice and is not a diagnosis. It's a summary of your own " +
        "records to help you prepare for a conversation with a licensed clinician.";
}

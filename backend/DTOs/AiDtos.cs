namespace AiDoctorAssistant.Api.DTOs;

public record ExtractedValue(string Label, string Value, string? Unit, string? ReferenceRange, DateOnly? Date);

public record DocumentExtractionResult(string Summary, List<ExtractedValue> Values);

public record AskAiRequest(Guid PatientId, string Question);

public record AskAiResponse(string Answer, List<Guid> SourceDocumentIds, string Disclaimer);

public record UploadDocumentRequest(Guid PatientId, string FileName, string DocumentType, string RawText);

public record GenerateReportResponse(string Summary, List<string> KeyPoints, List<string> QuestionsForDoctor, string Disclaimer);

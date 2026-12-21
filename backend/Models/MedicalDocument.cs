namespace AiDoctorAssistant.Api.Models;

public enum DocumentType
{
    LabReport,
    Prescription,
    DoctorNote,
    ImagingReport,
    Other
}

public enum ProcessingStatus
{
    Pending,
    Processed,
    Failed
}

// A document the patient uploaded (PDF, scan, or pasted text).
// Raw file bytes are NOT stored in the DB in a real deployment -
// they'd go to encrypted object storage (e.g. S3/Azure Blob) with only
// the reference + extracted text kept here. See docs/PRIVACY.md.
public class MedicalDocument
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PatientId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public DocumentType Type { get; set; } = DocumentType.Other;
    public DateTime UploadedAtUtc { get; set; } = DateTime.UtcNow;
    public ProcessingStatus Status { get; set; } = ProcessingStatus.Pending;

    // Raw extracted text from the document (OCR / text extraction result)
    public string ExtractedText { get; set; } = string.Empty;

    // AI-generated plain-language summary of this specific document
    public string? AiSummary { get; set; }
}

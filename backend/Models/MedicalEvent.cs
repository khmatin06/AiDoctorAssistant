namespace AiDoctorAssistant.Api.Models;

// A single structured data point extracted from a document, e.g.
// "Total Cholesterol: 5.8 mmol/L on 2026-01-10". This is what powers
// the timeline view and lets the AI answer trend questions
// ("when did my cholesterol start increasing?").
public class MedicalEvent
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PatientId { get; set; }
    public Guid? SourceDocumentId { get; set; }

    public DateOnly EventDate { get; set; }
    public string Category { get; set; } = string.Empty;   // e.g. "Blood Test", "Diagnosis"
    public string Label { get; set; } = string.Empty;       // e.g. "Total Cholesterol"
    public string? Value { get; set; }                      // e.g. "5.8"
    public string? Unit { get; set; }                        // e.g. "mmol/L"
    public string? ReferenceRange { get; set; }               // e.g. "3.0 - 5.0"
    public bool IsOutOfRange { get; set; }
    public string? Notes { get; set; }
}

public class Medication
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PatientId { get; set; }
    public string DrugName { get; set; } = string.Empty;
    public string? Dose { get; set; }
    public string? Frequency { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public string? PrescribedFor { get; set; }
}

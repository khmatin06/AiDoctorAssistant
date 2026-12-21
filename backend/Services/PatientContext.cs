using AiDoctorAssistant.Api.Models;

namespace AiDoctorAssistant.Api.Services;

// Bundles everything the AI needs to answer a question about one patient.
// Building this in one place keeps every AI entry point (chat, report,
// document summary) grounded in the same real data - never free-floating.
public class PatientContext
{
    public required Patient Patient { get; init; }
    public required List<MedicalDocument> Documents { get; init; }
    public required List<MedicalEvent> Events { get; init; }
    public required List<Medication> Medications { get; init; }
}

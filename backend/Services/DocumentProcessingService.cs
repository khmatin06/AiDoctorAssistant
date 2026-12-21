using AiDoctorAssistant.Api.Models;
using AiDoctorAssistant.Api.Repositories;

namespace AiDoctorAssistant.Api.Services;

// Orchestrates what happens after a document is uploaded:
// run extraction -> store extracted values as timeline events -> mark processed.
// This is deliberately separate from IAiService: the AI does extraction,
// this service decides what the app *does* with the result.
public class DocumentProcessingService
{
    private readonly IAiService _ai;
    private readonly IMedicalDocumentRepository _documents;
    private readonly IMedicalEventRepository _events;

    public DocumentProcessingService(
        IAiService ai,
        IMedicalDocumentRepository documents,
        IMedicalEventRepository events)
    {
        _ai = ai;
        _documents = documents;
        _events = events;
    }

    public async Task<MedicalDocument> ProcessAsync(MedicalDocument document)
    {
        try
        {
            var result = await _ai.ExtractFromDocumentAsync(document.ExtractedText, document.FileName);
            document.AiSummary = result.Summary;
            document.Status = ProcessingStatus.Processed;

            var events = result.Values.Select(v => new MedicalEvent
            {
                PatientId = document.PatientId,
                SourceDocumentId = document.Id,
                EventDate = v.Date ?? DateOnly.FromDateTime(document.UploadedAtUtc),
                Category = document.Type.ToString(),
                Label = v.Label,
                Value = v.Value,
                Unit = v.Unit,
                ReferenceRange = v.ReferenceRange,
                IsOutOfRange = IsOutOfRange(v.Value, v.ReferenceRange)
            });

            await _events.AddRangeAsync(events);
        }
        catch (Exception ex)
        {
            document.Status = ProcessingStatus.Failed;
            document.AiSummary = $"Processing failed: {ex.Message}";
        }

        await _documents.UpdateAsync(document);
        return document;
    }

    // Simple numeric range check: "3.0 - 5.0" style reference ranges.
    private static bool IsOutOfRange(string value, string? range)
    {
        if (string.IsNullOrWhiteSpace(range) || !double.TryParse(value, out var v)) return false;
        var parts = range.Split('-', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 2) return false;
        if (!double.TryParse(parts[0], out var low) || !double.TryParse(parts[1], out var high)) return false;
        return v < low || v > high;
    }
}

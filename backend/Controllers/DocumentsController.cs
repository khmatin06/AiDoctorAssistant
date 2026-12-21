using AiDoctorAssistant.Api.DTOs;
using AiDoctorAssistant.Api.Models;
using AiDoctorAssistant.Api.Repositories;
using AiDoctorAssistant.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AiDoctorAssistant.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentsController : ControllerBase
{
    private readonly IMedicalDocumentRepository _documents;
    private readonly DocumentProcessingService _processing;

    public DocumentsController(IMedicalDocumentRepository documents, DocumentProcessingService processing)
    {
        _documents = documents;
        _processing = processing;
    }

    // Accepts pasted/extracted text rather than raw binary files - keeps the
    // MVP dependency-free. A production version would accept multipart file
    // uploads and run OCR/PDF-text-extraction (e.g. via a PdfPig or
    // Azure Form Recognizer step) before reaching this point.
    [HttpPost]
    public async Task<ActionResult<MedicalDocument>> Upload(UploadDocumentRequest request)
    {
        if (!Enum.TryParse<DocumentType>(request.DocumentType, true, out var type))
            type = DocumentType.Other;

        var document = new MedicalDocument
        {
            PatientId = request.PatientId,
            FileName = request.FileName,
            Type = type,
            ExtractedText = request.RawText
        };

        await _documents.AddAsync(document);
        var processed = await _processing.ProcessAsync(document);
        return Ok(processed);
    }

    [HttpGet("patient/{patientId:guid}")]
    public async Task<ActionResult<List<MedicalDocument>>> GetForPatient(Guid patientId) =>
        Ok(await _documents.GetByPatientIdAsync(patientId));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<MedicalDocument>> GetById(Guid id)
    {
        var doc = await _documents.GetByIdAsync(id);
        return doc is null ? NotFound() : Ok(doc);
    }
}

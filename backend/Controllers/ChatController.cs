using AiDoctorAssistant.Api.DTOs;
using AiDoctorAssistant.Api.Models;
using AiDoctorAssistant.Api.Repositories;
using AiDoctorAssistant.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AiDoctorAssistant.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    private readonly IAiService _ai;
    private readonly IPatientRepository _patients;
    private readonly IMedicalDocumentRepository _documents;
    private readonly IMedicalEventRepository _events;
    private readonly IMedicationRepository _medications;
    private readonly IChatMessageRepository _chat;

    public ChatController(
        IAiService ai,
        IPatientRepository patients,
        IMedicalDocumentRepository documents,
        IMedicalEventRepository events,
        IMedicationRepository medications,
        IChatMessageRepository chat)
    {
        _ai = ai;
        _patients = patients;
        _documents = documents;
        _events = events;
        _medications = medications;
        _chat = chat;
    }

    [HttpPost("ask")]
    public async Task<ActionResult<AskAiResponse>> Ask(AskAiRequest request)
    {
        var context = await BuildContextAsync(request.PatientId);
        if (context is null) return NotFound("Patient not found.");

        await _chat.AddAsync(new ChatMessage
        {
            PatientId = request.PatientId,
            Role = ChatRole.User,
            Content = request.Question
        });

        var response = await _ai.AnswerQuestionAsync(request.Question, context);

        await _chat.AddAsync(new ChatMessage
        {
            PatientId = request.PatientId,
            Role = ChatRole.Assistant,
            Content = response.Answer,
            SourceDocumentIds = response.SourceDocumentIds
        });

        return Ok(response);
    }

    [HttpGet("history/{patientId:guid}")]
    public async Task<ActionResult<List<ChatMessage>>> History(Guid patientId) =>
        Ok(await _chat.GetByPatientIdAsync(patientId));

    [HttpGet("report/{patientId:guid}")]
    public async Task<ActionResult<GenerateReportResponse>> Report(Guid patientId)
    {
        var context = await BuildContextAsync(patientId);
        if (context is null) return NotFound("Patient not found.");
        return Ok(await _ai.GenerateAppointmentReportAsync(context));
    }

    private async Task<PatientContext?> BuildContextAsync(Guid patientId)
    {
        var patient = await _patients.GetByIdAsync(patientId);
        if (patient is null) return null;

        return new PatientContext
        {
            Patient = patient,
            Documents = await _documents.GetByPatientIdAsync(patientId),
            Events = await _events.GetByPatientIdAsync(patientId),
            Medications = await _medications.GetByPatientIdAsync(patientId)
        };
    }
}

using AiDoctorAssistant.Api.Models;
using AiDoctorAssistant.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace AiDoctorAssistant.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TimelineController : ControllerBase
{
    private readonly IMedicalEventRepository _events;
    private readonly IMedicationRepository _medications;

    public TimelineController(IMedicalEventRepository events, IMedicationRepository medications)
    {
        _events = events;
        _medications = medications;
    }

    [HttpGet("patient/{patientId:guid}")]
    public async Task<ActionResult<List<MedicalEvent>>> GetEvents(Guid patientId) =>
        Ok(await _events.GetByPatientIdAsync(patientId));

    [HttpGet("patient/{patientId:guid}/medications")]
    public async Task<ActionResult<List<Medication>>> GetMedications(Guid patientId) =>
        Ok(await _medications.GetByPatientIdAsync(patientId));

    public record CreateMedicationRequest(
        Guid PatientId, string DrugName, string? Dose, string? Frequency,
        DateOnly StartDate, DateOnly? EndDate, string? PrescribedFor);

    [HttpPost("medications")]
    public async Task<ActionResult<Medication>> AddMedication(CreateMedicationRequest request)
    {
        var medication = new Medication
        {
            PatientId = request.PatientId,
            DrugName = request.DrugName,
            Dose = request.Dose,
            Frequency = request.Frequency,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            PrescribedFor = request.PrescribedFor
        };
        return Ok(await _medications.AddAsync(medication));
    }
}

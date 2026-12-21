using AiDoctorAssistant.Api.Models;
using AiDoctorAssistant.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace AiDoctorAssistant.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientsController : ControllerBase
{
    private readonly IPatientRepository _patients;

    public PatientsController(IPatientRepository patients) => _patients = patients;

    public record CreatePatientRequest(string FullName, DateOnly DateOfBirth, string? Sex, string? Email);

    [HttpPost]
    public async Task<ActionResult<Patient>> Create(CreatePatientRequest request)
    {
        var patient = new Patient
        {
            FullName = request.FullName,
            DateOfBirth = request.DateOfBirth,
            Sex = request.Sex,
            Email = request.Email
        };
        var created = await _patients.AddAsync(patient);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Patient>> GetById(Guid id)
    {
        var patient = await _patients.GetByIdAsync(id);
        return patient is null ? NotFound() : Ok(patient);
    }

    [HttpGet]
    public async Task<ActionResult<List<Patient>>> GetAll() => Ok(await _patients.GetAllAsync());
}

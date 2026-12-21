using System.Collections.Concurrent;
using AiDoctorAssistant.Api.Models;

namespace AiDoctorAssistant.Api.Repositories;

// -----------------------------------------------------------------------
// IN-MEMORY REPOSITORIES
//
// These exist so the whole application runs immediately with zero setup -
// no database server, no connection string, no NuGet restore needed.
// Data lives only for the lifetime of the process.
//
// TO SWITCH TO A REAL DATABASE:
//   1. dotnet add package Microsoft.EntityFrameworkCore.SqlServer
//      (or Npgsql.EntityFrameworkCore.PostgreSQL for Postgres)
//   2. Implement these same interfaces against an EF Core DbContext
//      that maps to the tables in database/schema.sql
//   3. Change the DI registration in Program.cs from
//      AddSingleton<IPatientRepository, InMemoryPatientRepository>()
//      to your new EF-backed implementation - nothing else changes.
// -----------------------------------------------------------------------

public class InMemoryPatientRepository : IPatientRepository
{
    private readonly ConcurrentDictionary<Guid, Patient> _store = new();

    public Task<Patient?> GetByIdAsync(Guid id) =>
        Task.FromResult(_store.TryGetValue(id, out var p) ? p : null);

    public Task<List<Patient>> GetAllAsync() =>
        Task.FromResult(_store.Values.ToList());

    public Task<Patient> AddAsync(Patient patient)
    {
        _store[patient.Id] = patient;
        return Task.FromResult(patient);
    }
}

public class InMemoryMedicalDocumentRepository : IMedicalDocumentRepository
{
    private readonly ConcurrentDictionary<Guid, MedicalDocument> _store = new();

    public Task<MedicalDocument?> GetByIdAsync(Guid id) =>
        Task.FromResult(_store.TryGetValue(id, out var d) ? d : null);

    public Task<List<MedicalDocument>> GetByPatientIdAsync(Guid patientId) =>
        Task.FromResult(_store.Values
            .Where(d => d.PatientId == patientId)
            .OrderByDescending(d => d.UploadedAtUtc)
            .ToList());

    public Task<MedicalDocument> AddAsync(MedicalDocument document)
    {
        _store[document.Id] = document;
        return Task.FromResult(document);
    }

    public Task<MedicalDocument?> UpdateAsync(MedicalDocument document)
    {
        if (!_store.ContainsKey(document.Id)) return Task.FromResult<MedicalDocument?>(null);
        _store[document.Id] = document;
        return Task.FromResult<MedicalDocument?>(document);
    }
}

public class InMemoryMedicalEventRepository : IMedicalEventRepository
{
    private readonly ConcurrentDictionary<Guid, MedicalEvent> _store = new();

    public Task<List<MedicalEvent>> GetByPatientIdAsync(Guid patientId) =>
        Task.FromResult(_store.Values
            .Where(e => e.PatientId == patientId)
            .OrderBy(e => e.EventDate)
            .ToList());

    public Task<List<MedicalEvent>> GetByPatientAndCategoryAsync(Guid patientId, string category) =>
        Task.FromResult(_store.Values
            .Where(e => e.PatientId == patientId &&
                        e.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
            .OrderBy(e => e.EventDate)
            .ToList());

    public Task<MedicalEvent> AddAsync(MedicalEvent evt)
    {
        _store[evt.Id] = evt;
        return Task.FromResult(evt);
    }

    public Task AddRangeAsync(IEnumerable<MedicalEvent> events)
    {
        foreach (var e in events) _store[e.Id] = e;
        return Task.CompletedTask;
    }
}

public class InMemoryMedicationRepository : IMedicationRepository
{
    private readonly ConcurrentDictionary<Guid, Medication> _store = new();

    public Task<List<Medication>> GetByPatientIdAsync(Guid patientId) =>
        Task.FromResult(_store.Values
            .Where(m => m.PatientId == patientId)
            .OrderByDescending(m => m.StartDate)
            .ToList());

    public Task<Medication> AddAsync(Medication medication)
    {
        _store[medication.Id] = medication;
        return Task.FromResult(medication);
    }
}

public class InMemoryChatMessageRepository : IChatMessageRepository
{
    private readonly ConcurrentDictionary<Guid, ChatMessage> _store = new();

    public Task<List<ChatMessage>> GetByPatientIdAsync(Guid patientId) =>
        Task.FromResult(_store.Values
            .Where(c => c.PatientId == patientId)
            .OrderBy(c => c.SentAtUtc)
            .ToList());

    public Task<ChatMessage> AddAsync(ChatMessage message)
    {
        _store[message.Id] = message;
        return Task.FromResult(message);
    }
}

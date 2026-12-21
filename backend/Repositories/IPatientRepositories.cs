using AiDoctorAssistant.Api.Models;

namespace AiDoctorAssistant.Api.Repositories;

public interface IPatientRepository
{
    Task<Patient?> GetByIdAsync(Guid id);
    Task<List<Patient>> GetAllAsync();
    Task<Patient> AddAsync(Patient patient);
}

public interface IMedicalDocumentRepository
{
    Task<MedicalDocument?> GetByIdAsync(Guid id);
    Task<List<MedicalDocument>> GetByPatientIdAsync(Guid patientId);
    Task<MedicalDocument> AddAsync(MedicalDocument document);
    Task<MedicalDocument?> UpdateAsync(MedicalDocument document);
}

public interface IMedicalEventRepository
{
    Task<List<MedicalEvent>> GetByPatientIdAsync(Guid patientId);
    Task<List<MedicalEvent>> GetByPatientAndCategoryAsync(Guid patientId, string category);
    Task<MedicalEvent> AddAsync(MedicalEvent evt);
    Task AddRangeAsync(IEnumerable<MedicalEvent> events);
}

public interface IMedicationRepository
{
    Task<List<Medication>> GetByPatientIdAsync(Guid patientId);
    Task<Medication> AddAsync(Medication medication);
}

public interface IChatMessageRepository
{
    Task<List<ChatMessage>> GetByPatientIdAsync(Guid patientId);
    Task<ChatMessage> AddAsync(ChatMessage message);
}

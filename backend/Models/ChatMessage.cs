namespace AiDoctorAssistant.Api.Models;

public enum ChatRole
{
    User,
    Assistant
}

// One message in a patient's Q&A history with the AI assistant.
// Kept so the timeline of questions ("what should I ask my doctor?")
// is itself reviewable later.
public class ChatMessage
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PatientId { get; set; }
    public ChatRole Role { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime SentAtUtc { get; set; } = DateTime.UtcNow;

    // For assistant messages: which sources (documents/events) the answer
    // was grounded in. Medical AI must show its sources, never just assert.
    public List<Guid> SourceDocumentIds { get; set; } = new();
}

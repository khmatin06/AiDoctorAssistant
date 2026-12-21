namespace AiDoctorAssistant.Api.Models;

// A patient using the app. In a real system this would be linked to an
// authenticated user account (ASP.NET Core Identity / OAuth), but for the
// MVP we keep it simple: one patient record per logical user.
public class Patient
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FullName { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public string? Sex { get; set; }
    public string? Email { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

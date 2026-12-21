using AiDoctorAssistant.Api.Repositories;
using AiDoctorAssistant.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Allow the React dev server (Vite default port 5173) to call this API.
// Tighten this to specific origins before deploying to production.
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://127.0.0.1:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// --- Repositories (in-memory demo implementations; see database/schema.sql
//     and Repositories/InMemoryRepositories.cs for how to swap in real SQL) ---
builder.Services.AddSingleton<IPatientRepository, InMemoryPatientRepository>();
builder.Services.AddSingleton<IMedicalDocumentRepository, InMemoryMedicalDocumentRepository>();
builder.Services.AddSingleton<IMedicalEventRepository, InMemoryMedicalEventRepository>();
builder.Services.AddSingleton<IMedicationRepository, InMemoryMedicationRepository>();
builder.Services.AddSingleton<IChatMessageRepository, InMemoryChatMessageRepository>();

// --- AI service: real Anthropic client if a key is configured, otherwise
//     the deterministic mock so the app always runs. ---
var anthropicKey = builder.Configuration["Anthropic:ApiKey"]
    ?? Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY");

if (!string.IsNullOrWhiteSpace(anthropicKey))
{
    builder.Services.AddHttpClient<IAiService, AnthropicAiService>();
}
else
{
    builder.Services.AddSingleton<IAiService, MockAiService>();
}

builder.Services.AddScoped<DocumentProcessingService>();

var app = builder.Build();

app.UseCors("Frontend");
app.MapControllers();

app.MapGet("/api/health", () => Results.Ok(new
{
    status = "ok",
    aiMode = string.IsNullOrWhiteSpace(anthropicKey) ? "mock" : "anthropic"
}));

app.Run();

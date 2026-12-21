# AI Doctor Assistant

A personal medical-record assistant: upload your reports, see your history as a
timeline, ask questions about your own data, and generate a one-page summary
to bring to your next appointment.

**Stack:** React + TypeScript + Tailwind (frontend) · C# / ASP.NET Core Web API
(backend) · SQL schema included (database) · Anthropic API integration (AI),
with a fully working rule-based fallback so the app runs with zero setup.

```
                User
                 |
        React + TypeScript app  (frontend/, port 5173)
                 |
        ASP.NET Core Web API    (backend/,  port 5000)
                 |
      ------------------------
      |                      |
  In-memory repos       IAiService
  (swap for SQL -       - MockAiService (default, no setup)
   see database/)       - AnthropicAiService (real LLM, needs a key)
```

## Quick start

You need the **.NET 8 SDK** and **Node.js 18+** installed.

### 1. Run the backend

```bash
cd backend
dotnet run
```

Runs on `http://localhost:5000`. On first run it restores zero external
packages (the demo intentionally has no NuGet dependencies), so this works
completely offline. You should see:

```
Now listening on: http://localhost:5000
```

Check it's alive: `curl http://localhost:5000/api/health`

### 2. Run the frontend

In a second terminal:

```bash
cd frontend
npm install
npm run dev
```

Open `http://localhost:5173`. Fill in a name and date of birth to create a
demo patient profile, then:
- **Documents** — paste in report text (there's a "Use sample text" button) and it's parsed automatically
- **Timeline** — see extracted values plotted chronologically, with out-of-range values flagged
- **Ask AI** — ask about a specific test or your medications
- **Appointment Report** — generate a one-page pre-visit summary

## Connecting a real AI model

By default the app runs on `MockAiService` — a deterministic, rule-based
engine that does real extraction and trend analysis without calling any
external API (see `backend/Services/MockAiService.cs`). This is what makes
the whole app work offline out of the box.

To switch on real Claude-powered answers:

1. Get an API key from the [Anthropic Console](https://console.anthropic.com)
2. Add it to `backend/appsettings.Development.json`:
   ```json
   { "Anthropic": { "ApiKey": "sk-ant-..." } }
   ```
   (or set the `ANTHROPIC_API_KEY` environment variable — either works, and
   env vars are the safer choice since `appsettings.Development.json` should
   never be committed with a real key in it)
3. Restart the backend. `GET /api/health` will now report `"aiMode": "anthropic"`,
   and the sidebar in the app shows "Live AI connected".

`AnthropicAiService` (`backend/Services/AnthropicAiService.cs`) calls the
Anthropic Messages API directly over `HttpClient` — no SDK/NuGet package
required, so it builds even in network-restricted environments.

## Connecting a real database

Data currently lives in memory (`backend/Repositories/InMemoryRepositories.cs`)
and resets whenever the backend restarts — deliberately, so there's zero setup
for a demo. `database/schema.sql` has the full relational schema (Patients,
MedicalDocuments, MedicalEvents, Medications, ChatMessages) ready for SQL
Server or PostgreSQL.

To wire up a real database:

```bash
cd backend
dotnet add package Microsoft.EntityFrameworkCore.SqlServer   # or ...PostgreSQL
```

Then implement `IPatientRepository`, `IMedicalDocumentRepository`, etc.
against an EF Core `DbContext` mapped to `database/schema.sql`, and swap the
registrations in `Program.cs` from `AddSingleton<..., InMemory...>()` to your
new implementation. Nothing in the Controllers or Services needs to change —
that's the whole point of the repository interfaces.

## Project structure

```
backend/
  Controllers/     PatientsController, DocumentsController,
                    TimelineController, ChatController
  Models/          Patient, MedicalDocument, MedicalEvent, Medication, ChatMessage
  Repositories/     Interfaces + in-memory implementations
  Services/        IAiService, MockAiService, AnthropicAiService,
                    DocumentProcessingService
  Program.cs       DI wiring, CORS, AI service selection

frontend/
  src/
    api.ts          Backend API client
    types.ts        TypeScript types matching backend DTOs
    components/     Login, Sidebar, Timeline, Documents, AskAi, AppointmentReport

database/
  schema.sql        Full relational schema for a real SQL deployment

docs/
  PRIVACY.md        Notes on what real production hardening requires
```

## What this MVP deliberately does NOT do

Being upfront about the gap between this and a real product:

- **No real auth** — patient profiles are created fresh each session, no login/password/JWT
- **No file uploads** — you paste extracted text rather than uploading a PDF/scan
  (real OCR/PDF-text-extraction is a separate, meaty problem — see docs/PRIVACY.md)
- **No encryption at rest** — data isn't persisted at all yet (in-memory only)
- **No real compliance work** — HIPAA/GDPR-grade handling is a whole project on its own

None of that is hard to *add* on top of this structure — the point of the
layered architecture (Controllers → Services → Repositories, with an
`IAiService` seam) is that each of these can be swapped in without touching
the rest of the app.
# AiDoctorAssistant
# AiDoctorAssistant
# AiDoctorAssistant
# AiDoctorAssistant

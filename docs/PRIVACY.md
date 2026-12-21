# Privacy & Production Hardening Notes

This MVP is a functional demo, not a compliant medical product. Before real
patient data ever touches a system like this, the following need to be in place.

## Data protection

- **Encryption in transit**: TLS on every hop, including between backend and
  database, not just browser-to-backend.
- **Encryption at rest**: database-level (e.g. SQL Server TDE) plus encrypted
  object storage for original document files (never store PDFs/scans as
  unencrypted blobs).
- **Field-level protections**: consider encrypting or tokenizing direct
  identifiers (name, email, DOB) separately from clinical data, so a database
  breach doesn't trivially re-identify records.
- **Secrets management**: API keys (Anthropic, database connection strings)
  belong in a secrets manager (Azure Key Vault, AWS Secrets Manager, etc.),
  never in source control or plain appsettings.json.

## Access control

- Real authentication (OAuth2/OIDC), not the placeholder patient-creation flow
  in this demo.
- Every API call must verify the authenticated user can only access their own
  `PatientId` — this needs to be enforced server-side on every query, not just
  hidden in the UI.
- An audit log: who accessed which patient record, when, and through which
  action. Most healthcare compliance regimes require this as a baseline.

## AI-specific safety

- Every AI response should be traceable to the source document/event it was
  grounded in (`AskAiResponse.SourceDocumentIds` in this codebase is a first
  step toward that).
- Never let the AI state a diagnosis or recommend a medication change — see
  `AiSafetyPolicy.SystemPrompt` in `backend/Services/IAiService.cs` for the
  rules this app already encodes; a production system needs additional
  guardrails (output filtering, human review for high-stakes answers).
- Log AI inputs/outputs for audit and quality review, with the same access
  controls as the rest of the medical data.

## Document ingestion

- Real PDF/scan ingestion needs OCR (for scanned/handwritten documents) and
  structured extraction (for typed reports) — this demo accepts pasted text
  as a stand-in for that pipeline.
- Malformed or malicious file uploads need validation (file type, size limits,
  virus scanning) before processing.

## Regulatory

- Depending on jurisdiction and use case: HIPAA (US), GDPR (EU), or local
  equivalents. This typically requires a Business Associate Agreement with
  any third-party AI/cloud provider handling the data, data residency
  guarantees, and a documented breach-notification process.
- None of this is optional for a real deployment — treat it as part of the
  product, not an afterthought.

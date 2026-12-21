-- =============================================================================
-- AI Doctor Assistant - Database Schema
-- Target: SQL Server (T-SQL). For PostgreSQL: replace UNIQUEIDENTIFIER -> UUID,
-- NVARCHAR -> VARCHAR/TEXT, DATETIME2 -> TIMESTAMP, BIT -> BOOLEAN,
-- NEWID() -> gen_random_uuid(), and GETUTCDATE() -> now().
-- =============================================================================

CREATE TABLE Patients (
    Id              UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    FullName        NVARCHAR(200)   NOT NULL,
    DateOfBirth     DATE            NOT NULL,
    Sex             NVARCHAR(20)    NULL,
    Email           NVARCHAR(200)   NULL,
    CreatedAtUtc    DATETIME2       NOT NULL DEFAULT GETUTCDATE()
);

CREATE TABLE MedicalDocuments (
    Id              UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    PatientId       UNIQUEIDENTIFIER NOT NULL REFERENCES Patients(Id) ON DELETE CASCADE,
    FileName        NVARCHAR(300)   NOT NULL,
    -- Type: 0=LabReport, 1=Prescription, 2=DoctorNote, 3=ImagingReport, 4=Other
    Type            TINYINT         NOT NULL DEFAULT 4,
    UploadedAtUtc   DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    -- Status: 0=Pending, 1=Processed, 2=Failed
    Status          TINYINT         NOT NULL DEFAULT 0,
    -- In production, ExtractedText holds OCR/text-extraction output only;
    -- the original file bytes live in encrypted object storage (S3/Azure Blob),
    -- referenced here by a StorageUrl column (add as needed).
    ExtractedText   NVARCHAR(MAX)   NULL,
    AiSummary       NVARCHAR(MAX)   NULL
);
CREATE INDEX IX_MedicalDocuments_PatientId ON MedicalDocuments(PatientId);

CREATE TABLE MedicalEvents (
    Id                UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    PatientId         UNIQUEIDENTIFIER NOT NULL REFERENCES Patients(Id) ON DELETE CASCADE,
    SourceDocumentId  UNIQUEIDENTIFIER NULL REFERENCES MedicalDocuments(Id) ON DELETE SET NULL,
    EventDate         DATE            NOT NULL,
    Category          NVARCHAR(100)   NOT NULL,
    Label             NVARCHAR(200)   NOT NULL,
    Value             NVARCHAR(100)   NULL,
    Unit              NVARCHAR(50)    NULL,
    ReferenceRange    NVARCHAR(100)   NULL,
    IsOutOfRange      BIT             NOT NULL DEFAULT 0,
    Notes             NVARCHAR(1000)  NULL
);
CREATE INDEX IX_MedicalEvents_PatientId_Label ON MedicalEvents(PatientId, Label);
CREATE INDEX IX_MedicalEvents_PatientId_EventDate ON MedicalEvents(PatientId, EventDate);

CREATE TABLE Medications (
    Id              UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    PatientId       UNIQUEIDENTIFIER NOT NULL REFERENCES Patients(Id) ON DELETE CASCADE,
    DrugName        NVARCHAR(200)   NOT NULL,
    Dose            NVARCHAR(100)   NULL,
    Frequency       NVARCHAR(100)   NULL,
    StartDate       DATE            NOT NULL,
    EndDate         DATE            NULL,
    PrescribedFor   NVARCHAR(300)   NULL
);
CREATE INDEX IX_Medications_PatientId ON Medications(PatientId);

CREATE TABLE ChatMessages (
    Id                  UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    PatientId           UNIQUEIDENTIFIER NOT NULL REFERENCES Patients(Id) ON DELETE CASCADE,
    -- Role: 0=User, 1=Assistant
    Role                TINYINT         NOT NULL,
    Content             NVARCHAR(MAX)   NOT NULL,
    SentAtUtc           DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    -- Comma-separated GUIDs of source documents this answer was grounded in.
    -- Normalize into a join table (ChatMessageSources) if you need to query by source.
    SourceDocumentIds   NVARCHAR(MAX)   NULL
);
CREATE INDEX IX_ChatMessages_PatientId ON ChatMessages(PatientId);

-- =============================================================================
-- Notes on production hardening (see docs/PRIVACY.md for the full checklist):
--   * Encrypt at rest (TDE / disk encryption) and in transit (TLS everywhere).
--   * Column-level encryption or a separate secure store for anything
--     directly identifying (Email, FullName) - consider tokenizing PatientId
--     in application logs.
--   * Row-level security / strict application-layer checks so a patient's
--     JWT can only ever query rows matching their own PatientId.
--   * Audit table (who accessed which patient's record, when) is mandatory
--     for most healthcare compliance regimes.
-- =============================================================================

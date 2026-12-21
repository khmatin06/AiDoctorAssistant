export interface Patient {
  id: string;
  fullName: string;
  dateOfBirth: string;
  sex?: string | null;
  email?: string | null;
  createdAtUtc: string;
}

export interface MedicalDocument {
  id: string;
  patientId: string;
  fileName: string;
  type: number; // 0=LabReport 1=Prescription 2=DoctorNote 3=ImagingReport 4=Other
  uploadedAtUtc: string;
  status: number; // 0=Pending 1=Processed 2=Failed
  extractedText: string;
  aiSummary?: string | null;
}

export interface MedicalEvent {
  id: string;
  patientId: string;
  sourceDocumentId?: string | null;
  eventDate: string;
  category: string;
  label: string;
  value?: string | null;
  unit?: string | null;
  referenceRange?: string | null;
  isOutOfRange: boolean;
  notes?: string | null;
}

export interface Medication {
  id: string;
  patientId: string;
  drugName: string;
  dose?: string | null;
  frequency?: string | null;
  startDate: string;
  endDate?: string | null;
  prescribedFor?: string | null;
}

export interface ChatMessage {
  id: string;
  patientId: string;
  role: number; // 0=User 1=Assistant
  content: string;
  sentAtUtc: string;
  sourceDocumentIds: string[];
}

export interface AskAiResponse {
  answer: string;
  sourceDocumentIds: string[];
  disclaimer: string;
}

export interface GenerateReportResponse {
  summary: string;
  keyPoints: string[];
  questionsForDoctor: string[];
  disclaimer: string;
}

export const DOCUMENT_TYPES = ["LabReport", "Prescription", "DoctorNote", "ImagingReport", "Other"] as const;
export type DocumentTypeName = (typeof DOCUMENT_TYPES)[number];

export function documentTypeLabel(type: number): string {
  return DOCUMENT_TYPES[type] ?? "Other";
}

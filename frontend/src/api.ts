import type {
  Patient,
  MedicalDocument,
  MedicalEvent,
  Medication,
  ChatMessage,
  AskAiResponse,
  GenerateReportResponse,
} from "./types";

const BASE_URL = "http://localhost:5000/api";

async function request<T>(path: string, options?: RequestInit): Promise<T> {
  const res = await fetch(`${BASE_URL}${path}`, {
    headers: { "Content-Type": "application/json" },
    ...options,
  });
  if (!res.ok) {
    const text = await res.text().catch(() => "");
    throw new Error(`Request to ${path} failed (${res.status}): ${text}`);
  }
  return res.json() as Promise<T>;
}

export const api = {
  health: () => request<{ status: string; aiMode: string }>("/health"),

  createPatient: (data: { fullName: string; dateOfBirth: string; sex?: string; email?: string }) =>
    request<Patient>("/patients", { method: "POST", body: JSON.stringify(data) }),

  getPatients: () => request<Patient[]>("/patients"),

  uploadDocument: (data: { patientId: string; fileName: string; documentType: string; rawText: string }) =>
    request<MedicalDocument>("/documents", { method: "POST", body: JSON.stringify(data) }),

  getDocuments: (patientId: string) => request<MedicalDocument[]>(`/documents/patient/${patientId}`),

  getTimeline: (patientId: string) => request<MedicalEvent[]>(`/timeline/patient/${patientId}`),

  getMedications: (patientId: string) => request<Medication[]>(`/timeline/patient/${patientId}/medications`),

  addMedication: (data: {
    patientId: string;
    drugName: string;
    dose?: string;
    frequency?: string;
    startDate: string;
    endDate?: string | null;
    prescribedFor?: string;
  }) => request<Medication>("/timeline/medications", { method: "POST", body: JSON.stringify(data) }),

  askAi: (patientId: string, question: string) =>
    request<AskAiResponse>("/chat/ask", { method: "POST", body: JSON.stringify({ patientId, question }) }),

  getChatHistory: (patientId: string) => request<ChatMessage[]>(`/chat/history/${patientId}`),

  getReport: (patientId: string) => request<GenerateReportResponse>(`/chat/report/${patientId}`),
};

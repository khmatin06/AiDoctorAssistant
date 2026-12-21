import { useEffect, useState } from "react";
import { api } from "../api";
import type { MedicalDocument, Patient } from "../types";
import { DOCUMENT_TYPES, documentTypeLabel } from "../types";
import { EmptyState } from "./Timeline";

interface Props {
  patient: Patient;
  onDocumentAdded: () => void;
}

const SAMPLE_TEXT = `Lab Report 2026-05-02
Total Cholesterol: 5.6 mmol/L (3.0-5.0)
Fasting Glucose: 5.2 mmol/L (3.9-5.6)
Hemoglobin: 14.1 g/dL (13.0-17.0)`;

export default function Documents({ patient, onDocumentAdded }: Props) {
  const [documents, setDocuments] = useState<MedicalDocument[]>([]);
  const [loading, setLoading] = useState(true);
  const [showForm, setShowForm] = useState(false);
  const [fileName, setFileName] = useState("");
  const [docType, setDocType] = useState<string>("LabReport");
  const [rawText, setRawText] = useState("");
  const [submitting, setSubmitting] = useState(false);

  function load() {
    setLoading(true);
    api.getDocuments(patient.id).then(setDocuments).finally(() => setLoading(false));
  }

  useEffect(load, [patient.id]);

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    if (!fileName.trim() || !rawText.trim()) return;
    setSubmitting(true);
    try {
      await api.uploadDocument({ patientId: patient.id, fileName, documentType: docType, rawText });
      setFileName("");
      setRawText("");
      setShowForm(false);
      load();
      onDocumentAdded();
    } catch {
      alert("Upload failed - check that the backend is running.");
    } finally {
      setSubmitting(false);
    }
  }

  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <p className="text-sm" style={{ color: "var(--color-ink-soft)" }}>
          {documents.length} document{documents.length === 1 ? "" : "s"} on file
        </p>
        <button
          onClick={() => setShowForm((s) => !s)}
          className="rounded-lg px-3.5 py-2 text-sm font-medium text-white hover:opacity-90"
          style={{ backgroundColor: "var(--color-ink)" }}
        >
          {showForm ? "Cancel" : "Upload document"}
        </button>
      </div>

      {showForm && (
        <form
          onSubmit={handleSubmit}
          className="rounded-xl border p-5 space-y-4"
          style={{ borderColor: "var(--color-line)", backgroundColor: "var(--color-surface)" }}
        >
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="block text-sm font-medium mb-1.5">File name</label>
              <input
                value={fileName}
                onChange={(e) => setFileName(e.target.value)}
                placeholder="bloodtest_2026-05-02.pdf"
                className="w-full rounded-lg border px-3 py-2 text-sm outline-none"
                style={{ borderColor: "var(--color-line)" }}
              />
            </div>
            <div>
              <label className="block text-sm font-medium mb-1.5">Document type</label>
              <select
                value={docType}
                onChange={(e) => setDocType(e.target.value)}
                className="w-full rounded-lg border px-3 py-2 text-sm outline-none bg-white"
                style={{ borderColor: "var(--color-line)" }}
              >
                {DOCUMENT_TYPES.map((t) => (
                  <option key={t} value={t}>
                    {t}
                  </option>
                ))}
              </select>
            </div>
          </div>

          <div>
            <div className="flex items-center justify-between mb-1.5">
              <label className="block text-sm font-medium">Document text</label>
              <button
                type="button"
                onClick={() => setRawText(SAMPLE_TEXT)}
                className="text-xs underline"
                style={{ color: "var(--color-teal)" }}
              >
                Use sample text
              </button>
            </div>
            <textarea
              value={rawText}
              onChange={(e) => setRawText(e.target.value)}
              rows={6}
              placeholder="Paste the report text here (in a full version, PDF/image text would be extracted automatically)"
              className="w-full rounded-lg border px-3 py-2 text-sm outline-none font-mono"
              style={{ borderColor: "var(--color-line)" }}
            />
            <p className="text-xs mt-1.5" style={{ color: "var(--color-ink-soft)" }}>
              Format values as "Label: number unit (low-high)" per line to have them tracked on the timeline.
            </p>
          </div>

          <button
            type="submit"
            disabled={submitting}
            className="rounded-lg px-4 py-2 text-sm font-medium text-white hover:opacity-90 disabled:opacity-50"
            style={{ backgroundColor: "var(--color-teal)" }}
          >
            {submitting ? "Processing..." : "Upload & analyse"}
          </button>
        </form>
      )}

      {loading ? (
        <p className="text-sm" style={{ color: "var(--color-ink-soft)" }}>Loading documents...</p>
      ) : documents.length === 0 ? (
        <EmptyState
          title="No documents yet"
          body="Upload a lab report, prescription, or doctor's note to start building your medical timeline."
        />
      ) : (
        <div className="space-y-3">
          {documents.map((doc) => (
            <div key={doc.id} className="rounded-xl border p-4" style={{ borderColor: "var(--color-line)" }}>
              <div className="flex items-center justify-between">
                <p className="text-sm font-medium">{doc.fileName}</p>
                <span
                  className="text-xs px-2 py-0.5 rounded-full"
                  style={{ backgroundColor: "var(--color-teal-soft)", color: "var(--color-teal)" }}
                >
                  {documentTypeLabel(doc.type)}
                </span>
              </div>
              {doc.aiSummary && (
                <p className="text-sm mt-2" style={{ color: "var(--color-ink-soft)" }}>
                  {doc.aiSummary}
                </p>
              )}
              <p className="text-xs mt-2" style={{ color: "var(--color-ink-soft)" }}>
                Uploaded {new Date(doc.uploadedAtUtc).toLocaleDateString()}
              </p>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}

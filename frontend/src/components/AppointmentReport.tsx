import { useEffect, useState } from "react";
import { api } from "../api";
import type { GenerateReportResponse, Patient } from "../types";

interface Props {
  patient: Patient;
}

export default function AppointmentReport({ patient }: Props) {
  const [report, setReport] = useState<GenerateReportResponse | null>(null);
  const [loading, setLoading] = useState(true);

  function load() {
    setLoading(true);
    api.getReport(patient.id).then(setReport).finally(() => setLoading(false));
  }

  useEffect(load, [patient.id]);

  if (loading) return <p className="text-sm" style={{ color: "var(--color-ink-soft)" }}>Generating summary...</p>;
  if (!report) return null;

  return (
    <div className="max-w-2xl">
      <div className="flex items-center justify-between mb-4">
        <p className="text-xs uppercase tracking-wide" style={{ color: "var(--color-ink-soft)" }}>
          Ready to print or share before your visit
        </p>
        <button
          onClick={load}
          className="text-xs rounded-lg border px-3 py-1.5 hover:bg-[var(--color-teal-soft)]"
          style={{ borderColor: "var(--color-line)" }}
        >
          Regenerate
        </button>
      </div>

      <div className="rounded-xl border p-6 space-y-6" style={{ borderColor: "var(--color-line)", backgroundColor: "var(--color-surface)" }}>
        <div>
          <h2 className="font-display text-lg mb-2" style={{ fontFamily: "var(--font-display)" }}>
            {patient.fullName} — Appointment Summary
          </h2>
          <p className="text-sm" style={{ color: "var(--color-ink-soft)" }}>
            {report.summary}
          </p>
        </div>

        {report.keyPoints.length > 0 && (
          <div>
            <h3 className="text-sm font-medium mb-2">Key points</h3>
            <ul className="space-y-1.5">
              {report.keyPoints.map((p, i) => (
                <li key={i} className="text-sm flex gap-2">
                  <span style={{ color: "var(--color-teal)" }}>·</span>
                  {p}
                </li>
              ))}
            </ul>
          </div>
        )}

        {report.questionsForDoctor.length > 0 && (
          <div>
            <h3 className="text-sm font-medium mb-2">Questions to bring up</h3>
            <ul className="space-y-1.5">
              {report.questionsForDoctor.map((q, i) => (
                <li key={i} className="text-sm flex gap-2">
                  <span style={{ color: "var(--color-teal)" }}>·</span>
                  {q.replace(/^-\s*/, "")}
                </li>
              ))}
            </ul>
          </div>
        )}

        <p className="text-xs pt-4 border-t" style={{ borderColor: "var(--color-line)", color: "var(--color-ink-soft)" }}>
          {report.disclaimer}
        </p>
      </div>
    </div>
  );
}

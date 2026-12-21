import { useEffect, useState } from "react";
import { api } from "../api";
import type { MedicalEvent, Medication, Patient } from "../types";

interface Props {
  patient: Patient;
}

export default function Timeline({ patient }: Props) {
  const [events, setEvents] = useState<MedicalEvent[]>([]);
  const [medications, setMedications] = useState<Medication[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    let cancelled = false;
    setLoading(true);
    Promise.all([api.getTimeline(patient.id), api.getMedications(patient.id)])
      .then(([ev, meds]) => {
        if (!cancelled) {
          setEvents(ev);
          setMedications(meds);
        }
      })
      .finally(() => !cancelled && setLoading(false));
    return () => {
      cancelled = true;
    };
  }, [patient.id]);

  if (loading) return <p className="text-sm" style={{ color: "var(--color-ink-soft)" }}>Loading timeline...</p>;

  if (events.length === 0) {
    return (
      <EmptyState
        title="No timeline data yet"
        body="Upload a lab report or other document with measurements in the Documents tab, and they'll appear here as a tracked history."
      />
    );
  }

  const grouped = groupByLabel(events);

  return (
    <div className="space-y-8">
      {grouped.map(([label, series]) => (
        <div key={label}>
          <h3 className="text-sm font-medium mb-3">{label}</h3>
          <div className="relative pl-5">
            <div className="absolute left-[7px] top-1 bottom-1 w-px" style={{ backgroundColor: "var(--color-line)" }} />
            <div className="space-y-4">
              {series.map((e) => (
                <div key={e.id} className="relative flex items-start gap-3">
                  <div
                    className="absolute -left-5 top-1 h-3 w-3 rounded-full border-2"
                    style={{
                      borderColor: e.isOutOfRange ? "var(--color-rust)" : "var(--color-teal)",
                      backgroundColor: "var(--color-surface)",
                    }}
                  />
                  <div className="flex-1 flex items-baseline justify-between">
                    <div>
                      <span className="text-sm font-medium">
                        {e.value}
                        {e.unit}
                      </span>
                      {e.referenceRange && (
                        <span className="text-xs ml-2" style={{ color: "var(--color-ink-soft)" }}>
                          range {e.referenceRange}
                        </span>
                      )}
                      {e.isOutOfRange && (
                        <span
                          className="text-xs ml-2 px-1.5 py-0.5 rounded"
                          style={{ backgroundColor: "var(--color-rust-soft)", color: "var(--color-rust)" }}
                        >
                          Outside range
                        </span>
                      )}
                    </div>
                    <span className="text-xs shrink-0" style={{ color: "var(--color-ink-soft)" }}>
                      {e.eventDate}
                    </span>
                  </div>
                </div>
              ))}
            </div>
          </div>
        </div>
      ))}

      {medications.length > 0 && (
        <div>
          <h3 className="text-sm font-medium mb-3">Medications</h3>
          <div className="space-y-2">
            {medications.map((m) => (
              <div
                key={m.id}
                className="rounded-lg border px-4 py-3 flex items-center justify-between"
                style={{ borderColor: "var(--color-line)" }}
              >
                <div>
                  <p className="text-sm font-medium">
                    {m.drugName} {m.dose}
                  </p>
                  <p className="text-xs mt-0.5" style={{ color: "var(--color-ink-soft)" }}>
                    {m.frequency} {m.prescribedFor && `· for ${m.prescribedFor}`}
                  </p>
                </div>
                <span className="text-xs" style={{ color: "var(--color-ink-soft)" }}>
                  {m.startDate} {m.endDate ? `– ${m.endDate}` : "– ongoing"}
                </span>
              </div>
            ))}
          </div>
        </div>
      )}
    </div>
  );
}

function groupByLabel(events: MedicalEvent[]): [string, MedicalEvent[]][] {
  const map = new Map<string, MedicalEvent[]>();
  for (const e of events) {
    const key = e.label;
    if (!map.has(key)) map.set(key, []);
    map.get(key)!.push(e);
  }
  for (const list of map.values()) list.sort((a, b) => a.eventDate.localeCompare(b.eventDate));
  return Array.from(map.entries());
}

export function EmptyState({ title, body }: { title: string; body: string }) {
  return (
    <div className="rounded-xl border border-dashed px-6 py-12 text-center" style={{ borderColor: "var(--color-line)" }}>
      <p className="text-sm font-medium">{title}</p>
      <p className="text-sm mt-1.5 max-w-sm mx-auto" style={{ color: "var(--color-ink-soft)" }}>
        {body}
      </p>
    </div>
  );
}

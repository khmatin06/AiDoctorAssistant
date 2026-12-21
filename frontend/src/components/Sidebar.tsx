import type { Patient } from "../types";

export type Tab = "timeline" | "documents" | "ask" | "report";

interface Props {
  patient: Patient;
  activeTab: Tab;
  onTabChange: (tab: Tab) => void;
  aiMode: string;
}

const TABS: { id: Tab; label: string; hint: string }[] = [
  { id: "timeline", label: "Timeline", hint: "Test results over time" },
  { id: "documents", label: "Documents", hint: "Upload & review reports" },
  { id: "ask", label: "Ask AI", hint: "Questions about your history" },
  { id: "report", label: "Appointment Report", hint: "One-page summary" },
];

export default function Sidebar({ patient, activeTab, onTabChange, aiMode }: Props) {
  const initials = patient.fullName
    .split(" ")
    .map((p) => p[0])
    .slice(0, 2)
    .join("")
    .toUpperCase();

  return (
    <aside
      className="w-64 shrink-0 border-r flex flex-col justify-between h-screen sticky top-0"
      style={{ borderColor: "var(--color-line)", backgroundColor: "var(--color-surface)" }}
    >
      <div>
        <div className="p-5 border-b" style={{ borderColor: "var(--color-line)" }}>
          <div className="flex items-center gap-2.5">
            <div
              className="h-8 w-8 rounded-full flex items-center justify-center text-sm font-medium"
              style={{ backgroundColor: "var(--color-teal-soft)", color: "var(--color-teal)" }}
            >
              +
            </div>
            <div>
              <p className="text-sm font-medium leading-none" style={{ fontFamily: "var(--font-display)" }}>
                Doctor Assistant
              </p>
            </div>
          </div>
        </div>

        <nav className="p-3 space-y-1">
          {TABS.map((tab) => (
            <button
              key={tab.id}
              onClick={() => onTabChange(tab.id)}
              className="w-full text-left rounded-lg px-3 py-2.5 transition-colors"
              style={{
                backgroundColor: activeTab === tab.id ? "var(--color-teal-soft)" : "transparent",
                color: activeTab === tab.id ? "var(--color-teal)" : "var(--color-ink)",
              }}
            >
              <p className="text-sm font-medium">{tab.label}</p>
              <p className="text-xs mt-0.5" style={{ color: "var(--color-ink-soft)" }}>
                {tab.hint}
              </p>
            </button>
          ))}
        </nav>
      </div>

      <div className="p-4 border-t space-y-3" style={{ borderColor: "var(--color-line)" }}>
        <div
          className="flex items-center gap-1.5 rounded-lg px-2.5 py-1.5 text-xs w-fit"
          style={{
            backgroundColor: aiMode === "anthropic" ? "var(--color-teal-soft)" : "var(--color-paper)",
            color: aiMode === "anthropic" ? "var(--color-teal)" : "var(--color-ink-soft)",
          }}
          title={aiMode === "anthropic" ? "Connected to a real language model" : "Running on rule-based demo logic"}
        >
          <span className="h-1.5 w-1.5 rounded-full" style={{ backgroundColor: "currentColor" }} />
          {aiMode === "anthropic" ? "Live AI connected" : "Demo AI mode"}
        </div>

        <div className="flex items-center gap-2.5">
          <div
            className="h-8 w-8 rounded-full flex items-center justify-center text-xs font-medium"
            style={{ backgroundColor: "var(--color-ink)", color: "white" }}
          >
            {initials}
          </div>
          <div className="min-w-0">
            <p className="text-sm font-medium truncate">{patient.fullName}</p>
            <p className="text-xs truncate" style={{ color: "var(--color-ink-soft)" }}>
              DOB {patient.dateOfBirth}
            </p>
          </div>
        </div>
      </div>
    </aside>
  );
}

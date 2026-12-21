import { useEffect, useState } from "react";
import { api } from "./api";
import type { Patient } from "./types";
import Login from "./components/Login";
import Sidebar, { type Tab } from "./components/Sidebar";
import Timeline from "./components/Timeline";
import Documents from "./components/Documents";
import AskAi from "./components/AskAi";
import AppointmentReport from "./components/AppointmentReport";

function App() {
  const [patient, setPatient] = useState<Patient | null>(null);
  const [tab, setTab] = useState<Tab>("timeline");
  const [aiMode, setAiMode] = useState("mock");
  const [refreshKey, setRefreshKey] = useState(0);
  const [backendReachable, setBackendReachable] = useState<boolean | null>(null);

  useEffect(() => {
    api
      .health()
      .then((h) => {
        setAiMode(h.aiMode);
        setBackendReachable(true);
      })
      .catch(() => setBackendReachable(false));
  }, []);

  if (backendReachable === false) {
    return (
      <div className="min-h-screen flex items-center justify-center px-4">
        <div className="max-w-sm text-center">
          <p className="text-sm font-medium">Can't reach the backend</p>
          <p className="text-sm mt-2" style={{ color: "var(--color-ink-soft)" }}>
            Make sure the ASP.NET Core API is running on <code>http://localhost:5000</code> (
            <code>dotnet run</code> from the <code>backend</code> folder), then refresh this page.
          </p>
        </div>
      </div>
    );
  }

  if (!patient) {
    return <Login onLogin={setPatient} />;
  }

  return (
    <div className="flex">
      <Sidebar patient={patient} activeTab={tab} onTabChange={setTab} aiMode={aiMode} />
      <main className="flex-1 p-8 max-w-4xl">
        <h1 className="font-display text-2xl mb-6" style={{ fontFamily: "var(--font-display)" }}>
          {tab === "timeline" && "Medical timeline"}
          {tab === "documents" && "Documents"}
          {tab === "ask" && "Ask AI"}
          {tab === "report" && "Appointment report"}
        </h1>

        {tab === "timeline" && <Timeline key={refreshKey} patient={patient} />}
        {tab === "documents" && (
          <Documents patient={patient} onDocumentAdded={() => setRefreshKey((k) => k + 1)} />
        )}
        {tab === "ask" && <AskAi patient={patient} />}
        {tab === "report" && <AppointmentReport patient={patient} />}
      </main>
    </div>
  );
}

export default App;

import { useState } from "react";
import { api } from "../api";
import type { Patient } from "../types";

interface Props {
  onLogin: (patient: Patient) => void;
}

export default function Login({ onLogin }: Props) {
  const [fullName, setFullName] = useState("");
  const [dateOfBirth, setDateOfBirth] = useState("");
  const [sex, setSex] = useState("");
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    if (!fullName.trim() || !dateOfBirth) {
      setError("Please fill in your name and date of birth.");
      return;
    }
    setError("");
    setLoading(true);
    try {
      const patient = await api.createPatient({ fullName, dateOfBirth, sex: sex || undefined });
      onLogin(patient);
    } catch {
      setError("Couldn't reach the server. Is the backend running on port 5000?");
    } finally {
      setLoading(false);
    }
  }

  return (
    <div className="min-h-screen flex items-center justify-center px-4">
      <div className="w-full max-w-sm">
        <div className="mb-8 text-center">
          <div className="inline-flex h-11 w-11 items-center justify-center rounded-full bg-teal-soft mb-4">
            <span className="text-teal text-lg" style={{ color: "var(--color-teal)" }}>+</span>
          </div>
          <h1 className="font-display text-2xl" style={{ fontFamily: "var(--font-display)" }}>
            AI Doctor Assistant
          </h1>
          <p className="text-sm mt-2" style={{ color: "var(--color-ink-soft)" }}>
            Your medical history, organised and explained.
          </p>
        </div>

        <form
          onSubmit={handleSubmit}
          className="bg-surface rounded-xl border p-6 space-y-4"
          style={{ backgroundColor: "var(--color-surface)", borderColor: "var(--color-line)" }}
        >
          <div>
            <label className="block text-sm font-medium mb-1.5">Full name</label>
            <input
              type="text"
              value={fullName}
              onChange={(e) => setFullName(e.target.value)}
              placeholder="Matin Karimov"
              className="w-full rounded-lg border px-3 py-2 text-sm outline-none transition-colors focus:border-transparent"
              style={{ borderColor: "var(--color-line)" }}
            />
          </div>

          <div>
            <label className="block text-sm font-medium mb-1.5">Date of birth</label>
            <input
              type="date"
              value={dateOfBirth}
              onChange={(e) => setDateOfBirth(e.target.value)}
              className="w-full rounded-lg border px-3 py-2 text-sm outline-none"
              style={{ borderColor: "var(--color-line)" }}
            />
          </div>

          <div>
            <label className="block text-sm font-medium mb-1.5">Sex (optional)</label>
            <select
              value={sex}
              onChange={(e) => setSex(e.target.value)}
              className="w-full rounded-lg border px-3 py-2 text-sm outline-none bg-white"
              style={{ borderColor: "var(--color-line)" }}
            >
              <option value="">Prefer not to say</option>
              <option value="F">Female</option>
              <option value="M">Male</option>
              <option value="Other">Other</option>
            </select>
          </div>

          {error && (
            <p className="text-sm rounded-lg px-3 py-2" style={{ backgroundColor: "var(--color-rust-soft)", color: "var(--color-rust)" }}>
              {error}
            </p>
          )}

          <button
            type="submit"
            disabled={loading}
            className="w-full rounded-lg py-2.5 text-sm font-medium text-white transition-opacity hover:opacity-90 disabled:opacity-50"
            style={{ backgroundColor: "var(--color-ink)" }}
          >
            {loading ? "Setting up..." : "Continue"}
          </button>
        </form>

        <p className="text-xs text-center mt-6" style={{ color: "var(--color-ink-soft)" }}>
          This demo creates a new local profile each time you sign in.
        </p>
      </div>
    </div>
  );
}

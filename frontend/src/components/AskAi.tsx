import { useEffect, useRef, useState } from "react";
import { api } from "../api";
import type { ChatMessage, Patient } from "../types";

interface Props {
  patient: Patient;
}

const SUGGESTIONS = [
  "What should I ask my doctor at my next appointment?",
  "What medications am I currently taking?",
];

export default function AskAi({ patient }: Props) {
  const [messages, setMessages] = useState<ChatMessage[]>([]);
  const [input, setInput] = useState("");
  const [sending, setSending] = useState(false);
  const [disclaimer, setDisclaimer] = useState("");
  const bottomRef = useRef<HTMLDivElement>(null);

  useEffect(() => {
    api.getChatHistory(patient.id).then(setMessages);
  }, [patient.id]);

  useEffect(() => {
    bottomRef.current?.scrollIntoView({ behavior: "smooth" });
  }, [messages]);

  async function send(question: string) {
    if (!question.trim() || sending) return;
    setSending(true);
    setInput("");

    const optimisticUser: ChatMessage = {
      id: `temp-${Date.now()}`,
      patientId: patient.id,
      role: 0,
      content: question,
      sentAtUtc: new Date().toISOString(),
      sourceDocumentIds: [],
    };
    setMessages((m) => [...m, optimisticUser]);

    try {
      const res = await api.askAi(patient.id, question);
      setDisclaimer(res.disclaimer);
      setMessages((m) => [
        ...m,
        {
          id: `temp-a-${Date.now()}`,
          patientId: patient.id,
          role: 1,
          content: res.answer,
          sentAtUtc: new Date().toISOString(),
          sourceDocumentIds: res.sourceDocumentIds,
        },
      ]);
    } catch {
      setMessages((m) => [
        ...m,
        {
          id: `temp-err-${Date.now()}`,
          patientId: patient.id,
          role: 1,
          content: "I couldn't reach the server just now. Check that the backend is running and try again.",
          sentAtUtc: new Date().toISOString(),
          sourceDocumentIds: [],
        },
      ]);
    } finally {
      setSending(false);
    }
  }

  return (
    <div className="flex flex-col h-[calc(100vh-8rem)]">
      <div className="flex-1 overflow-y-auto space-y-4 pr-1">
        {messages.length === 0 && (
          <div className="space-y-3">
            <p className="text-sm" style={{ color: "var(--color-ink-soft)" }}>
              Ask about a specific test result, your medications, or what to raise with your doctor.
            </p>
            <div className="flex flex-wrap gap-2">
              {SUGGESTIONS.map((s) => (
                <button
                  key={s}
                  onClick={() => send(s)}
                  className="text-xs rounded-full border px-3 py-1.5 hover:bg-[var(--color-teal-soft)] transition-colors"
                  style={{ borderColor: "var(--color-line)" }}
                >
                  {s}
                </button>
              ))}
            </div>
          </div>
        )}

        {messages.map((m) => (
          <div key={m.id} className={`flex ${m.role === 0 ? "justify-end" : "justify-start"}`}>
            <div
              className="max-w-[75%] rounded-xl px-4 py-2.5 text-sm"
              style={
                m.role === 0
                  ? { backgroundColor: "var(--color-ink)", color: "white" }
                  : { backgroundColor: "var(--color-surface)", border: "1px solid var(--color-line)" }
              }
            >
              {m.content}
            </div>
          </div>
        ))}
        <div ref={bottomRef} />
      </div>

      {disclaimer && (
        <p className="text-xs px-3 py-2 mb-3 rounded-lg" style={{ backgroundColor: "var(--color-paper)", color: "var(--color-ink-soft)" }}>
          {disclaimer}
        </p>
      )}

      <form
        onSubmit={(e) => {
          e.preventDefault();
          send(input);
        }}
        className="flex gap-2"
      >
        <input
          value={input}
          onChange={(e) => setInput(e.target.value)}
          placeholder="e.g. When did my cholesterol start increasing?"
          className="flex-1 rounded-lg border px-3.5 py-2.5 text-sm outline-none"
          style={{ borderColor: "var(--color-line)" }}
        />
        <button
          type="submit"
          disabled={sending || !input.trim()}
          className="rounded-lg px-4 py-2.5 text-sm font-medium text-white hover:opacity-90 disabled:opacity-50"
          style={{ backgroundColor: "var(--color-teal)" }}
        >
          {sending ? "..." : "Send"}
        </button>
      </form>
    </div>
  );
}

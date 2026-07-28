export interface ChatResponse {
  responseId: string;
  model: string;
  message: string;
}

const apiBaseUrl = import.meta.env.VITE_AIVION_API_BASE_URL ?? 'http://localhost:5000';

export async function createChatCompletion(message: string): Promise<ChatResponse> {
  const response = await fetch(`${apiBaseUrl}/api/ai/chat`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ message }),
  });

  if (!response.ok) {
    const problem = await response.json().catch(() => null) as { detail?: string } | null;
    throw new Error(problem?.detail ?? 'The AI request could not be completed.');
  }

  return response.json() as Promise<ChatResponse>;
}

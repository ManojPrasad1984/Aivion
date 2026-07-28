import { FormEvent, StrictMode, useState } from 'react';
import { createRoot } from 'react-dom/client';
import { FluentProvider, webLightTheme } from '@fluentui/react-components';
import './styles.css';
import { createChatCompletion } from './api';

function App() {
  const [message, setMessage] = useState('');
  const [response, setResponse] = useState('');
  const [error, setError] = useState('');
  const [isLoading, setIsLoading] = useState(false);

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (!message.trim()) return;

    setError('');
    setIsLoading(true);
    try {
      const completion = await createChatCompletion(message);
      setResponse(completion.message);
    } catch (requestError) {
      setError(requestError instanceof Error ? requestError.message : 'The AI request could not be completed.');
    } finally {
      setIsLoading(false);
    }
  }

  return <FluentProvider theme={webLightTheme}><main><h1>Aivion Admin</h1><p>Enterprise AI Operating System.</p><form onSubmit={submit}><label htmlFor="message">Ask Aivion</label><textarea id="message" value={message} onChange={(event) => setMessage(event.target.value)} maxLength={32000} required /><button type="submit" disabled={isLoading}>{isLoading ? 'Generating…' : 'Send'}</button></form>{error && <p role="alert">{error}</p>}{response && <section><h2>Response</h2><p>{response}</p></section>}</main></FluentProvider>;
}

const rootElement = document.getElementById('root');

if (rootElement === null) {
  throw new Error('Root element was not found.');
}

createRoot(rootElement).render(<StrictMode><App /></StrictMode>);

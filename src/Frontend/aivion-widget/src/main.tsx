import { FormEvent, StrictMode, useState } from 'react';
import { createRoot } from 'react-dom/client';
import { FluentProvider, webLightTheme } from '@fluentui/react-components';
import './styles.css';
import { createChatCompletion } from './api';

function App() {
  const [message, setMessage] = useState('');
  const [response, setResponse] = useState('');
  const [isLoading, setIsLoading] = useState(false);

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (!message.trim()) return;

    setIsLoading(true);
    try {
      setResponse((await createChatCompletion(message)).message);
    } finally {
      setIsLoading(false);
    }
  }

  return <FluentProvider theme={webLightTheme}><main><h1>Aivion</h1><form onSubmit={submit}><label htmlFor="message">How can we help?</label><textarea id="message" value={message} onChange={(event) => setMessage(event.target.value)} required /><button type="submit" disabled={isLoading}>{isLoading ? 'Thinking…' : 'Send'}</button></form>{response && <p>{response}</p>}</main></FluentProvider>;
}

const rootElement = document.getElementById('root');

if (rootElement === null) {
  throw new Error('Root element was not found.');
}

createRoot(rootElement).render(<StrictMode><App /></StrictMode>);

import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import { FluentProvider, webLightTheme } from '@fluentui/react-components';
import './styles.css';

function App() {
  return <FluentProvider theme={webLightTheme}><main><h1>Aivion aivion-widget</h1><p>Enterprise AI Operating System foundation.</p></main></FluentProvider>;
}

const rootElement = document.getElementById('root');

if (rootElement === null) {
  throw new Error('Root element was not found.');
}

createRoot(rootElement).render(<StrictMode><App /></StrictMode>);

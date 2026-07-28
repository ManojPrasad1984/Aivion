# Aivion

Aivion is an Enterprise AI Operating System foundation for agents, RAG, workflows, reports, dashboards, plugins, SDKs, and enterprise connectors.

## Build

```bash
dotnet restore
dotnet build
dotnet test
(cd src/Frontend/aivion-admin && npm install && npm run build)
(cd src/Frontend/aivion-widget && npm install && npm run build)
```

## Run

```bash
dotnet run --project src/Backend/Aivion.Api/Aivion.Api.csproj
```

Swagger is available at `/swagger` and health checks at `/health` and `/api/health`.

## OpenAI chat API

The API exposes `POST /api/ai/chat`, backed by the OpenAI Responses API. Do not add API keys to source control. Configure a development key with user secrets:

```bash
dotnet user-secrets set "OpenAI:ApiKey" "your-key" --project src/Backend/Aivion.Api/Aivion.Api.csproj
```

Alternatively set the `OpenAI__ApiKey` environment variable. The API model and endpoint are configurable through the `OpenAI` configuration section. A missing key results in a safe `503 Service Unavailable` response.

Set `VITE_AIVION_API_BASE_URL` for either frontend when the API is not hosted at `http://localhost:5000`.

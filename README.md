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

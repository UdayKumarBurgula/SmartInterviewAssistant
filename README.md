# Smart Interview Assistant API (OpenRouter)

This is a Clean Architecture ASP.NET Core Web API for an AI-powered interview assistant using OpenRouter.

## Quick start

1. Open the solution in Visual Studio 2022 / 2026 or VS Code.
2. Set your OpenRouter key in `src/SmartInterviewAssistant.Api/appsettings.json`.
3. Restore packages:
   ```bash
   dotnet restore
   ```
4. Run:
   ```bash
   dotnet run --project src/SmartInterviewAssistant.Api
   ```
5. Open Swagger at `/swagger`.

## Recommended appsettings

```json
"OpenRouter": {
  "ApiKey": "your-openrouter-key",
  "Model": "openai/gpt-4.1-mini",
  "BaseUrl": "https://openrouter.ai/api/v1",
  "Referer": "http://localhost:5200",
  "AppTitle": "Smart Interview Assistant"
}
```

## Endpoints

- `POST /api/candidate/analyze`
- `POST /api/candidate/questions`
- `POST /api/interview/start`
- `POST /api/interview/answer`
- `GET /api/interview/{sessionId}`
- `GET /api/interview/{sessionId}/summary`

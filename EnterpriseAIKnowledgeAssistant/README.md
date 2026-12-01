# Enterprise AI Knowledge Assistant

A modern .NET 10.0 web API application that leverages AI services to provide intelligent knowledge assistance and chat capabilities for enterprise environments.

## Overview

The Enterprise AI Knowledge Assistant is an ASP.NET Core web application that integrates with external AI services (such as Google Gemini) to provide natural language processing and conversational AI capabilities. It's designed with a clean architecture pattern following SOLID principles.

## Features

- **Chat API** – Interactive endpoints for AI-powered conversations
- **AI Service Integration** – Abstracts AI provider communication through a service layer
- **OpenAPI/Swagger Support** – Built-in API documentation and testing UI
- **Configurable Base URLs** – Environment-based AI service endpoint configuration
- **Weather Forecast API** – Sample endpoint demonstrating API implementation patterns
- **Dependency Injection** – Clean service registration and dependency management

## Technology Stack

- **.NET Framework:** .NET 10.0
- **Web Framework:** ASP.NET Core
- **API Documentation:** OpenAPI
- **Language:** C# 13+ (with nullable reference types and implicit usings)

## Project Structure

```
EnterpriseAIKnowledgeAssistant/
├── Controllers/
│   ├── ChatController.cs           # Chat API endpoints
│   └── WeatherForecastController.cs # Sample API
├── Models/
│   └── GeminiResponse.cs            # AI response models
├── Services/
│   ├── IAIService.cs                # AI service interface
│   └── AIService.cs                 # AI service implementation
├── Program.cs                       # Application startup and configuration
├── appsettings.json                 # Default configuration
├── appsettings.Development.json     # Development-specific settings
├── EnterpriseAIKnowledgeAssistant.http # HTTP client test file
└── Properties/
	└── launchSettings.json          # Launch profiles
```

## Prerequisites

- .NET 10.0 SDK or later
- Visual Studio 2022/.NET CLI
- Valid AI service credentials (Gemini or equivalent)
- HTTPS enabled for local development

## Configuration

### Required Settings

The application requires the following configuration in `appsettings.json` or environment variables:

```json
{
  "AI": {
	"BaseUrl": "https://your-ai-service-url"
  }
}
```

**Important:** If `AI:BaseUrl` is not configured, the application will throw an `InvalidOperationException` during startup.

### Optional Settings

- ASPNETCORE_ENVIRONMENT – Set to "Development" for OpenAPI UI
- ASPNETCORE_URLS – Server URLs (default: https://localhost:7000)
- Logging settings – Configure log levels in `appsettings.json`

## Getting Started

### 1. Clone and Setup

```bash
git clone <repository-url>
cd EnterpriseAIKnowledgeAssistant
```

### 2. Configure AI Service

Update `appsettings.Development.json`:

```json
{
  "AI": {
	"BaseUrl": "https://your-gemini-or-ai-service-url"
  }
}
```

### 3. Build and Run

```bash
# Build the project
dotnet build

# Run the application
dotnet run

# Or run with specific configuration
dotnet run --configuration Debug
```

The application will start on `https://localhost:5001` (or configured URL).

### 4. Access the API

- **Swagger/OpenAPI UI:** `https://localhost:5001/openapi/v1.json` (development mode)
- **Chat Endpoint:** `POST /api/chat`
- **Weather Endpoint:** `GET /api/weatherforecast`

## API Endpoints

### Chat Controller

#### POST /api/chat
Sends a message to the AI service and receives an intelligent response.

**Request:**
```json
{
  "message": "Your question here"
}
```

**Response:**
```json
{
  "response": "AI-generated answer",
  "timestamp": "2024-01-15T10:30:00Z"
}
```

### Weather Forecast Controller

#### GET /api/weatherforecast
Returns sample weather forecast data.

## Service Architecture

### IAIService Interface
Defines the contract for AI operations:
- `SendMessageAsync(message)` – Send a message to the AI service
- Response mapping through `GeminiResponse` model

### AIService Implementation
- Handles HTTP client communication with configured base URL
- Manages timeouts (120 seconds default)
- Processes AI service responses into application models

## Development

### File Unblocking

If you encounter `System.IO.FileLoadException` with error code `0x800711C7`:

**Windows Security Policy Issue:**
```powershell
# Unblock the DLL file
Unblock-File -Path ".\bin\Debug\net10.0\EnterpriseAIKnowledgeAssistant.dll"

# Or unblock the entire directory
Get-ChildItem -Path ".\bin\Debug" -Recurse | Unblock-File
```

Or right-click the file → Properties → Check "Unblock" → Apply

### Building

```bash
# Debug build
dotnet build -c Debug

# Release build
dotnet build -c Release
```

### Testing

Use the provided `EnterpriseAIKnowledgeAssistant.http` file to test endpoints with your preferred HTTP client (REST Client extension in VS Code, etc.).

## Configuration Options

| Setting | Type | Default | Description |
|---------|------|---------|-------------|
| AI:BaseUrl | string | Required | AI service endpoint URL |
| Logging:LogLevel:Default | string | Information | Default logging level |
| ASPNETCORE_ENVIRONMENT | string | Production | Environment mode |

## Troubleshooting

### Issue: "AI:BaseUrl is not configured"
**Solution:** Ensure `appsettings.json` or environment variables contain the `AI:BaseUrl` setting.

### Issue: FileLoadException with 0x800711C7
**Solution:** See "File Unblocking" section above – this is an Application Control policy issue.

### Issue: Connection timeout to AI service
**Solution:** Verify the AI service URL is accessible, increase timeout in `Program.cs` if needed.

### Issue: OpenAPI UI not showing
**Solution:** Ensure `ASPNETCORE_ENVIRONMENT=Development` is set.

## Security Considerations

- Always use HTTPS in production
- Store sensitive credentials in secure configuration (Azure Key Vault, etc.)
- Validate and sanitize AI service inputs
- Implement rate limiting for API endpoints
- Use authentication/authorization for production endpoints

## Performance

- HTTP client timeout: 120 seconds
- Single HttpClientFactory instance per service (efficient connection pooling)
- Async/await pattern for non-blocking I/O

## Dependencies

- **Microsoft.AspNetCore.OpenApi** (v10.0.11) – OpenAPI specification support

## Contributing

1. Follow C# coding standards (nullable reference types enabled)
2. Maintain existing architecture patterns
3. Add appropriate error handling and logging
4. Test configuration requirements thoroughly

## License

[Specify your license here]

## Support

For issues or questions, please open an issue in the repository or contact the development team.

---

**Last Updated:** January 2024  
**Target Framework:** .NET 10.0  
**Status:** Active Development

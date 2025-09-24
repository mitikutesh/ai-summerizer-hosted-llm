# Backend Package - AI Article Summarizer

.NET 8 Web API providing AI-powered article summarization and chat functionality using Ollama LLM.

## 🏗️ Architecture

This package follows Microsoft.Extensions.AI patterns and provides:

- **AI Service Abstraction**: Clean separation between AI providers
- **Structured Responses**: JSON-formatted article summaries
- **Streaming Support**: Real-time chat responses
- **File Processing**: Upload and process text files
- **Health Monitoring**: Service health checks

## 📁 Project Structure

```
packages/backend/
├── Controllers/
│   └── AIController.cs          # API endpoints
├── Models/
│   ├── ArticleSummary.cs        # Summary response model
│   ├── SummarizationOptions.cs  # Configuration options
│   └── ArticleSummarizationRequest.cs # Request DTO
├── AIProject.csproj             # Project file
├── ConceptualExample.cs          # Main application & services
├── OllamaChatClient.cs          # Ollama integration
├── appsettings.json             # Configuration
├── Dockerfile                   # Container definition
└── README.md                    # This file
```

## 🚀 Features

### Article Summarization
- **Structured Output**: JSON with title, summary, tags, key points
- **Customizable Options**: Control summary length, key points, metadata
- **File Upload**: Process text files directly
- **Rich Metadata**: Reading time, category, tags

### Chat Interface
- **Real-time Streaming**: Word-by-word response display
- **Complete Responses**: Full response for non-streaming clients
- **Message History**: Maintains conversation context

### AI Integration
- **Ollama Support**: Local LLM inference
- **Model Flexibility**: Easy model switching
- **Error Handling**: Robust error management
- **Logging**: Comprehensive logging

## 🔧 Configuration

### appsettings.json
```json
{
  "Ollama": {
    "BaseUrl": "http://ollama:11434",
    "Model": "llama3.2:3b"
  },
  "AIService": {
    "Provider": "Ollama",
    "ModelId": "llama3.2:3b"
  }
}
```

### Environment Variables
- `ASPNETCORE_ENVIRONMENT`: Development/Production
- `ASPNETCORE_URLS`: Server binding URLs
- `Ollama__BaseUrl`: Ollama service URL
- `Ollama__Model`: LLM model name

## 📡 API Endpoints

### Chat Endpoints
- `POST /api/ai/chat` - Get complete AI response
- `POST /api/ai/chat/stream` - Stream AI response

### Summarization Endpoints
- `POST /api/ai/summarize` - Summarize text content
- `POST /api/ai/summarize/file` - Summarize uploaded file

### Utility Endpoints
- `GET /api/ai/health` - Health check

## 🛠️ Development

### Prerequisites
- .NET 8 SDK
- Docker (for Ollama)

### Running Locally
```bash
# Install dependencies
dotnet restore

# Run the application
dotnet run

# Run with hot reload
dotnet watch run
```

### Building
```bash
# Build for release
dotnet build -c Release

# Publish
dotnet publish -c Release -o ./publish
```

## 🐳 Docker

### Building the Image
```bash
docker build -t ai-backend .
```

### Running the Container
```bash
docker run -p 5000:8080 \
  -e Ollama__BaseUrl=http://host.docker.internal:11434 \
  ai-backend
```

## 🔍 API Examples

### Chat Request
```bash
curl -X POST http://localhost:5000/api/ai/chat \
  -H "Content-Type: application/json" \
  -d '{"message": "Hello, how are you?"}'
```

### Summarization Request
```bash
curl -X POST http://localhost:5000/api/ai/summarize \
  -H "Content-Type: application/json" \
  -d '{
    "content": "Your article content here...",
    "options": {
      "maxSummaryLength": 150,
      "maxKeyPoints": 5,
      "includeTags": true,
      "includeCategory": true,
      "includeReadingTime": true
    }
  }'
```

### File Upload
```bash
curl -X POST http://localhost:5000/api/ai/summarize/file \
  -F "file=@article.txt" \
  -F "options={\"maxSummaryLength\": 200}"
```

## 🧪 Testing

### Health Check
```bash
curl http://localhost:5000/api/ai/health
```

### Swagger Documentation
When running in Development mode:
- Swagger UI: http://localhost:5000/swagger
- OpenAPI spec: http://localhost:5000/swagger/v1/swagger.json

## 🔧 Troubleshooting

### Common Issues

1. **Ollama Connection Failed**
   - Ensure Ollama is running
   - Check `Ollama__BaseUrl` configuration
   - Verify network connectivity

2. **Model Not Found**
   - Pull the required model: `ollama pull llama3.2:3b`
   - Update model name in configuration

3. **Port Conflicts**
   - Change port in `ASPNETCORE_URLS`
   - Update docker-compose.yml port mapping

### Logging
The application uses structured logging. Check logs for:
- Request/response details
- AI service interactions
- Error details and stack traces

## 📚 Dependencies

### Core Packages
- `Microsoft.NET.Sdk.Web` - Web API framework
- `Swashbuckle.AspNetCore` - Swagger/OpenAPI
- `Microsoft.Extensions.AI` - AI abstractions

### External Services
- **Ollama**: Local LLM inference
- **Docker**: Containerization

## 🤝 Contributing

1. Follow .NET coding conventions
2. Add comprehensive logging
3. Include error handling
4. Write unit tests
5. Update documentation

# AI Project with Ollama Docker Setup

This project demonstrates Microsoft.Extensions.AI patterns with Ollama LLM running in Docker containers, featuring a React frontend and .NET backend.

## 🏗️ Architecture

```
┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐
│   React Frontend│    │  .NET Backend   │    │   Ollama LLM    │
│   (Port 3000)   │◄──►│   (Port 5000)   │◄──►│  (Port 11434)   │
└─────────────────┘    └─────────────────┘    └─────────────────┘
```

## 🚀 Quick Start

### 1. Start Ollama Service
```bash
# Start only Ollama first
docker-compose up ollama -d

# Wait for Ollama to be ready, then pull the model
./setup-ollama.sh
```

### 2. Start Full Application
```bash
# Start all services
docker-compose up --build
```

### 3. Access the Application
- **Frontend**: http://localhost:3000
- **Backend API**: http://localhost:5000
- **API Documentation**: http://localhost:5000/swagger
- **Ollama API**: http://localhost:11434

## 📋 Services

### Ollama Service
- **Image**: `ollama/ollama:latest`
- **Port**: 11434
- **Model**: llama3.2:3b (lightweight, fast)
- **Volume**: `ollama_data` (persists models)

### Backend Service
- **Framework**: .NET 8 Web API
- **Port**: 5000
- **Features**:
  - Microsoft.Extensions.AI patterns
  - Ollama integration
  - Swagger documentation
  - CORS enabled
  - Health checks

### Frontend Service
- **Framework**: React with TypeScript
- **Port**: 3000
- **Features**:
  - Real-time chat interface
  - Streaming responses
  - Modern UI with CSS animations
  - Responsive design

## 🔧 Configuration

### Environment Variables

#### Backend (.NET)
```bash
ASPNETCORE_ENVIRONMENT=Development
ASPNETCORE_URLS=http://+:8080
Ollama__BaseUrl=http://ollama:11434
Ollama__Model=llama3.2:3b
```

#### Frontend (React)
```bash
REACT_APP_API_URL=http://localhost:5000
```

## 📡 API Endpoints

### Chat Endpoints
- `POST /api/ai/chat` - Get complete AI response
- `POST /api/ai/chat/stream` - Stream AI response in real-time
- `GET /api/ai/health` - Health check

### Example Usage

#### Complete Response
```bash
curl -X POST http://localhost:5000/api/ai/chat \
  -H "Content-Type: application/json" \
  -d '{"message": "What is the capital of France?"}'
```

#### Streaming Response
```bash
curl -X POST http://localhost:5000/api/ai/chat/stream \
  -H "Content-Type: application/json" \
  -d '{"message": "Tell me a story about a robot"}' \
  --no-buffer
```

## 🛠️ Development

### Running Individual Services

#### Backend Only
```bash
cd /path/to/project
dotnet run
```

#### Frontend Only
```bash
cd frontend
npm start
```

#### Ollama Only
```bash
docker run -d -p 11434:11434 --name ollama ollama/ollama
```

### Building Images

#### Backend
```bash
docker build -f Dockerfile.backend -t ai-backend .
```

#### Frontend
```bash
cd frontend
docker build -t ai-frontend .
```

## 🔍 Troubleshooting

### Common Issues

#### Ollama Model Not Found
```bash
# Check if model is pulled
docker exec ai-ollama ollama list

# Pull model manually
docker exec ai-ollama ollama pull llama3.2:3b
```

#### Backend Can't Connect to Ollama
- Ensure Ollama container is running: `docker ps`
- Check Ollama health: `curl http://localhost:11434/api/tags`
- Verify network connectivity between containers

#### Frontend Can't Connect to Backend
- Check backend is running: `curl http://localhost:5000/api/ai/health`
- Verify CORS configuration in backend
- Check environment variables

### Logs
```bash
# View all logs
docker-compose logs

# View specific service logs
docker-compose logs ollama
docker-compose logs backend
docker-compose logs frontend
```

## 📊 Performance

### Model Recommendations
- **llama3.2:3b** - Fast, lightweight (recommended for development)
- **llama3.2:8b** - Better quality, slower
- **llama3.2:70b** - Best quality, requires significant resources

### Resource Requirements
- **Minimum**: 4GB RAM, 2 CPU cores
- **Recommended**: 8GB RAM, 4 CPU cores
- **Storage**: ~2GB for llama3.2:3b model

## 🔒 Security

### Production Considerations
- Use HTTPS in production
- Implement authentication/authorization
- Validate and sanitize inputs
- Use secrets management for API keys
- Enable rate limiting
- Regular security updates

## 📚 Key Patterns Demonstrated

### Microsoft.Extensions.AI Patterns
- ✅ **IChatClient Abstraction**: Provider-agnostic AI access
- ✅ **Dependency Injection**: Proper service registration
- ✅ **Configuration Management**: Environment-based settings
- ✅ **Streaming Support**: Real-time response streaming
- ✅ **Error Handling**: Graceful error management
- ✅ **Middleware Composition**: Telemetry and caching

### Docker Patterns
- ✅ **Multi-stage Builds**: Optimized image sizes
- ✅ **Health Checks**: Service availability monitoring
- ✅ **Volume Persistence**: Model storage
- ✅ **Network Isolation**: Service communication
- ✅ **Environment Configuration**: Flexible deployment

## 🎯 Next Steps

1. **Add Authentication**: Implement user authentication
2. **Database Integration**: Store chat history
3. **Model Management**: Support multiple models
4. **Monitoring**: Add Prometheus/Grafana
5. **Scaling**: Implement horizontal scaling
6. **CI/CD**: Add automated deployment

---

Built with ❤️ using Microsoft.Extensions.AI patterns and Docker

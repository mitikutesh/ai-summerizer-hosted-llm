# AI Article Summarizer - Monorepo

A full-stack AI application built with .NET backend and React frontend, featuring article summarization and chat functionality using Ollama LLM.

## 🏗️ Monorepo Structure

```
AI/
├── packages/
│   ├── backend/           # .NET Web API
│   │   ├── Controllers/
│   │   ├── Models/
│   │   ├── AIProject.csproj
│   │   ├── ConceptualExample.cs
│   │   ├── OllamaChatClient.cs
│   │   ├── Dockerfile
│   │   └── appsettings.json
│   └── frontend/          # React Application
│       ├── src/
│       ├── public/
│       ├── package.json
│       └── Dockerfile
├── docker-compose.yml     # Orchestrates all services
└── README.md
```

## 🚀 Quick Start

### Prerequisites
- Docker and Docker Compose
- Git

### Running the Application

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd AI
   ```

2. **Start all services**
   ```bash
   docker-compose up --build
   ```

3. **Access the application**
   - **Frontend**: http://localhost:3000
   - **Backend API**: http://localhost:5000
   - **Ollama**: http://localhost:11434

## 📦 Packages

### Backend (`packages/backend/`)
- **Technology**: .NET 8 Web API
- **Features**: 
  - Article summarization with structured JSON responses
  - Chat interface with streaming support
  - File upload for article processing
  - Ollama LLM integration
- **API Endpoints**:
  - `POST /api/ai/chat` - Complete chat response
  - `POST /api/ai/chat/stream` - Streaming chat response
  - `POST /api/ai/summarize` - Article summarization
  - `POST /api/ai/summarize/file` - File upload summarization
  - `GET /api/ai/health` - Health check

### Frontend (`packages/frontend/`)
- **Technology**: React 18 with TypeScript
- **Features**:
  - Dual-mode interface (Article Summarizer + Chat)
  - Real-time streaming responses
  - File upload with preview
  - Responsive design
- **Components**:
  - `ArticleSummarizer` - Article processing interface
  - `ChatInterface` - Real-time chat
  - `Header` - Mode switcher

## 🐳 Docker Services

### Ollama Service
- **Image**: `ollama/ollama:latest`
- **Port**: 11434
- **Model**: `llama3.2:3b`
- **Purpose**: Local LLM inference

### Backend Service
- **Build**: `packages/backend/Dockerfile`
- **Port**: 5000 → 8080
- **Environment**: Development
- **Dependencies**: Ollama

### Frontend Service
- **Build**: `packages/frontend/Dockerfile`
- **Port**: 3000 → 80
- **Environment**: Production build served by Nginx
- **Dependencies**: Backend

## 🛠️ Development

### Backend Development
```bash
cd packages/backend
dotnet run
```

### Frontend Development
```bash
cd packages/frontend
npm install
npm start
```

### Building Individual Services
```bash
# Backend only
docker-compose build backend

# Frontend only
docker-compose build frontend

# All services
docker-compose build
```

## 📚 Features

### Article Summarization
- **Structured Output**: JSON with title, summary, tags, key points
- **Customizable Options**: Summary length, key points count, metadata
- **File Upload**: Support for text file uploads
- **Rich Metadata**: Reading time, category, tags

### Chat Interface
- **Real-time Streaming**: Word-by-word response display
- **Persistent History**: Message history maintained
- **Responsive Design**: Works on desktop and mobile

## 🔧 Configuration

### Environment Variables
- `ASPNETCORE_ENVIRONMENT`: Development/Production
- `Ollama__BaseUrl`: Ollama service URL
- `Ollama__Model`: LLM model name
- `REACT_APP_API_URL`: Backend API URL

### Model Configuration
The application uses `llama3.2:3b` by default. To use a different model:
1. Update `Ollama__Model` in docker-compose.yml
2. Pull the new model: `docker exec -it ai-ollama ollama pull <model-name>`

## 📖 API Documentation

### Chat Endpoints
```bash
# Complete response
curl -X POST http://localhost:5000/api/ai/chat \
  -H "Content-Type: application/json" \
  -d '{"message": "Hello, how are you?"}'

# Streaming response
curl -X POST http://localhost:5000/api/ai/chat/stream \
  -H "Content-Type: application/json" \
  -d '{"message": "Hello, how are you?"}'
```

### Summarization Endpoints
```bash
# Text summarization
curl -X POST http://localhost:5000/api/ai/summarize \
  -H "Content-Type: application/json" \
  -d '{"content": "Your article content here", "options": {...}}'

# File upload summarization
curl -X POST http://localhost:5000/api/ai/summarize/file \
  -F "file=@article.txt" \
  -F "options={\"maxSummaryLength\": 150}"
```

## 🚨 Troubleshooting

### Common Issues

1. **Ollama Model Not Found**
   ```bash
   docker exec -it ai-ollama ollama pull llama3.2:3b
   ```

2. **Port Conflicts**
   - Backend: Change port 5000 in docker-compose.yml
   - Frontend: Change port 3000 in docker-compose.yml
   - Ollama: Change port 11434 in docker-compose.yml

3. **Build Failures**
   ```bash
   docker-compose down
   docker-compose build --no-cache
   docker-compose up
   ```

## 📄 License

This project is licensed under the MIT License.

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Test thoroughly
5. Submit a pull request

## 📞 Support

For issues and questions:
- Create an issue in the repository
- Check the troubleshooting section
- Review the API documentation
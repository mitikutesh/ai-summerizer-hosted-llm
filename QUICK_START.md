# 🚀 Quick Start Guide - AI Project with Ollama

This guide will get you up and running with the AI project using Ollama Docker containers in just a few steps.

## 📋 Prerequisites

- Docker and Docker Compose installed
- At least 4GB RAM available
- Ports 3000, 5000, and 11434 available

## ⚡ Quick Start (3 Steps)

### Step 1: Start Ollama
```bash
# Start Ollama service
docker-compose up ollama -d

# Wait for Ollama to be ready, then pull the model
./setup-ollama.sh
```

### Step 2: Start Full Application
```bash
# Start all services (backend + frontend)
docker-compose up --build
```

### Step 3: Access the Application
- **🌐 Frontend**: http://localhost:3000
- **🔧 Backend API**: http://localhost:5000
- **📚 API Docs**: http://localhost:5000/swagger

## 🎯 What You'll See

1. **React Frontend** - Modern chat interface with real-time streaming
2. **.NET Backend** - RESTful API with Microsoft.Extensions.AI patterns
3. **Ollama LLM** - Running llama3.2:3b model in Docker

## 🔧 Troubleshooting

### Ollama Not Ready
```bash
# Check if Ollama is running
docker ps | grep ollama

# Check Ollama health
curl http://localhost:11434/api/tags
```

### Model Not Found
```bash
# Pull model manually
docker exec ai-ollama ollama pull llama3.2:3b
```

### Backend Connection Issues
```bash
# Check backend health
curl http://localhost:5000/api/ai/health
```

## 📊 Architecture Overview

```
┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐
│   React Frontend│    │  .NET Backend   │    │   Ollama LLM    │
│   (Port 3000)   │◄──►│   (Port 5000)   │◄──►│  (Port 11434)   │
└─────────────────┘    └─────────────────┘    └─────────────────┘
```

## 🎨 Features Demonstrated

- ✅ **Microsoft.Extensions.AI Patterns** - Provider abstraction, streaming, DI
- ✅ **Docker Compose** - Multi-service orchestration
- ✅ **Real-time Streaming** - Server-sent events for live responses
- ✅ **Modern UI** - React with TypeScript and CSS animations
- ✅ **Health Monitoring** - Service health checks and status indicators

## 🛠️ Development Commands

```bash
# View logs
docker-compose logs -f

# Restart a service
docker-compose restart backend

# Stop all services
docker-compose down

# Remove volumes (clears Ollama models)
docker-compose down -v
```

## 📚 Next Steps

1. **Try the Chat Interface** - Ask questions and see streaming responses
2. **Explore the API** - Check out the Swagger documentation
3. **Read the Code** - Examine the Microsoft.Extensions.AI patterns
4. **Customize** - Modify models, UI, or add new features

---

**🎉 You're all set!** The AI project is now running with Ollama LLM in Docker containers.

#!/bin/bash

echo "🤖 Setting up Ollama for AI Project"
echo "=================================="

# Wait for Ollama to be ready
echo "Waiting for Ollama to be ready..."
until curl -f http://localhost:11434/api/tags > /dev/null 2>&1; do
    echo "Ollama is not ready yet. Waiting..."
    sleep 5
done

echo "Ollama is ready! Pulling model..."

# Pull the Llama 3.2 3B model
echo "Pulling llama3.2:3b model (this may take a few minutes)..."
docker exec ai-ollama ollama pull llama3.2:3b

echo "✅ Setup complete!"
echo ""
echo "Available models:"
docker exec ai-ollama ollama list

echo ""
echo "🚀 You can now start the full application with:"
echo "   docker-compose up"

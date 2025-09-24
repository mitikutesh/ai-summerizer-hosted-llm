# AI Article Summarizer - Microsoft.Extensions.AI Demo

This project demonstrates how to correctly build AI features in .NET using Microsoft.Extensions.AI patterns, following the best practices outlined in the [Roxeem article](https://roxeem.com/2025/09/08/how-to-correctly-build-ai-features-in-dotnet/) and [Milan Jovanović's article](https://www.milanjovanovic.tech/blog/working-with-llms-in-dotnet-using-microsoft-extensions-ai). The application features both an **Article Summarizer** and a **Chat Interface**, showcasing structured AI responses and real-time streaming.

## 🏗️ Architecture

The project follows a layered architecture with proper abstractions:

- **Application Layer**: Business logic and user interaction (`ConceptualExample`)
- **Service Layer**: AI service abstractions (`IAIService`, `AIService`)
- **Middleware Layer**: Composable pipeline (`TelemetryMiddleware`, `CachingMiddleware`)
- **Provider Layer**: Microsoft.Extensions.AI abstractions (`IChatClient`)
- **Model Layer**: Mock implementation for demonstration

## 🚀 Features

### ✅ Article Summarization
- **Structured Output**: JSON-formatted summaries with metadata
- **Customizable Options**: Configurable summary length, key points, tags
- **File Upload Support**: Process text files directly
- **Rich Metadata**: Title, category, reading time, key points, tags

### ✅ Core Abstractions
- **IChatClient**: Provider-agnostic chat completion
- **IAIService**: High-level AI service abstraction
- **ChatMessage/ChatResponse**: Standard message structures
- **ArticleSummary**: Structured response model

### ✅ Middleware Pipeline
- **TelemetryMiddleware**: Observability and performance tracking
- **CachingMiddleware**: Response caching to reduce costs
- **Composable Design**: Easy to add/remove middleware components

### ✅ Streaming Support
- **Real-time Responses**: Stream tokens as they're generated
- **Better UX**: Perceived performance improvements
- **Async Enumerables**: Efficient memory usage

### ✅ Production Ready
- **Dependency Injection**: Proper service registration
- **Configuration**: Environment-based settings
- **Logging**: Comprehensive logging throughout
- **Error Handling**: Graceful error management
- **Thread Safety**: Concurrent operation support

## 🛠️ Setup

1. **Install Dependencies**:
   ```bash
   dotnet restore
   ```

2. **Configure API Keys**:
   Edit `appsettings.json` and add your OpenAI API key:
   ```json
   {
     "OpenAI": {
       "ApiKey": "your-openai-api-key-here",
       "ModelId": "gpt-3.5-turbo"
     }
   }
   ```

3. **Run the Demo**:
   ```bash
   dotnet run
   ```

## 📋 Demo Scenarios

## 📡 API Endpoints

### Article Summarization
- `POST /api/ai/summarize` - Summarize article from text input with structured JSON response
- `POST /api/ai/summarize/file` - Upload and summarize a file (supports .txt, .md, .doc, .docx)
- `GET /api/ai/health` - Health check endpoint

### Chat Endpoints
- `POST /api/ai/chat` - Get complete AI response
- `POST /api/ai/chat/stream` - Stream AI response in real-time

The application demonstrates multiple scenarios:

1. **Article Summarization**: 
   - Text input or file upload for article processing
   - Structured JSON response with title, summary, key points, tags, category, and reading time
   - Customizable options for summary length and key points count
   - Based on [Milan Jovanović's patterns](https://www.milanjovanovic.tech/blog/working-with-llms-in-dotnet-using-microsoft-extensions-ai)

2. **Basic AI Response**: Simple question-answer interaction using IChatClient abstraction
3. **Streaming Response**: Real-time token streaming for better UX
4. **Middleware Pattern**: Composable middleware pipeline with telemetry and caching

## 🎯 Best Practices Implemented

### ✅ Patterns (Do This)
- **Target Abstractions**: All code uses `IChatClient` abstraction
- **Stream for UX**: Real-time responses for user-facing scenarios
- **Dependency Injection**: Proper service registration and configuration
- **Stateless Design**: Simple, scalable architecture
- **Error Handling**: Graceful error management with logging

### ❌ Anti-Patterns (Avoid These)
- **Hard-coded Providers**: No vendor lock-in
- **Blocking Calls**: Streaming preferred for interactive UIs
- **No Error Handling**: Comprehensive error management

## 🔧 Configuration

### Environment Variables
```bash
export OpenAI__ApiKey="your-api-key"
export OpenAI__ModelId="gpt-4"
```

### appsettings.json
```json
{
  "AIService": {
    "Provider": "OpenAI",
    "ModelId": "gpt-3.5-turbo",
    "MaxTokens": 1000,
    "Temperature": 0.7
  },
  "OpenAI": {
    "ApiKey": "your-key",
    "ModelId": "gpt-3.5-turbo"
  }
}
```

## 🧪 Testing

The project structure supports easy testing:

```csharp
// Mock IChatClient for unit tests
var mockChatClient = new Mock<IChatClient>();
var aiService = new AIService(mockChatClient.Object, ...);

// Test business logic without AI calls
var result = await aiService.GetResponseAsync("test message");
```

## 📊 Monitoring

The telemetry middleware provides:

- **Activity Tracking**: OpenTelemetry spans for all AI operations
- **Performance Metrics**: Duration, token count, success rates
- **Error Tracking**: Comprehensive error logging
- **Cache Metrics**: Hit/miss ratios for optimization

## 🔄 Extensibility

### Adding New Providers
```csharp
services.AddSingleton<IChatClient>(provider => 
    new YourCustomChatClient(provider.GetRequiredService<YourConfig>()));
```

### Adding New Middleware
```csharp
services.AddSingleton<IChatClient>(provider =>
{
    var baseClient = provider.GetRequiredService<IChatClient>();
    return new YourCustomMiddleware(baseClient, ...);
});
```

### Adding New Tools
```csharp
var tool = AITool.Create(
    name: "your_tool",
    description: "Tool description",
    parameters: jsonSchema,
    function: YourFunction);
```

## 📚 Key Takeaways

1. **Abstraction First**: Always target `IChatClient`/`IEmbeddingGenerator`
2. **Middleware Composition**: Use pipeline patterns for cross-cutting concerns
3. **Streaming for UX**: Prefer streaming APIs for user-facing scenarios
4. **Secure Function Calling**: Always validate with JSON Schema
5. **Observability**: Instrument everything with OpenTelemetry
6. **Stateless Design**: Start simple, add state only when needed
7. **Strategic Caching**: Reduce costs while maintaining performance
8. **Continuous Evaluation**: Test and monitor AI responses

## 🔗 References

- [Microsoft.Extensions.AI Documentation](https://docs.microsoft.com/en-us/dotnet/ai/)
- [Roxeem Article: How to Correctly Build AI Features in .NET](https://roxeem.com/2025/09/08/how-to-correctly-build-ai-features-in-dotnet/)
- [OpenAI API Documentation](https://platform.openai.com/docs)
- [OpenTelemetry .NET](https://opentelemetry.io/docs/instrumentation/net/)

---
## 📜 License
This project is licensed under the MIT License. See the [LICENSE](LICENSE) file for details. 
Author: [Mitiku Geleta] (https://github.com/mitikutesh)
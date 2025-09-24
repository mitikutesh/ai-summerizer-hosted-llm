using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using AIProject.Models;

namespace AIProject;

/// <summary>
/// Web API application demonstrating Microsoft.Extensions.AI patterns with Ollama
/// Based on the Roxeem article: https://roxeem.com/2025/09/08/how-to-correctly-build-ai-features-in-dotnet/
/// </summary>
public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container
        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        // Configure AI services
        builder.Services.Configure<AIServiceOptions>(builder.Configuration.GetSection("AIService"));
        builder.Services.Configure<OllamaOptions>(builder.Configuration.GetSection("Ollama"));

        // Register HTTP client for Ollama
        builder.Services.AddHttpClient<OllamaChatClient>(client =>
        {
            client.Timeout = TimeSpan.FromMinutes(5); // Increased timeout for large models
        });

        // Register our AI service abstraction
        builder.Services.AddScoped<IAIService, AIService>();

        // Register Ollama chat client
        builder.Services.AddScoped<IChatClient, OllamaChatClient>();

        // Add CORS for frontend
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowFrontend", policy =>
            {
                policy.WithOrigins("http://localhost:3000", "http://frontend:80")
                      .AllowAnyHeader()
                      .AllowAnyMethod();
            });
        });

        var app = builder.Build();

        // Configure the HTTP request pipeline
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseCors("AllowFrontend");
        app.UseAuthorization();
        app.MapControllers();

        Console.WriteLine("🤖 AI Project - Microsoft.Extensions.AI with Ollama");
        Console.WriteLine("=================================================");
        Console.WriteLine("Based on: https://roxeem.com/2025/09/08/how-to-correctly-build-ai-features-in-dotnet/");
        Console.WriteLine();
        Console.WriteLine("API Endpoints:");
        Console.WriteLine("• POST /api/ai/chat - Get complete AI response");
        Console.WriteLine("• POST /api/ai/chat/stream - Stream AI response");
        Console.WriteLine("• GET /api/ai/health - Health check");
        Console.WriteLine();

        app.Run();
    }
}

// ============================================================================
// CORE ABSTRACTIONS (Following Microsoft.Extensions.AI patterns)
// ============================================================================

/// <summary>
/// Core chat client abstraction - this is the key pattern from the article
/// </summary>
public interface IChatClient : IDisposable
{
    Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, CancellationToken cancellationToken = default);
    IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages, CancellationToken cancellationToken = default);
}

/// <summary>
/// High-level AI service abstraction
/// </summary>
public interface IAIService
{
    Task<string> GetResponseAsync(string userMessage, CancellationToken cancellationToken = default);
    IAsyncEnumerable<string> GetStreamingResponseAsync(string userMessage, CancellationToken cancellationToken = default);
    Task<ArticleSummary> SummarizeArticleAsync(string content, SummarizationOptions? options = null, CancellationToken cancellationToken = default);
}

/// <summary>
/// Chat message structure
/// </summary>
public class ChatMessage
{
    public ChatRole Role { get; set; }
    public string Content { get; set; } = string.Empty;
    
    public ChatMessage(ChatRole role, string content)
    {
        Role = role;
        Content = content;
    }
}

/// <summary>
/// Chat roles
/// </summary>
public enum ChatRole
{
    User,
    Assistant,
    System
}

/// <summary>
/// Chat response structure
/// </summary>
public class ChatResponse
{
    public List<ChatMessage> Content { get; set; } = new();
    
    public ChatResponse(ChatMessage message)
    {
        Content.Add(message);
    }
}

/// <summary>
/// Streaming response update
/// </summary>
public class ChatResponseUpdate
{
    public List<ChatMessage> Content { get; set; } = new();
    
    public ChatResponseUpdate(ChatMessage message)
    {
        Content.Add(message);
    }
}

/// <summary>
/// Configuration options
/// </summary>
public class AIServiceOptions
{
    public string Provider { get; set; } = "OpenAI";
    public string ModelId { get; set; } = "gpt-3.5-turbo";
    public string? ApiKey { get; set; }
    public string? Endpoint { get; set; }
    public int MaxTokens { get; set; } = 1000;
    public double Temperature { get; set; } = 0.7;
}

// ============================================================================
// IMPLEMENTATIONS
// ============================================================================

/// <summary>
/// AI Service implementation using IChatClient abstraction
/// </summary>
public class AIService : IAIService
{
    private readonly IChatClient _chatClient;
    private readonly ILogger<AIService> _logger;
    private readonly AIServiceOptions _options;

    public AIService(IChatClient chatClient, ILogger<AIService> logger, IOptions<AIServiceOptions> options)
    {
        _chatClient = chatClient ?? throw new ArgumentNullException(nameof(chatClient));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _options = options.Value ?? throw new ArgumentNullException(nameof(options));
    }

    public async Task<string> GetResponseAsync(string userMessage, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Getting AI response for message: {Message}", userMessage);

            var messages = new List<ChatMessage>
            {
                new(ChatRole.User, userMessage)
            };

            var response = await _chatClient.GetResponseAsync(messages, cancellationToken);
            var responseText = response.Content.FirstOrDefault()?.Content ?? string.Empty;

            _logger.LogInformation("AI response generated successfully. Length: {Length}", responseText.Length);
            return responseText;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting AI response for message: {Message}", userMessage);
            throw;
        }
    }

    public async IAsyncEnumerable<string> GetStreamingResponseAsync(string userMessage, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting streaming AI response for message: {Message}", userMessage);

        var messages = new List<ChatMessage>
        {
            new(ChatRole.User, userMessage)
        };

        _logger.LogInformation("Calling _chatClient.GetStreamingResponseAsync with {Count} messages", messages.Count());
        
        await foreach (var update in _chatClient.GetStreamingResponseAsync(messages, cancellationToken))
        {
            _logger.LogInformation("Received streaming update: {Update}", update.Content?.FirstOrDefault()?.Content ?? "null");
            if (update.Content?.FirstOrDefault()?.Content is not null)
            {
                yield return update.Content.FirstOrDefault()!.Content;
            }
        }

        _logger.LogInformation("Streaming AI response completed for message: {Message}", userMessage);
    }

    public async Task<ArticleSummary> SummarizeArticleAsync(string content, SummarizationOptions? options = null, CancellationToken cancellationToken = default)
    {
        try
        {
            options ??= new SummarizationOptions();
            _logger.LogInformation("Summarizing article with length: {Length}", content.Length);

            var prompt = $$"""
                You are a JSON response generator. You must respond with ONLY valid JSON in the exact format specified below. Do not include any code, explanations, or other text.

                Analyze the provided article content and return a JSON object with the following structure:

                {
                    "title": "Extract or infer the title from the content",
                    "summary": "Summarize the article in no more than {{options.MaxSummaryLength}} words",
                    "tags": [{{(options.IncludeTags ? "3-5 relevant lowercase tags" : "[]")}}],
                    "keyPoints": [{{(options.MaxKeyPoints > 0 ? $"up to {options.MaxKeyPoints} key points" : "[]")}}],
                    "readingTime": {{(options.IncludeReadingTime ? "reading time in minutes" : "0")}},
                    "category": "{{(options.IncludeCategory ? "content category" : "general")}}"
                }

                Example response:
                {
                    "title": "Introduction to Machine Learning",
                    "summary": "Machine learning is a subset of artificial intelligence that enables computers to learn and improve from experience without being explicitly programmed.",
                    "tags": ["machine learning", "artificial intelligence", "technology"],
                    "keyPoints": ["ML enables computers to learn from data", "It's a subset of AI", "No explicit programming required"],
                    "readingTime": 2,
                    "category": "technology"
                }

                Now analyze this article:

                {{content}}
                """;

            var messages = new List<ChatMessage>
            {
                new(ChatRole.User, prompt)
            };

            var response = await _chatClient.GetResponseAsync(messages, cancellationToken);
            var responseText = response.Content.FirstOrDefault()?.Content ?? string.Empty;

            _logger.LogInformation("Article summarization completed. Response length: {Length}", responseText.Length);

            // Clean up the response text - remove any extra text and ensure proper JSON format
            responseText = responseText.Trim();
            if (!responseText.StartsWith("{"))
            {
                var startIndex = responseText.IndexOf("{");
                if (startIndex >= 0)
                {
                    responseText = responseText.Substring(startIndex);
                }
            }
            if (!responseText.EndsWith("}"))
            {
                responseText += "}";
            }

            // Parse the JSON response
            var summary = System.Text.Json.JsonSerializer.Deserialize<ArticleSummary>(responseText, new System.Text.Json.JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (summary == null)
            {
                throw new InvalidOperationException("Failed to parse article summary from AI response");
            }

            return summary;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error summarizing article with length: {Length}", content.Length);
            throw;
        }
    }
}

/// <summary>
/// Mock chat client for demonstration
/// </summary>
public class MockChatClient : IChatClient
{
    private readonly ILogger<MockChatClient> _logger;

    public MockChatClient(ILogger<MockChatClient> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Mock chat client processing {Count} messages", messages.Count());
        
        // Simulate AI processing delay
        await Task.Delay(1000, cancellationToken);
        
        var lastMessage = messages.LastOrDefault();
        var response = lastMessage?.Content switch
        {
            "What is the capital of France?" => "The capital of France is Paris.",
            "What is 2 + 2?" => "2 + 2 equals 4.",
            _ => "I'm a mock AI service. I can help with basic questions!"
        };

        return new ChatResponse(new ChatMessage(ChatRole.Assistant, response));
    }

    public async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Mock chat client streaming response for {Count} messages", messages.Count());
        
        var lastMessage = messages.LastOrDefault();
        var fullResponse = lastMessage?.Content switch
        {
            "Tell me a short story about a robot learning to paint." => "Once upon a time, there was a robot named ARIA who discovered the joy of painting. ARIA started with simple geometric shapes but soon began experimenting with colors and textures. Through trial and error, ARIA learned that art is not just about precision, but about expressing emotions and creativity. The robot's paintings became more beautiful with each attempt, proving that even artificial intelligence can appreciate and create beauty.",
            _ => "I'm streaming a response from the mock AI service. This demonstrates the streaming pattern for better user experience."
        };

        // Simulate streaming by breaking the response into chunks
        var words = fullResponse.Split(' ');
        for (int i = 0; i < words.Length; i++)
        {
            if (cancellationToken.IsCancellationRequested)
                yield break;

            var chunk = words[i] + (i < words.Length - 1 ? " " : "");
            yield return new ChatResponseUpdate(new ChatMessage(ChatRole.Assistant, chunk));
            
            await Task.Delay(100, cancellationToken); // Simulate streaming delay
        }
    }

    public void Dispose()
    {
        _logger.LogInformation("Mock chat client disposed");
    }
}

// ============================================================================
// MIDDLEWARE PATTERNS (Following the article's middleware composition)
// ============================================================================

/// <summary>
/// Telemetry middleware - adds observability
/// </summary>
public class TelemetryMiddleware : IChatClient
{
    private readonly IChatClient _innerClient;
    private readonly ILogger<TelemetryMiddleware> _logger;

    public TelemetryMiddleware(IChatClient innerClient, ILogger<TelemetryMiddleware> logger)
    {
        _innerClient = innerClient ?? throw new ArgumentNullException(nameof(innerClient));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, CancellationToken cancellationToken = default)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        
        try
        {
            _logger.LogInformation("Telemetry: Starting chat completion request");
            
            var response = await _innerClient.GetResponseAsync(messages, cancellationToken);
            
            stopwatch.Stop();
            _logger.LogInformation("Telemetry: Chat completion completed in {Duration}ms", stopwatch.ElapsedMilliseconds);
            
            return response;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Telemetry: Chat completion failed after {Duration}ms", stopwatch.ElapsedMilliseconds);
            throw;
        }
    }

    public async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        var tokenCount = 0;

        _logger.LogInformation("Telemetry: Starting streaming chat completion request");
        
        await foreach (var update in _innerClient.GetStreamingResponseAsync(messages, cancellationToken))
        {
            tokenCount++;
            yield return update;
        }

        stopwatch.Stop();
        _logger.LogInformation("Telemetry: Streaming chat completion completed in {Duration}ms, {TokenCount} tokens", 
            stopwatch.ElapsedMilliseconds, tokenCount);
    }

    public void Dispose()
    {
        _innerClient?.Dispose();
    }
}

/// <summary>
/// Caching middleware - adds response caching
/// </summary>
public class CachingMiddleware : IChatClient
{
    private readonly IChatClient _innerClient;
    private readonly ILogger<CachingMiddleware> _logger;
    private readonly Dictionary<string, ChatResponse> _cache = new();

    public CachingMiddleware(IChatClient innerClient, ILogger<CachingMiddleware> logger)
    {
        _innerClient = innerClient ?? throw new ArgumentNullException(nameof(innerClient));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, CancellationToken cancellationToken = default)
    {
        var cacheKey = GenerateCacheKey(messages);
        
        if (_cache.TryGetValue(cacheKey, out var cachedResponse))
        {
            _logger.LogInformation("Cache hit for chat completion request");
            return cachedResponse;
        }

        _logger.LogInformation("Cache miss for chat completion request, calling inner client");
        
        var response = await _innerClient.GetResponseAsync(messages, cancellationToken);
        _cache[cacheKey] = response;
        
        _logger.LogInformation("Cached chat completion response");
        
        return response;
    }

    public async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Streaming request - bypassing cache");
        
        await foreach (var update in _innerClient.GetStreamingResponseAsync(messages, cancellationToken))
        {
            yield return update;
        }
    }

    public void Dispose()
    {
        _innerClient?.Dispose();
    }

    private string GenerateCacheKey(IEnumerable<ChatMessage> messages)
    {
        return string.Join("|", messages.Select(m => $"{m.Role}:{m.Content}"));
    }
}

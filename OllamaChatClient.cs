using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AIProject;

/// <summary>
/// Ollama chat client implementation
/// This implements the IChatClient interface to work with Ollama API
/// </summary>
public class OllamaChatClient : IChatClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<OllamaChatClient> _logger;
    private readonly OllamaOptions _options;

    public OllamaChatClient(HttpClient httpClient, ILogger<OllamaChatClient> logger, IOptions<OllamaOptions> options)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _options = options.Value ?? throw new ArgumentNullException(nameof(options));
        
        _httpClient.BaseAddress = new Uri(_options.BaseUrl);
    }

    public async Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Sending request to Ollama with model: {Model}", _options.Model);

            var request = new OllamaRequest
            {
                Model = _options.Model,
                Messages = messages.Select(m => new OllamaMessage
                {
                    Role = m.Role.ToString().ToLower(),
                    Content = m.Content
                }).ToArray(),
                Stream = false
            };

            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("/api/chat", content, cancellationToken);
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogInformation("Raw Ollama response: {Response}", responseJson);
            
            // Try to manually extract the content from the JSON response
            try
            {
                // Parse the JSON to get the message content
                using var document = JsonDocument.Parse(responseJson);
                if (document.RootElement.TryGetProperty("message", out var messageElement) &&
                    messageElement.TryGetProperty("content", out var contentElement))
                {
                    var messageContent = contentElement.GetString();
                    if (!string.IsNullOrEmpty(messageContent))
                    {
                        _logger.LogInformation("Successfully extracted content from Ollama response. Length: {Length}", messageContent.Length);
                        
                        // Clean up the content - ensure it's valid JSON if it looks like JSON
                        if (messageContent.Trim().StartsWith("{") && !messageContent.Trim().EndsWith("}"))
                        {
                            messageContent = messageContent.Trim() + "}";
                            _logger.LogInformation("Fixed JSON content: {Content}", messageContent);
                        }
                        
                        var chatResponse = new ChatResponse(new ChatMessage(ChatRole.Assistant, messageContent));
                        _logger.LogInformation("Received response from Ollama. Length: {Length}", messageContent.Length);
                        return chatResponse;
                    }
                }
                
                _logger.LogError("Could not extract content from Ollama response. Response: {Response}", responseJson);
                throw new InvalidOperationException("No content received from Ollama");
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Failed to parse Ollama response JSON: {Response}", responseJson);
                throw new InvalidOperationException("Failed to parse Ollama response JSON", ex);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling Ollama API");
            throw;
        }
    }

    public async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting streaming request to Ollama with model: {Model}", _options.Model);

        var ollamaRequest = new OllamaRequest
        {
            Model = _options.Model,
            Messages = messages.Select(m => new OllamaMessage
            {
                Role = m.Role.ToString().ToLower(),
                Content = m.Content
            }).ToArray(),
            Stream = true
        };

        var json = JsonSerializer.Serialize(ollamaRequest);
        _logger.LogInformation("Streaming request JSON: {Json}", json);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, "/api/chat")
        {
            Content = content
        };
        var response = await _httpClient.SendAsync(httpRequest, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        response.EnsureSuccessStatusCode();
        
        _logger.LogInformation("Ollama response status: {Status}, Content-Type: {ContentType}", 
            response.StatusCode, response.Content.Headers.ContentType?.ToString() ?? "null");

        using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var reader = new StreamReader(stream);

        _logger.LogInformation("Stream opened, starting to read lines...");
        string? line;
        while ((line = await reader.ReadLineAsync()) != null && !cancellationToken.IsCancellationRequested)
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            _logger.LogInformation("Streaming line: {Line}", line);

            string? messageContent = null;
            bool isDone = false;
            
            try
            {
                // Parse the JSON to get the message content
                using var document = JsonDocument.Parse(line);
                if (document.RootElement.TryGetProperty("message", out var messageElement) &&
                    messageElement.TryGetProperty("content", out var contentElement))
                {
                    messageContent = contentElement.GetString();
                }
                
                // Check if this is the final message
                if (document.RootElement.TryGetProperty("done", out var doneElement) && 
                    doneElement.GetBoolean())
                {
                    isDone = true;
                }
            }
            catch (JsonException ex)
            {
                _logger.LogError("Failed to parse streaming line: {Line}, Error: {Error}", line, ex.Message);
                continue;
            }
            
            // Yield the content if we have any
            if (!string.IsNullOrEmpty(messageContent))
            {
                _logger.LogInformation("Streaming content: {Content}", messageContent);
                yield return new ChatResponseUpdate(new ChatMessage(ChatRole.Assistant, messageContent));
            }
            
            // Break if this is the final message
            if (isDone)
            {
                _logger.LogInformation("Streaming completed - done: true");
                break;
            }
        }

        _logger.LogInformation("Streaming response completed from Ollama");
    }

    public void Dispose()
    {
        _httpClient?.Dispose();
    }
}

/// <summary>
/// Ollama configuration options
/// </summary>
public class OllamaOptions
{
    public string BaseUrl { get; set; } = "http://localhost:11434";
    public string Model { get; set; } = "llama3.2:3b";
}

/// <summary>
/// Ollama API request structure
/// </summary>
public class OllamaRequest
{
    public string Model { get; set; } = string.Empty;
    public OllamaMessage[] Messages { get; set; } = Array.Empty<OllamaMessage>();
    public bool Stream { get; set; }
}

/// <summary>
/// Ollama message structure
/// </summary>
public class OllamaMessage
{
    [JsonPropertyName("role")]
    public string Role { get; set; } = string.Empty;
    
    [JsonPropertyName("content")]
    public string Content { get; set; } = string.Empty;
}

/// <summary>
/// Ollama API response structure
/// </summary>
public class OllamaResponse
{
    [JsonPropertyName("model")]
    public string? Model { get; set; }
    
    [JsonPropertyName("created_at")]
    public string? CreatedAt { get; set; }
    
    [JsonPropertyName("message")]
    public OllamaMessage? Message { get; set; }
    
    [JsonPropertyName("done")]
    public bool Done { get; set; }
    
    [JsonPropertyName("done_reason")]
    public string? DoneReason { get; set; }
    
    [JsonPropertyName("total_duration")]
    public long TotalDuration { get; set; }
    
    [JsonPropertyName("load_duration")]
    public long LoadDuration { get; set; }
    
    [JsonPropertyName("prompt_eval_count")]
    public int PromptEvalCount { get; set; }
    
    [JsonPropertyName("prompt_eval_duration")]
    public long PromptEvalDuration { get; set; }
    
    [JsonPropertyName("eval_count")]
    public int EvalCount { get; set; }
    
    [JsonPropertyName("eval_duration")]
    public long EvalDuration { get; set; }
}

/// <summary>
/// Ollama streaming response structure
/// </summary>
public class OllamaStreamResponse
{
    public OllamaMessage? Message { get; set; }
    public bool Done { get; set; }
}

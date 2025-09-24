using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using AIProject.Models;

namespace AIProject.Controllers;

/// <summary>
/// AI API Controller for handling chat requests
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AIController : ControllerBase
{
    private readonly IAIService _aiService;
    private readonly ILogger<AIController> _logger;

    public AIController(IAIService aiService, ILogger<AIController> logger)
    {
        _aiService = aiService ?? throw new ArgumentNullException(nameof(aiService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Get a complete AI response
    /// </summary>
    [HttpPost("chat")]
    public async Task<ActionResult<ChatResponseDto>> Chat([FromBody] ChatRequestDto request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Message))
            {
                return BadRequest("Message cannot be empty");
            }

            _logger.LogInformation("Processing chat request: {Message}", request.Message);

            var response = await _aiService.GetResponseAsync(request.Message);
            
            return Ok(new ChatResponseDto
            {
                Response = response,
                Timestamp = DateTime.UtcNow
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing chat request");
            return StatusCode(500, "An error occurred while processing your request");
        }
    }

    /// <summary>
    /// Stream AI response in real-time
    /// </summary>
    [HttpPost("chat/stream")]
    public async Task<IActionResult> ChatStream([FromBody] ChatRequestDto request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Message))
            {
                return BadRequest("Message cannot be empty");
            }

            _logger.LogInformation("Processing streaming chat request: {Message}", request.Message);
            _logger.LogInformation("AI Service type: {Type}", _aiService.GetType().Name);

            Response.ContentType = "text/event-stream";
            Response.Headers["Cache-Control"] = "no-cache";
            Response.Headers["Connection"] = "keep-alive";

            _logger.LogInformation("Starting to iterate over streaming response");
            int chunkCount = 0;
            await foreach (var chunk in _aiService.GetStreamingResponseAsync(request.Message))
            {
                chunkCount++;
                _logger.LogInformation("Received chunk {Count}: {Chunk}", chunkCount, chunk);
                var data = $"data: {System.Text.Json.JsonSerializer.Serialize(new { content = chunk })}\n\n";
                await Response.WriteAsync(data);
                await Response.Body.FlushAsync();
            }
            _logger.LogInformation("Streaming completed. Total chunks: {Count}", chunkCount);

            await Response.WriteAsync("data: [DONE]\n\n");
            await Response.Body.FlushAsync();

            return new EmptyResult();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing streaming chat request");
            return StatusCode(500, "An error occurred while processing your request");
        }
    }

    /// <summary>
    /// Summarize an article with structured output
    /// </summary>
    [HttpPost("summarize")]
    public async Task<ActionResult<ArticleSummary>> SummarizeArticle([FromBody] ArticleSummarizationRequest request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Content))
            {
                return BadRequest("Article content cannot be empty");
            }

            _logger.LogInformation("Processing article summarization request for file: {FileName}", request.FileName);

            var summary = await _aiService.SummarizeArticleAsync(request.Content, request.Options);
            
            return Ok(summary);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing article summarization request");
            return StatusCode(500, "An error occurred while processing the article");
        }
    }

    /// <summary>
    /// Upload and summarize a text file
    /// </summary>
    [HttpPost("summarize/file")]
    public async Task<ActionResult<ArticleSummary>> SummarizeFile(IFormFile file, [FromQuery] int maxSummaryLength = 100, [FromQuery] int maxKeyPoints = 5)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded");
            }

            if (file.Length > 10 * 1024 * 1024) // 10MB limit
            {
                return BadRequest("File size exceeds 10MB limit");
            }

            _logger.LogInformation("Processing file upload: {FileName}, Size: {Size}", file.FileName, file.Length);

            using var reader = new StreamReader(file.OpenReadStream());
            var content = await reader.ReadToEndAsync();

            var options = new SummarizationOptions
            {
                MaxSummaryLength = maxSummaryLength,
                MaxKeyPoints = maxKeyPoints,
                IncludeTags = true,
                IncludeCategory = true,
                IncludeReadingTime = true
            };

            var summary = await _aiService.SummarizeArticleAsync(content, options);
            
            return Ok(summary);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing file upload and summarization");
            return StatusCode(500, "An error occurred while processing the file");
        }
    }

    /// <summary>
    /// Health check endpoint
    /// </summary>
    [HttpGet("health")]
    public IActionResult Health()
    {
        return Ok(new { status = "healthy", timestamp = DateTime.UtcNow });
    }
}

/// <summary>
/// Chat request DTO
/// </summary>
public class ChatRequestDto
{
    [Required]
    public string Message { get; set; } = string.Empty;
}

/// <summary>
/// Chat response DTO
/// </summary>
public class ChatResponseDto
{
    public string Response { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
}

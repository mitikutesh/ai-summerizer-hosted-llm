using System.Text.Json.Serialization;

namespace AIProject.Models;

/// <summary>
/// Structured response for article summarization
/// Based on Milan Jovanović's patterns: https://www.milanjovanovic.tech/blog/working-with-llms-in-dotnet-using-microsoft-extensions-ai
/// </summary>
public class ArticleSummary
{
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("summary")]
    public string Summary { get; set; } = string.Empty;

    [JsonPropertyName("tags")]
    public string[] Tags { get; set; } = Array.Empty<string>();

    [JsonPropertyName("keyPoints")]
    public string[] KeyPoints { get; set; } = Array.Empty<string>();

    [JsonPropertyName("readingTime")]
    public int ReadingTimeMinutes { get; set; }

    [JsonPropertyName("category")]
    public string Category { get; set; } = string.Empty;
}

/// <summary>
/// Request model for article summarization
/// </summary>
public class ArticleSummarizationRequest
{
    public string Content { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public SummarizationOptions Options { get; set; } = new();
}

/// <summary>
/// Options for customizing summarization
/// </summary>
public class SummarizationOptions
{
    public int MaxSummaryLength { get; set; } = 100;
    public int MaxKeyPoints { get; set; } = 5;
    public bool IncludeTags { get; set; } = true;
    public bool IncludeCategory { get; set; } = true;
    public bool IncludeReadingTime { get; set; } = true;
}

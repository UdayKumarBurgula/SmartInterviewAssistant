namespace SmartInterviewAssistant.Infrastructure.Options;

public sealed class OpenRouterOptions
{
    public const string SectionName = "OpenRouter";

    public string ApiKey { get; set; } = string.Empty;
    public string Model { get; set; } = "openai/gpt-4.1-mini";
    public string BaseUrl { get; set; } = "https://openrouter.ai/api/v1";
    public string? Referer { get; set; }
    public string? AppTitle { get; set; }
}

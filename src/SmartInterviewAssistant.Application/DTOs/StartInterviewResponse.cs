namespace SmartInterviewAssistant.Application.DTOs;

public sealed class StartInterviewResponse
{
    public Guid SessionId { get; set; }
    public List<string> Skills { get; set; } = new();
    public string ExperienceLevel { get; set; } = string.Empty;
    public int Rating { get; set; }
    public List<string> Questions { get; set; } = new();
    public string FirstQuestion { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}

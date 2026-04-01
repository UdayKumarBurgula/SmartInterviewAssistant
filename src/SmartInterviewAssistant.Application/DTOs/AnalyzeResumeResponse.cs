namespace SmartInterviewAssistant.Application.DTOs;

public sealed class AnalyzeResumeResponse
{
    public List<string> Skills { get; set; } = new();
    public string ExperienceLevel { get; set; } = string.Empty;
    public int Rating { get; set; }
}

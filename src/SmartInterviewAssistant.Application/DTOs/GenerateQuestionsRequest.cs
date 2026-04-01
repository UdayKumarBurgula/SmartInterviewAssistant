namespace SmartInterviewAssistant.Application.DTOs;

public sealed class GenerateQuestionsRequest
{
    public List<string> Skills { get; set; } = new();
}

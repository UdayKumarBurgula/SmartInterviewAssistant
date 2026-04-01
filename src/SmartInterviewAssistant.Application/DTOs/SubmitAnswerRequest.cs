namespace SmartInterviewAssistant.Application.DTOs;

public sealed class SubmitAnswerRequest
{
    public Guid SessionId { get; set; }
    public string Answer { get; set; } = string.Empty;
}

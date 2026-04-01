namespace SmartInterviewAssistant.Application.DTOs;

public sealed class AnswerEvaluationResponse
{
    public int Score { get; set; }
    public string Feedback { get; set; } = string.Empty;
}

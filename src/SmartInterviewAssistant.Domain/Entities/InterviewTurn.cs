namespace SmartInterviewAssistant.Domain.Entities;

public sealed class InterviewTurn
{
    public int Order { get; set; }
    public string Question { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
    public int Score { get; set; }
    public string Feedback { get; set; } = string.Empty;
    public DateTime AnsweredAtUtc { get; set; } = DateTime.UtcNow;
}

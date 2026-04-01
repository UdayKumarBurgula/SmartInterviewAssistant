namespace SmartInterviewAssistant.Application.DTOs;

public sealed class SubmitAnswerResponse
{
    public Guid SessionId { get; set; }
    public string CurrentQuestion { get; set; } = string.Empty;
    public int Score { get; set; }
    public string Feedback { get; set; } = string.Empty;
    public bool InterviewCompleted { get; set; }
    public string? NextQuestion { get; set; }
    public FinalSummaryResponse? FinalSummary { get; set; }
}

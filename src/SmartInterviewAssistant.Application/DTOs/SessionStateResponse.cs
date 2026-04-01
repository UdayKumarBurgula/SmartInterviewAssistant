namespace SmartInterviewAssistant.Application.DTOs;

public sealed class SessionStateResponse
{
    public Guid SessionId { get; set; }
    public string Status { get; set; } = string.Empty;
    public int CurrentQuestionIndex { get; set; }
    public int TotalQuestions { get; set; }
    public string? CurrentQuestion { get; set; }
    public List<string> Skills { get; set; } = new();
    public string ExperienceLevel { get; set; } = string.Empty;
    public int ResumeRating { get; set; }
    public List<SessionTurnItem> Turns { get; set; } = new();

    public sealed class SessionTurnItem
    {
        public int Order { get; set; }
        public string Question { get; set; } = string.Empty;
        public string Answer { get; set; } = string.Empty;
        public int Score { get; set; }
        public string Feedback { get; set; } = string.Empty;
        public DateTime AnsweredAtUtc { get; set; }
    }
}

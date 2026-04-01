namespace SmartInterviewAssistant.Application.DTOs;

public sealed class FinalSummaryResponse
{
    public decimal OverallRating { get; set; }
    public List<string> Strengths { get; set; } = new();
    public List<string> Weaknesses { get; set; } = new();
    public string Recommendation { get; set; } = string.Empty;
}

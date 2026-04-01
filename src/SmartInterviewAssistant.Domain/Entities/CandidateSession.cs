using SmartInterviewAssistant.Domain.Enums;

namespace SmartInterviewAssistant.Domain.Entities;

public sealed class CandidateSession
{
    public Guid SessionId { get; set; } = Guid.NewGuid();
    public string ResumeText { get; set; } = string.Empty;
    public List<string> Skills { get; set; } = new();
    public string ExperienceLevel { get; set; } = string.Empty;
    public int ResumeRating { get; set; }
    public List<string> Questions { get; set; } = new();
    public List<InterviewTurn> Turns { get; set; } = new();
    public int CurrentQuestionIndex { get; set; }
    public InterviewStatus Status { get; set; } = InterviewStatus.NotStarted;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAtUtc { get; set; }

    public string? GetCurrentQuestion()
    {
        if (CurrentQuestionIndex < 0 || CurrentQuestionIndex >= Questions.Count)
        {
            return null;
        }

        return Questions[CurrentQuestionIndex];
    }

    public void Start()
    {
        Status = InterviewStatus.InProgress;
        CurrentQuestionIndex = 0;
    }

    public void AddTurn(string question, string answer, int score, string feedback)
    {
        Turns.Add(new InterviewTurn
        {
            Order = Turns.Count + 1,
            Question = question,
            Answer = answer,
            Score = score,
            Feedback = feedback,
            AnsweredAtUtc = DateTime.UtcNow
        });
    }

    public void MoveToNextQuestion()
    {
        CurrentQuestionIndex++;

        if (CurrentQuestionIndex >= Questions.Count)
        {
            Status = InterviewStatus.Completed;
            CompletedAtUtc = DateTime.UtcNow;
        }
    }
}

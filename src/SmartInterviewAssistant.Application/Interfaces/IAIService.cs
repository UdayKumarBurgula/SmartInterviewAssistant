using SmartInterviewAssistant.Application.DTOs;
using SmartInterviewAssistant.Domain.Entities;

namespace SmartInterviewAssistant.Application.Interfaces;

public interface IAIService
{
    Task<AnalyzeResumeResponse> AnalyzeResumeAsync(string resumeText, CancellationToken cancellationToken = default);
    Task<GenerateQuestionsResponse> GenerateQuestionsAsync(IReadOnlyCollection<string> skills, CancellationToken cancellationToken = default);
    Task<AnswerEvaluationResponse> EvaluateAnswerAsync(
        string question,
        string answer,
        IReadOnlyCollection<string> skills,
        string experienceLevel,
        CancellationToken cancellationToken = default);
    Task<FinalSummaryResponse> GenerateFinalSummaryAsync(CandidateSession session, CancellationToken cancellationToken = default);
}

using SmartInterviewAssistant.Application.DTOs;
using SmartInterviewAssistant.Application.Interfaces;
using SmartInterviewAssistant.Domain.Entities;
using SmartInterviewAssistant.Domain.Enums;

namespace SmartInterviewAssistant.Application.Services;

public sealed class InterviewOrchestrator : IInterviewOrchestrator
{
    private readonly IAIService _aiService;
    private readonly ISessionRepository _sessionRepository;

    public InterviewOrchestrator(IAIService aiService, ISessionRepository sessionRepository)
    {
        _aiService = aiService;
        _sessionRepository = sessionRepository;
    }

    public async Task<StartInterviewResponse> StartInterviewAsync(StartInterviewRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Resume))
        {
            throw new ArgumentException("Resume is required.");
        }

        AnalyzeResumeResponse analysis = await _aiService.AnalyzeResumeAsync(request.Resume, cancellationToken);
        GenerateQuestionsResponse questions = await _aiService.GenerateQuestionsAsync(analysis.Skills, cancellationToken);

        if (questions.Questions.Count == 0)
        {
            throw new InvalidOperationException("AI did not return interview questions.");
        }

        CandidateSession session = new()
        {
            ResumeText = request.Resume,
            Skills = analysis.Skills,
            ExperienceLevel = analysis.ExperienceLevel,
            ResumeRating = analysis.Rating,
            Questions = questions.Questions,
            Status = InterviewStatus.NotStarted
        };

        session.Start();
        await _sessionRepository.SaveAsync(session, cancellationToken);

        return new StartInterviewResponse
        {
            SessionId = session.SessionId,
            Skills = session.Skills,
            ExperienceLevel = session.ExperienceLevel,
            Rating = session.ResumeRating,
            Questions = session.Questions,
            FirstQuestion = session.GetCurrentQuestion() ?? string.Empty,
            Status = session.Status.ToString()
        };
    }

    public async Task<SubmitAnswerResponse> SubmitAnswerAsync(SubmitAnswerRequest request, CancellationToken cancellationToken = default)
    {
        if (request.SessionId == Guid.Empty)
        {
            throw new ArgumentException("SessionId is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Answer))
        {
            throw new ArgumentException("Answer is required.");
        }

        CandidateSession session = await _sessionRepository.GetByIdAsync(request.SessionId, cancellationToken)
            ?? throw new KeyNotFoundException("Interview session not found.");

        if (session.Status == InterviewStatus.Completed)
        {
            FinalSummaryResponse completedSummary = await _aiService.GenerateFinalSummaryAsync(session, cancellationToken);
            return new SubmitAnswerResponse
            {
                SessionId = session.SessionId,
                CurrentQuestion = string.Empty,
                Score = 0,
                Feedback = "Interview already completed.",
                InterviewCompleted = true,
                FinalSummary = completedSummary
            };
        }

        string currentQuestion = session.GetCurrentQuestion()
            ?? throw new InvalidOperationException("No active question found for this session.");

        AnswerEvaluationResponse evaluation = await _aiService.EvaluateAnswerAsync(
            currentQuestion,
            request.Answer,
            session.Skills,
            session.ExperienceLevel,
            cancellationToken);

        session.AddTurn(currentQuestion, request.Answer, evaluation.Score, evaluation.Feedback);
        session.MoveToNextQuestion();
        await _sessionRepository.UpdateAsync(session, cancellationToken);

        if (session.Status == InterviewStatus.Completed)
        {
            FinalSummaryResponse finalSummary = await _aiService.GenerateFinalSummaryAsync(session, cancellationToken);
            return new SubmitAnswerResponse
            {
                SessionId = session.SessionId,
                CurrentQuestion = currentQuestion,
                Score = evaluation.Score,
                Feedback = evaluation.Feedback,
                InterviewCompleted = true,
                FinalSummary = finalSummary
            };
        }

        return new SubmitAnswerResponse
        {
            SessionId = session.SessionId,
            CurrentQuestion = currentQuestion,
            Score = evaluation.Score,
            Feedback = evaluation.Feedback,
            InterviewCompleted = false,
            NextQuestion = session.GetCurrentQuestion()
        };
    }

    public async Task<FinalSummaryResponse> GetFinalSummaryAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        CandidateSession session = await _sessionRepository.GetByIdAsync(sessionId, cancellationToken)
            ?? throw new KeyNotFoundException("Interview session not found.");

        if (session.Turns.Count == 0)
        {
            throw new InvalidOperationException("No interview answers found yet.");
        }

        return await _aiService.GenerateFinalSummaryAsync(session, cancellationToken);
    }

    public async Task<SessionStateResponse> GetSessionStateAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        CandidateSession session = await _sessionRepository.GetByIdAsync(sessionId, cancellationToken)
            ?? throw new KeyNotFoundException("Interview session not found.");

        return new SessionStateResponse
        {
            SessionId = session.SessionId,
            Status = session.Status.ToString(),
            CurrentQuestionIndex = session.CurrentQuestionIndex,
            TotalQuestions = session.Questions.Count,
            CurrentQuestion = session.Status == InterviewStatus.Completed ? null : session.GetCurrentQuestion(),
            Skills = session.Skills,
            ExperienceLevel = session.ExperienceLevel,
            ResumeRating = session.ResumeRating,
            Turns = session.Turns.Select(t => new SessionStateResponse.SessionTurnItem
            {
                Order = t.Order,
                Question = t.Question,
                Answer = t.Answer,
                Score = t.Score,
                Feedback = t.Feedback,
                AnsweredAtUtc = t.AnsweredAtUtc
            }).ToList()
        };
    }
}

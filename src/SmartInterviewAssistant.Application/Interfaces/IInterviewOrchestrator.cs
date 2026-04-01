using SmartInterviewAssistant.Application.DTOs;

namespace SmartInterviewAssistant.Application.Interfaces;

public interface IInterviewOrchestrator
{
    Task<StartInterviewResponse> StartInterviewAsync(StartInterviewRequest request, CancellationToken cancellationToken = default);
    Task<SubmitAnswerResponse> SubmitAnswerAsync(SubmitAnswerRequest request, CancellationToken cancellationToken = default);
    Task<FinalSummaryResponse> GetFinalSummaryAsync(Guid sessionId, CancellationToken cancellationToken = default);
    Task<SessionStateResponse> GetSessionStateAsync(Guid sessionId, CancellationToken cancellationToken = default);
}

using SmartInterviewAssistant.Domain.Entities;

namespace SmartInterviewAssistant.Application.Interfaces;

public interface ISessionRepository
{
    Task SaveAsync(CandidateSession session, CancellationToken cancellationToken = default);
    Task<CandidateSession?> GetByIdAsync(Guid sessionId, CancellationToken cancellationToken = default);
    Task UpdateAsync(CandidateSession session, CancellationToken cancellationToken = default);
}

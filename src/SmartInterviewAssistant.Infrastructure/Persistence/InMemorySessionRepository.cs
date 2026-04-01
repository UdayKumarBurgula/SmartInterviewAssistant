using System.Collections.Concurrent;
using SmartInterviewAssistant.Application.Interfaces;
using SmartInterviewAssistant.Domain.Entities;

namespace SmartInterviewAssistant.Infrastructure.Persistence;

public sealed class InMemorySessionRepository : ISessionRepository
{
    private static readonly ConcurrentDictionary<Guid, CandidateSession> Store = new();

    public Task SaveAsync(CandidateSession session, CancellationToken cancellationToken = default)
    {
        Store[session.SessionId] = session;
        return Task.CompletedTask;
    }

    public Task<CandidateSession?> GetByIdAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        Store.TryGetValue(sessionId, out CandidateSession? session);
        return Task.FromResult(session);
    }

    public Task UpdateAsync(CandidateSession session, CancellationToken cancellationToken = default)
    {
        Store[session.SessionId] = session;
        return Task.CompletedTask;
    }
}

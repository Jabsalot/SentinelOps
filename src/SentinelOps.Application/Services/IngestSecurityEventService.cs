using SentinelOps.Application.Interfaces;
using SentinelOps.Core.Entities;

namespace SentinelOps.Application.Services;

public class IngestSecurityEventService
{
    private readonly ISecurityEventRepository _repository;

    public IngestSecurityEventService(
        ISecurityEventRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> ExecuteAsync(
        SecurityEvent securityEvent,
        CancellationToken cancellationToken)
    {
        securityEvent.Id = Guid.NewGuid();
        securityEvent.IngestedAt = DateTimeOffset.UtcNow;
        securityEvent.OccurredAt = securityEvent.OccurredAt.ToUniversalTime();
        securityEvent.ProcessingStatus = SecurityEventProcessingStatus.Pending;

        await _repository.AddAsync(securityEvent, cancellationToken);

        return securityEvent.Id;
    }
}
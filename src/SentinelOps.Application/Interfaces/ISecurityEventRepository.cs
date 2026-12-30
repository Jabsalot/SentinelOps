using SentinelOps.Core.Entities;

namespace SentinelOps.Application.Interfaces;

public interface ISecurityEventRepository
{
    Task AddAsync(
        SecurityEvent securityEvent,
        CancellationToken cancellationToken = default);
}
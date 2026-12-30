using SentinelOps.Application.Interfaces;
using SentinelOps.Core.Entities;

namespace SentinelOps.Infrastructure.Persistence.Repositories;

public class SecurityEventRepository : ISecurityEventRepository
{
    private readonly SentinelOpsDbContext _dbContext;

    public SecurityEventRepository(SentinelOpsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(
        SecurityEvent securityEvent,
        CancellationToken cancellationToken)
    {
        // Add the EFC to track the security event as a new entity
        // that should be inserted into the database when
        // SaveChangesAsync is called.
        _dbContext.SecurityEvents.Add(securityEvent);

        // Executes the database operation and waits for PostgreSQL to
        //  confirm the save.
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
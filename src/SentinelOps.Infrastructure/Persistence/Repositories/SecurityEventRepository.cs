using SentinelOps.Application.Interfaces;
using SentinelOps.Core.Entities;
using Microsoft.EntityFrameworkCore;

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
        foreach (var eventIndicator in securityEvent.EventIndicators)
        {
            // Get the newly constructed indicator from the event graph.
            var candidate = eventIndicator.Indicator;

            // Check whether this indicator already exists in the database.
            var existingIndicator = await _dbContext.Indicators
                .SingleOrDefaultAsync(
                    i => i.Type == candidate.Type &&
                        i.Value == candidate.Value,
                    cancellationToken);

            if (existingIndicator is null)
            {
                // This is a new IOC. Explicitly mark it for insertion.
                _dbContext.Entry(candidate).State = EntityState.Added;
            }
            else
            {
                // Reuse the existing IOC and update its observation timestamps.
                if (securityEvent.IngestedAt < existingIndicator.FirstSeenAt)
                {
                    existingIndicator.FirstSeenAt = securityEvent.IngestedAt;
                }

                if (securityEvent.IngestedAt > existingIndicator.LastSeenAt)
                {
                    existingIndicator.LastSeenAt = securityEvent.IngestedAt;
                }

                // Redirect the event association to the existing database entity.
                eventIndicator.Indicator = existingIndicator;
                eventIndicator.IndicatorId = existingIndicator.Id;
            }

            // Explicitly mark the association and its occurrences for insertion.
            _dbContext.Entry(eventIndicator).State = EntityState.Added;

            foreach (var occurrence in eventIndicator.Occurrences)
            {
                _dbContext.Entry(occurrence).State = EntityState.Added;
            }
        }

        // Mark only the security event itself as new.
        _dbContext.Entry(securityEvent).State = EntityState.Added;

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
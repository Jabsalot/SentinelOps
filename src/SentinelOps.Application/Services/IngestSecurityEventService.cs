using SentinelOps.Application.Interfaces;
using SentinelOps.Core.Entities;

namespace SentinelOps.Application.Services;

public class IngestSecurityEventService
{
    private readonly ISecurityEventRepository _repository;
    private readonly IIndicatorExtractor _indicatorExtractor;

    public IngestSecurityEventService(
        ISecurityEventRepository repository,
        IIndicatorExtractor indicatorExtractor
        )
    {
        _repository = repository;
        _indicatorExtractor = indicatorExtractor;
    }

    public async Task<Guid> ExecuteAsync(
        SecurityEvent securityEvent,
        CancellationToken cancellationToken)
    {
        // Set base properties for the security event.
        securityEvent.Id = Guid.NewGuid();
        securityEvent.IngestedAt = DateTimeOffset.UtcNow;
        securityEvent.OccurredAt = securityEvent.OccurredAt.ToUniversalTime();
        securityEvent.ProcessingStatus = SecurityEventProcessingStatus.Pending;

        // Extract indicators from the original JSON payload.
        var extractedIndicators = _indicatorExtractor.ExtractIndicators(
            securityEvent.OriginalPayload
        );

        // Group indicators by their unique identity (Type + Value).
        var indicatorGroups = extractedIndicators.GroupBy(
            x => new { x.Type, x.Value }
        );

        foreach (var group in indicatorGroups)
        {
            // Create one Indicator for each unique Type/Value combination.
            var indicator = new Indicator
            {
                Type = group.Key.Type,
                Value = group.Key.Value,
                FirstSeenAt = securityEvent.IngestedAt,
                LastSeenAt = securityEvent.IngestedAt
            };

            // Create one association between the security event and indicator.
            var eventIndicator = new EventIndicator
            {
                SecurityEventId = securityEvent.Id,
                IndicatorId = indicator.Id,
                SecurityEvent = securityEvent,
                Indicator = indicator
            };

            // Preserve every location where this indicator appeared.
            foreach (var extractedIndicator in group)
            {
                var occurrence = new EventIndicatorOccurrence
                {
                    Id = Guid.NewGuid(),
                    SecurityEventId = securityEvent.Id,
                    IndicatorId = indicator.Id,
                    FieldName = extractedIndicator.FieldName,
                    EventIndicator = eventIndicator
                };

                eventIndicator.Occurrences.Add(occurrence);
            }

            // Add the association to the security event's relationship collection.
            securityEvent.EventIndicators.Add(eventIndicator);
        }

        // Persist the security event and its complete relationship graph.
        await _repository.AddAsync(securityEvent, cancellationToken);

        return securityEvent.Id;
    }

}
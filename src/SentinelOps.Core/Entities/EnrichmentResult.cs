namespace SentinelOps.Core.Entities;

/// <summary>
/// Stores the results of threat intelligence lookups for indicators.
/// </summary>
public class EnrichmentResult
{
    public Guid Id { get; set; } = Guid.NewGuid();

    // The indicator that was investigated.
    public Guid IndicatorId { get; set; }

    // The threat intelligence provider.
    public string ProviderName { get; set; } = string.Empty;

    // The outcome of the lookup.
    public EnrichmentLookupStatus LookupStatus { get; set; }

    // When the result was retrieved.
    public DateTimeOffset RetrievedAt { get; set; }

    // When the result should be considered stale.
    public DateTimeOffset? ExpiresAt { get; set; }

    // Normalized provider response stored as JSON.
    public string ResultData { get; set; } = "{}";

    // Navigation property to the associated indicator.
    public Indicator Indicator { get; set; } = null!;
}

public enum EnrichmentLookupStatus
{
    Success,
    NotFound,
    Failed,
    RateLimited
}
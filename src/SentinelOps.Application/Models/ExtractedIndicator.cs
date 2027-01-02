using SentinelOps.Core.Entities;

namespace SentinelOps.Application.Models;

public sealed record ExtractedIndicator
{
    // Identifies IOC category
    public IndicatorType Type { get; set; }

    // Stores the normalized indicator value
    public string Value { get; set; } = string.Empty;

    // Identifies where the indicator was found
    public string FieldName { get; set; } = string.Empty;
}
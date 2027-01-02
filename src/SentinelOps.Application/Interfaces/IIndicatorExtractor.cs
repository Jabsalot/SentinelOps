using SentinelOps.Application.Models;

namespace SentinelOps.Application.Interfaces;

/// <summary>
/// Defines the capability to extract indicators from a security event payload.
/// </summary>
public interface IIndicatorExtractor
{
    IReadOnlyList<ExtractedIndicator> ExtractIndicators(
        string jsonPayload
    );
}
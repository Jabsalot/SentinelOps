namespace SentinelOps.Core.Entities;

/// <summary>
/// <para> 
/// The association connecting a particular SecurityEvent to a particular Indicator. 
/// </para>
/// 
/// <oara> 
/// This is a many-to-many relationship entity. Specifically, we have several events that 
/// can be associated with several indicators, and vice versa. 
/// </para>
/// </summary>
public class EventIndicator 
{
    public Guid SecurityEventId { get; set; }
    public Guid IndicatorId { get; set; }

    public SecurityEvent SecurityEvent { get; set; } = null!;
    public Indicator Indicator { get; set; } = null!;

    public List<EventIndicatorOccurrence> Occurrences { get; set; }
        = new List<EventIndicatorOccurrence>();
} 
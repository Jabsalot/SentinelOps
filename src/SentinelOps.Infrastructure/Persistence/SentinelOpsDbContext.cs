using Microsoft.EntityFrameworkCore;
using SentinelOps.Core.Entities;

namespace SentinelOps.Infrastructure.Persistence;

public class SentinelOpsDbContext : DbContext
{
    public SentinelOpsDbContext(
        DbContextOptions<SentinelOpsDbContext> options)
        : base(options)
    {
    }

    // Exposes security events to EF Core
    public DbSet<SecurityEvent> SecurityEvents => Set<SecurityEvent>();


    // How we define our C# entities will translate into database structure
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<SecurityEvent>(entity =>
        {
            entity.ToTable("security_events");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .HasColumnName("id");

            entity.Property(e => e.ExternalEventId)
                .HasColumnName("external_event_id")
                .HasMaxLength(255);

            entity.Property(e => e.EventType)
                .HasColumnName("event_type")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.OccurredAt)
                .HasColumnName("occurred_at")
                .IsRequired();

            entity.Property(e => e.IngestedAt)
                .HasColumnName("ingested_at")
                .IsRequired();

            entity.Property(e => e.OriginalPayload)
                .HasColumnName("original_payload")
                .HasColumnType("jsonb")
                .IsRequired();

            entity.Property(e => e.ProcessingStatus)
                .HasColumnName("processing_status")
                .HasConversion<string>()
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(e => e.RiskScore)
                .HasColumnName("risk_score");

            entity.HasIndex(e => e.OccurredAt);
            entity.HasIndex(e => e.IngestedAt);
            entity.HasIndex(e => e.ProcessingStatus);
        });
    }
}

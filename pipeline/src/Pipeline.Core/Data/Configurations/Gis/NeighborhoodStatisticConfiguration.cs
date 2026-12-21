using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pipeline.Core.Entities.Gis;

namespace Pipeline.Core.Data.Configurations.Gis;

public class NeighborhoodStatisticConfiguration : IEntityTypeConfiguration<NeighborhoodStatistic>
{
    public void Configure(EntityTypeBuilder<NeighborhoodStatistic> builder)
    {
        builder.ToTable("neighborhood_statistics", "gis");

        // Database-generated key: import-statbel inserts these rows with plain SQL.
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("id");

        builder.Property(e => e.NeighborhoodId).HasColumnName("neighborhood_id").HasMaxLength(100);
        builder.Property(e => e.Year).HasColumnName("year");
        builder.Property(e => e.MedianHousePrice).HasColumnName("median_house_price");
        builder.Property(e => e.PricePerSqm).HasColumnName("price_per_sqm");
        builder.Property(e => e.AvailableHomes).HasColumnName("available_homes");
        builder.Property(e => e.Population).HasColumnName("population");
        builder.Property(e => e.PopulationDensity).HasColumnName("population_density").HasPrecision(10, 2);
        builder.Property(e => e.AvgAge).HasColumnName("avg_age").HasPrecision(4, 1);
        builder.Property(e => e.MedianIncome).HasColumnName("median_income");
        builder.Property(e => e.GreenSpacePct).HasColumnName("green_space_pct").HasPrecision(5, 2);
        builder.Property(e => e.CreatedAt).HasColumnName("created_at")
            .HasColumnType("timestamp without time zone").HasDefaultValueSql("now()");
        builder.Property(e => e.UpdatedAt).HasColumnName("updated_at")
            .HasColumnType("timestamp without time zone").HasDefaultValueSql("now()");

        builder.HasOne<Neighborhood>().WithMany().HasForeignKey(e => e.NeighborhoodId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("fk_neighborhood_statistics_neighborhood");

        // import-statbel upserts on this pair.
        builder.HasIndex(e => new { e.NeighborhoodId, e.Year }).IsUnique()
            .HasDatabaseName("idx_stats_neighborhood_year");
        builder.HasIndex(e => e.Year).HasDatabaseName("idx_stats_year");
    }
}

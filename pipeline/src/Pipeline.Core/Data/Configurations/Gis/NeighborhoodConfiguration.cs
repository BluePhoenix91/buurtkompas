using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pipeline.Core.Entities.Gis;

namespace Pipeline.Core.Data.Configurations.Gis;

public class NeighborhoodConfiguration : IEntityTypeConfiguration<Neighborhood>
{
    public void Configure(EntityTypeBuilder<Neighborhood> builder)
    {
        builder.ToTable("neighborhoods", "gis");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("id").HasMaxLength(100);

        builder.Property(e => e.Name).HasColumnName("name").HasMaxLength(255).IsRequired();
        builder.Property(e => e.City).HasColumnName("city").HasMaxLength(100).IsRequired();
        builder.Property(e => e.Province).HasColumnName("province").HasMaxLength(100);
        builder.Property(e => e.NisCode).HasColumnName("nis_code").HasMaxLength(7).IsRequired();
        builder.Property(e => e.StatbelMunicipalityNis).HasColumnName("statbel_municipality_nis").HasMaxLength(5);
        builder.Property(e => e.SectorCount).HasColumnName("sector_count");
        builder.Property(e => e.AreaKm2).HasColumnName("area_km2").HasPrecision(10, 4);
        builder.Property(e => e.Centroid).HasColumnName("centroid").HasColumnType("geometry(Point,4326)");
        builder.Property(e => e.Boundary).HasColumnName("boundary").HasColumnType("geometry(MultiPolygon,4326)");
        builder.Property(e => e.CreatedAt).HasColumnName("created_at")
            .HasColumnType("timestamp without time zone").HasDefaultValueSql("now()");
        builder.Property(e => e.UpdatedAt).HasColumnName("updated_at")
            .HasColumnType("timestamp without time zone").HasDefaultValueSql("now()");

        builder.HasIndex(e => e.Centroid).HasMethod("gist").HasDatabaseName("idx_neighborhoods_centroid");
        builder.HasIndex(e => e.Boundary).HasMethod("gist").HasDatabaseName("idx_neighborhoods_boundary");
        builder.HasIndex(e => e.City).HasDatabaseName("idx_neighborhoods_city");
        builder.HasIndex(e => e.StatbelMunicipalityNis).HasDatabaseName("idx_neighborhoods_statbel_municipality");

        // Unique: the materialized views need one row per (nis_code, category).
        builder.HasIndex(e => e.NisCode).IsUnique().HasDatabaseName("idx_neighborhoods_nis_code");
    }
}

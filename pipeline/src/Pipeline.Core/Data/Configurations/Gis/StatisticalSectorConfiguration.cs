using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pipeline.Core.Entities.Gis;

namespace Pipeline.Core.Data.Configurations.Gis;

public class StatisticalSectorConfiguration : IEntityTypeConfiguration<StatisticalSector>
{
    public void Configure(EntityTypeBuilder<StatisticalSector> builder)
    {
        builder.ToTable("statistical_sectors", "gis");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("id").HasMaxLength(100);

        builder.Property(e => e.Name).HasColumnName("name").HasMaxLength(255).IsRequired();
        builder.Property(e => e.City).HasColumnName("city").HasMaxLength(100).IsRequired();
        builder.Property(e => e.Province).HasColumnName("province").HasMaxLength(100);
        builder.Property(e => e.NisCode).HasColumnName("nis_code").HasMaxLength(20);
        builder.Property(e => e.NeighborhoodId).HasColumnName("neighborhood_id").HasMaxLength(100);
        builder.Property(e => e.AreaKm2).HasColumnName("area_km2").HasPrecision(10, 4);
        builder.Property(e => e.Centroid).HasColumnName("centroid").HasColumnType("geometry(Point,4326)");
        builder.Property(e => e.Boundary).HasColumnName("boundary").HasColumnType("geometry(MultiPolygon,4326)");
        builder.Property(e => e.CreatedAt).HasColumnName("created_at")
            .HasColumnType("timestamp without time zone").HasDefaultValueSql("now()");
        builder.Property(e => e.UpdatedAt).HasColumnName("updated_at")
            .HasColumnType("timestamp without time zone").HasDefaultValueSql("now()");

        builder.HasOne<Neighborhood>().WithMany().HasForeignKey(e => e.NeighborhoodId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("fk_statistical_sectors_neighborhood");

        builder.HasIndex(e => e.Centroid).HasMethod("gist").HasDatabaseName("idx_statistical_sectors_centroid");
        builder.HasIndex(e => e.Boundary).HasMethod("gist").HasDatabaseName("idx_statistical_sectors_boundary");
        builder.HasIndex(e => e.City).HasDatabaseName("idx_statistical_sectors_city");
        builder.HasIndex(e => e.NeighborhoodId).HasDatabaseName("idx_statistical_sectors_neighborhood");
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pipeline.Core.Entities.Gis;

namespace Pipeline.Core.Data.Configurations.Gis;

public class PoiConfiguration : IEntityTypeConfiguration<Poi>
{
    public void Configure(EntityTypeBuilder<Poi> builder)
    {
        builder.ToTable("pois", "gis");

        // Integer key instead of a Guid: IGisRepository exposes POI IDs as int.
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("id");

        builder.Property(e => e.OsmId).HasColumnName("osm_id");
        builder.Property(e => e.Name).HasColumnName("name");
        builder.Property(e => e.Category).HasColumnName("category").HasMaxLength(50).IsRequired();
        builder.Property(e => e.Subcategory).HasColumnName("subcategory").HasMaxLength(50);
        builder.Property(e => e.Domain).HasColumnName("domain").HasMaxLength(50);
        builder.Property(e => e.Location).HasColumnName("location").HasColumnType("geometry(Point,4326)").IsRequired();
        builder.Property(e => e.Street).HasColumnName("street");
        builder.Property(e => e.HouseNumber).HasColumnName("house_number").HasMaxLength(50);
        builder.Property(e => e.PostalCode).HasColumnName("postal_code").HasMaxLength(20);
        builder.Property(e => e.City).HasColumnName("city");
        builder.Property(e => e.Phone).HasColumnName("phone");
        builder.Property(e => e.Website).HasColumnName("website");
        builder.Property(e => e.OpeningHours).HasColumnName("opening_hours");
        builder.Property(e => e.OsmTags).HasColumnName("osm_tags").HasColumnType("jsonb");
        builder.Property(e => e.CreatedAt).HasColumnName("created_at")
            .HasColumnType("timestamp without time zone").HasDefaultValueSql("now()");
        builder.Property(e => e.UpdatedAt).HasColumnName("updated_at")
            .HasColumnType("timestamp without time zone").HasDefaultValueSql("now()");

        builder.HasIndex(e => e.Location).HasMethod("gist").HasDatabaseName("idx_pois_location");
        builder.HasIndex(e => e.Category).HasDatabaseName("idx_pois_category");
        builder.HasIndex(e => e.Domain).HasDatabaseName("idx_pois_domain");
        builder.HasIndex(e => e.City).HasDatabaseName("idx_pois_city");
    }
}

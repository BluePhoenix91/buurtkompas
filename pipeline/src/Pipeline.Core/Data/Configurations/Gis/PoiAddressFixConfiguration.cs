using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pipeline.Core.Entities.Gis;

namespace Pipeline.Core.Data.Configurations.Gis;

public class PoiAddressFixConfiguration : IEntityTypeConfiguration<PoiAddressFix>
{
    public void Configure(EntityTypeBuilder<PoiAddressFix> builder)
    {
        builder.ToTable("poi_address_fixes", "gis");

        builder.HasKey(e => e.OsmId);
        builder.Property(e => e.OsmId).HasColumnName("osm_id").ValueGeneratedNever();
        builder.Property(e => e.Street).HasColumnName("street");
        builder.Property(e => e.HouseNumber).HasColumnName("house_number").HasMaxLength(50);
        builder.Property(e => e.PostalCode).HasColumnName("postal_code").HasMaxLength(20);
        builder.Property(e => e.City).HasColumnName("city");
        builder.Property(e => e.Source).HasColumnName("source").HasConversion<string>().HasMaxLength(20).IsRequired();
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pipeline.Core.Entities.Gis;

namespace Pipeline.Core.Data.Configurations.Gis;

public class SectorPostalCodeConfiguration : IEntityTypeConfiguration<SectorPostalCode>
{
    public void Configure(EntityTypeBuilder<SectorPostalCode> builder)
    {
        builder.ToTable("sector_postal_codes", "gis");

        // No foreign key: the list covers all of Belgium, statistical_sectors only Flanders and Brussels.
        builder.HasKey(e => new { e.NisCode, e.PostalCode });
        builder.Property(e => e.NisCode).HasColumnName("nis_code").HasMaxLength(20);
        builder.Property(e => e.PostalCode).HasColumnName("postal_code").HasMaxLength(4);
        builder.Property(e => e.Source).HasColumnName("source").HasConversion<string>().HasMaxLength(20).IsRequired();
    }
}

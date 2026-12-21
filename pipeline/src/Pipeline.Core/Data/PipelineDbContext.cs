using Microsoft.EntityFrameworkCore;
using Pipeline.Core.Entities.Content;
using Pipeline.Core.Entities.Gis;

namespace Pipeline.Core.Data;

public class PipelineDbContext : DbContext
{
    public PipelineDbContext(DbContextOptions<PipelineDbContext> options)
        : base(options)
    {
    }

    // Content schema entities
    public DbSet<NeighborhoodProse> NeighborhoodProse => Set<NeighborhoodProse>();
    public DbSet<ValueCardTemplate> ValueCardTemplates => Set<ValueCardTemplate>();
    public DbSet<LabelRule> LabelRules => Set<LabelRule>();

    // GIS schema entities
    public DbSet<Neighborhood> Neighborhoods => Set<Neighborhood>();
    public DbSet<StatisticalSector> StatisticalSectors => Set<StatisticalSector>();
    public DbSet<Poi> Pois => Set<Poi>();
    public DbSet<NeighborhoodStatistic> NeighborhoodStatistics => Set<NeighborhoodStatistic>();
    public DbSet<SectorPostalCode> SectorPostalCodes => Set<SectorPostalCode>();
    public DbSet<PoiAddressFix> PoiAddressFixes => Set<PoiAddressFix>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Apply all configurations from this assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PipelineDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}

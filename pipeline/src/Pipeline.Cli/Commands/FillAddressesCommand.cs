using System.CommandLine;
using Microsoft.Extensions.DependencyInjection;
using Pipeline.Core.Data.Reference;
using Pipeline.Core.Services.PoiImport;

namespace Pipeline.Cli.Commands;

/// <summary>
/// CLI command to fill in POI addresses that OpenStreetMap lacks, without downloading the POIs again.
/// import-osm does this by itself. Run this after changing poi-address-fixes.tsv or re-importing boundaries.
/// </summary>
public static class FillAddressesCommand
{
    public static Command Create(IServiceProvider services)
    {
        var command = new Command("fill-addresses", "Fill in POI addresses that OpenStreetMap lacks");

        command.SetAction(async (parseResult, cancellationToken) =>
        {
            using var scope = services.CreateScope();
            var repository = scope.ServiceProvider.GetRequiredService<IPoiStagingRepository>();

            var updated = await repository.FillAddressesAsync(ReferenceData.ReadPoiAddressFixes(), cancellationToken);

            Console.WriteLine($"Addresses filled in: {updated:N0} POIs changed.");
            return 0;
        });

        return command;
    }
}

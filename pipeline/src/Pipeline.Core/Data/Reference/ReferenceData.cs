using System.Globalization;
using Pipeline.Core.Entities.Gis;
using Pipeline.Core.Enums;

namespace Pipeline.Core.Data.Reference;

/// <summary>
/// Reads the reference files that are embedded in this assembly. Tab-separated, with a header row.
/// </summary>
public static class ReferenceData
{
    /// <summary>
    /// Postal codes per statistical sector, for all of Belgium.
    /// Source: https://github.com/mathiasleroy/Belgium-Geographic-Data
    /// </summary>
    public static List<SectorPostalCode> ReadSectorPostalCodes() =>
        ReadRows("sector-postal-codes.tsv")
            .Select(f => new SectorPostalCode { NisCode = f[0], PostalCode = f[1], Source = PostalCodeSource.List })
            .ToList();

    /// <summary>
    /// Addresses of vets and pet stores that OpenStreetMap lacks, collected in January 2026.
    /// </summary>
    public static List<PoiAddressFix> ReadPoiAddressFixes() =>
        ReadRows("poi-address-fixes.tsv")
            .Select(f => new PoiAddressFix
            {
                OsmId = long.Parse(f[0], CultureInfo.InvariantCulture),
                Street = NullIfEmpty(f[1]),
                HouseNumber = NullIfEmpty(f[2]),
                PostalCode = NullIfEmpty(f[3]),
                City = NullIfEmpty(f[4]),
                Source = Enum.Parse<AddressFixSource>(f[5])
            })
            .ToList();

    private static string? NullIfEmpty(string value) => value.Length == 0 ? null : value;

    private static IEnumerable<string[]> ReadRows(string fileName)
    {
        using var stream = typeof(ReferenceData).Assembly.GetManifestResourceStream(fileName)
            ?? throw new InvalidOperationException($"Embedded reference file not found: {fileName}");
        using var reader = new StreamReader(stream);

        reader.ReadLine(); // header
        while (reader.ReadLine() is { } line)
            yield return line.Split('\t');
    }
}

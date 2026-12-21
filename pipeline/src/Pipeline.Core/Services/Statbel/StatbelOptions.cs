namespace Pipeline.Core.Services.Statbel;

/// <summary>
/// Configuration options for Statbel data imports.
/// </summary>
public class StatbelOptions
{
    public const string SectionName = "Statbel";

    /// <summary>
    /// URL template for population data. Use {year} placeholder.
    /// Example: https://statbel.fgov.be/.../OPENDATA_SECTOREN_{year}.zip
    /// </summary>
    public string PopulationUrlTemplate { get; set; } =
        "https://statbel.fgov.be/sites/default/files/files/opendata/bevolking/sectoren/OPENDATA_SECTOREN_{year}.zip";

    /// <summary>
    /// URL for the yearly house prices Excel file (all years since 2010).
    /// Not the quarterly file: a yearly median cannot be derived from quarterly medians.
    /// </summary>
    public string HousePricesUrl { get; set; } =
        "https://statbel.fgov.be/sites/default/files/files/documents/Bouwen%20%26%20wonen/2.1%20Vastgoedprijzen/NM/NL_immo_statbel_jaar.xlsx";

    /// <summary>
    /// HTTP request timeout in seconds.
    /// </summary>
    public int TimeoutSeconds { get; set; } = 120;
}

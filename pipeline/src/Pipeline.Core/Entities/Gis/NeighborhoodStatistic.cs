namespace Pipeline.Core.Entities.Gis;

/// <summary>
/// Statbel figures for one neighborhood in one year. Null means there is no published figure.
/// Filled by import-statbel.
/// </summary>
public class NeighborhoodStatistic
{
    /// <summary>
    /// Database-generated ID.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// The neighborhood the figures are for.
    /// </summary>
    public string? NeighborhoodId { get; set; }

    /// <summary>
    /// Year of the figures.
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// Median house price in euros. This is the municipality's figure, not the neighborhood's.
    /// </summary>
    public int? MedianHousePrice { get; set; }

    /// <summary>
    /// Price per square meter in euros. No import fills this yet.
    /// </summary>
    public int? PricePerSqm { get; set; }

    /// <summary>
    /// Number of homes for sale. No import fills this yet.
    /// </summary>
    public int? AvailableHomes { get; set; }

    /// <summary>
    /// Number of inhabitants.
    /// </summary>
    public int? Population { get; set; }

    /// <summary>
    /// Inhabitants per square kilometer.
    /// </summary>
    public decimal? PopulationDensity { get; set; }

    /// <summary>
    /// Average age. No import fills this yet.
    /// </summary>
    public decimal? AvgAge { get; set; }

    /// <summary>
    /// Median income in euros. No import fills this yet.
    /// </summary>
    public int? MedianIncome { get; set; }

    /// <summary>
    /// Percentage of green space. No import fills this yet.
    /// </summary>
    public decimal? GreenSpacePct { get; set; }

    /// <summary>
    /// When the row was created.
    /// </summary>
    public DateTime? CreatedAt { get; set; }

    /// <summary>
    /// When the row was last updated.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }
}

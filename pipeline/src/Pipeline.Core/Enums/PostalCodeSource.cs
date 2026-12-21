namespace Pipeline.Core.Enums;

/// <summary>
/// Where the postal code of a statistical sector comes from.
/// </summary>
public enum PostalCodeSource
{
    List,           // Belgium Geographic Data list (Data/Reference/sector-postal-codes.tsv)
    NearestSector   // Not in the list: taken from the nearest sector in the same municipality
}

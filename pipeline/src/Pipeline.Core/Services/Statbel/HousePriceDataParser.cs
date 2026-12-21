using System.Data;
using System.Globalization;
using ExcelDataReader;
using Microsoft.Extensions.Logging;

namespace Pipeline.Core.Services.Statbel;

/// <summary>
/// Parses Statbel house price data from Excel files.
/// </summary>
public interface IHousePriceDataParser
{
    /// <summary>
    /// Parse the median price of all houses (2, 3, 4 or more facades, no apartments) per municipality.
    /// Municipalities without a published median are left out.
    /// </summary>
    /// <param name="filePath">Path to Statbel's yearly file, NL_immo_statbel_jaar.xlsx</param>
    /// <param name="year">Target year (latest in the file if null)</param>
    /// <returns>The prices and the year they are for</returns>
    /// <exception cref="InvalidOperationException">The file has another layout, or does not contain the year.</exception>
    (List<MunicipalityHousePrice> Prices, int Year) Parse(string filePath, int? year = null);
}

/// <summary>
/// Parses Statbel's yearly house price file. Layout of the sheet "Per gemeente":
/// a row with house types, below it a row with column names, below that one row per municipality per year.
/// </summary>
public class HousePriceDataParser(ILogger<HousePriceDataParser> logger) : IHousePriceDataParser
{
    private const string SheetName = "Per gemeente";
    private const string HouseType = "Alle huizen";
    private const string YearlyPeriod = "Y";

    // Required for ExcelDataReader to work on non-Windows platforms
    static HousePriceDataParser()
    {
        System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
    }

    public (List<MunicipalityHousePrice> Prices, int Year) Parse(string filePath, int? year = null)
    {
        logger.LogInformation("Parsing house price data from {FilePath}", filePath);

        using var stream = File.Open(filePath, FileMode.Open, FileAccess.Read);
        using var reader = ExcelReaderFactory.CreateReader(stream);
        var sheets = reader.AsDataSet().Tables.Cast<DataTable>().ToList();

        var sheet = sheets.FirstOrDefault(t => t.TableName.Equals(SheetName, StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidOperationException(
                $"Could not find sheet '{SheetName}'. Available sheets: {string.Join(", ", sheets.Select(t => t.TableName))}");

        var columns = FindColumns(sheet);

        // Yearly rows only: the quarterly file has the same layout, but quarterly medians are not a yearly median.
        var rows = sheet.Rows.Cast<DataRow>()
            .Skip(columns.HeaderRow + 1)
            .Where(row => Text(row[columns.Period]) == YearlyPeriod)
            .Select(row => (
                Nis: Text(row[columns.Nis]).PadLeft(5, '0'),
                Year: int.Parse(Text(row[columns.Year]), CultureInfo.InvariantCulture),
                Median: Text(row[columns.Median])))
            .ToList();

        if (rows.Count == 0)
            throw new InvalidOperationException($"Could not find yearly rows (period '{YearlyPeriod}') in {Path.GetFileName(filePath)}");

        var targetYear = year ?? rows.Max(r => r.Year);
        var rowsForYear = rows.Where(r => r.Year == targetYear).ToList();

        if (rowsForYear.Count == 0)
            throw new InvalidOperationException(
                $"Could not find house prices for {targetYear}. The file covers {rows.Min(r => r.Year)} to {rows.Max(r => r.Year)}.");

        // An empty median means Statbel did not publish one, because there were too few sales.
        var prices = rowsForYear
            .Where(r => r.Median.Length > 0)
            .Select(r => new MunicipalityHousePrice(r.Nis, ParsePrice(r.Median, r.Nis)))
            .ToList();

        logger.LogInformation(
            "Parsed {Year}: {PriceCount} municipalities with a median, {EmptyCount} without",
            targetYear, prices.Count, rowsForYear.Count - prices.Count);

        return (prices, targetYear);
    }

    private record ColumnIndices(int HeaderRow, int Nis, int Year, int Period, int Median);

    private static ColumnIndices FindColumns(DataTable sheet)
    {
        var headerRow = Enumerable.Range(0, sheet.Rows.Count)
            .FirstOrDefault(r => Enumerable.Range(0, sheet.Columns.Count).Any(c => IsHeader(sheet, r, c, "refnis")), -1);

        if (headerRow < 1)
            throw new InvalidOperationException($"Could not find the header row with 'refnis' in sheet '{sheet.TableName}'");

        // The house type is written once, above the first column of its group.
        var typeRow = sheet.Rows[headerRow - 1];
        var groupStarts = Enumerable.Range(0, sheet.Columns.Count).Where(c => Text(typeRow[c]).Length > 0).ToList();
        var groupStart = groupStarts.FirstOrDefault(
            c => Text(typeRow[c]).StartsWith(HouseType, StringComparison.OrdinalIgnoreCase), -1);

        if (groupStart < 0)
            throw new InvalidOperationException(
                $"Could not find house type '{HouseType}'. Available: {string.Join("; ", groupStarts.Select(c => Text(typeRow[c])))}");

        var groupEnd = groupStarts.FirstOrDefault(c => c > groupStart, sheet.Columns.Count);

        return new ColumnIndices(
            headerRow,
            Nis: FindColumn(sheet, headerRow, 0, groupStart, "refnis"),
            Year: FindColumn(sheet, headerRow, 0, groupStart, "jaar"),
            Period: FindColumn(sheet, headerRow, 0, groupStart, "periode"),
            Median: FindColumn(sheet, headerRow, groupStart, groupEnd, "mediaan"));
    }

    private static int FindColumn(DataTable sheet, int headerRow, int from, int to, string name)
    {
        var index = Enumerable.Range(from, to - from).FirstOrDefault(c => IsHeader(sheet, headerRow, c, name), -1);

        return index >= 0
            ? index
            : throw new InvalidOperationException($"Could not find column '{name}' in sheet '{sheet.TableName}'");
    }

    private static bool IsHeader(DataTable sheet, int row, int column, string name) =>
        Text(sheet.Rows[row][column]).StartsWith(name, StringComparison.OrdinalIgnoreCase);

    private static string Text(object? cell) =>
        Convert.ToString(cell, CultureInfo.InvariantCulture)?.Trim() ?? "";

    private static int ParsePrice(string text, string nis)
    {
        if (!decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var price) || price <= 0)
            throw new InvalidOperationException($"Could not find a valid price for municipality {nis}: '{text}'");

        return (int)Math.Round(price, MidpointRounding.AwayFromZero);
    }
}

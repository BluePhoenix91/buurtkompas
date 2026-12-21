using System.IO.Compression;
using System.Text;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Pipeline.Core.Services.Statbel;
using Xunit;

namespace Pipeline.Core.Tests.Services.Statbel;

public class HousePriceDataParserTests : IDisposable
{
    private readonly HousePriceDataParser _parser = new(Substitute.For<ILogger<HousePriceDataParser>>());
    private readonly string _tempDir = Path.Combine(Path.GetTempPath(), $"statbel_test_{Guid.NewGuid()}");

    public HousePriceDataParserTests() => Directory.CreateDirectory(_tempDir);

    public void Dispose() => Directory.Delete(_tempDir, recursive: true);

    [Fact]
    public void Parse_TakesTheMedianOfAllHouses()
    {
        var file = CreateExcel([
            new("44021", 2025, AllHouses: "111000", TwoOrThreeFacades: "222000", Apartments: "333000"),
            new("11002", 2025, AllHouses: "444000", TwoOrThreeFacades: "555000", Apartments: "666000")]);

        var (prices, year) = _parser.Parse(file, 2025);

        year.Should().Be(2025);
        prices.Should().Equal(new MunicipalityHousePrice("44021", 111000), new MunicipalityHousePrice("11002", 444000));
    }

    [Fact]
    public void Parse_UsesLatestYearWhenNotSpecified()
    {
        var file = CreateExcel([new("44021", 2025, "111000"), new("44021", 2024, "222000")]);

        var (prices, year) = _parser.Parse(file);

        year.Should().Be(2025);
        prices.Should().ContainSingle().Which.MedianHousePrice.Should().Be(111000);
    }

    [Fact]
    public void Parse_ThrowsWhenTheYearIsMissing_InsteadOfUsingAnother()
    {
        var file = CreateExcel([new("44021", 2024, "111000")]);

        var act = () => _parser.Parse(file, 2025);

        act.Should().Throw<InvalidOperationException>().WithMessage("Could not find house prices for 2025*");
    }

    [Fact]
    public void Parse_LeavesOutMunicipalitiesWithoutPublishedMedian()
    {
        var file = CreateExcel([new("44021", 2025, "111000"), new("73028", 2025, AllHouses: "", TwoOrThreeFacades: "222000")]);

        var (prices, _) = _parser.Parse(file, 2025);

        prices.Should().ContainSingle().Which.MunicipalityNis.Should().Be("44021");
    }

    [Theory]
    [InlineData("0")]
    [InlineData("x")]
    public void Parse_ThrowsOnAPriceThatIsNotAPrice(string value)
    {
        var file = CreateExcel([new("44021", 2025, value)]);

        var act = () => _parser.Parse(file, 2025);

        act.Should().Throw<InvalidOperationException>().WithMessage("*44021*");
    }

    [Fact]
    public void Parse_ThrowsOnTheQuarterlyFile()
    {
        var file = CreateExcel([new("44021", 2025, "111000", Period: "Q1")]);

        var act = () => _parser.Parse(file, 2025);

        act.Should().Throw<InvalidOperationException>().WithMessage("Could not find yearly rows*");
    }

    [Fact]
    public void Parse_ThrowsWhenTheSheetIsMissing()
    {
        var file = CreateExcel([new("44021", 2025, "111000")], sheetName: "2025");

        var act = () => _parser.Parse(file, 2025);

        act.Should().Throw<InvalidOperationException>().WithMessage("Could not find sheet 'Per gemeente'*");
    }

    private record Row(
        string Nis, int Year, string AllHouses, string TwoOrThreeFacades = "", string Apartments = "", string Period = "Y");

    /// <summary>
    /// Writes a minimal xlsx with the layout of Statbel's NL_immo_statbel_jaar.xlsx.
    /// </summary>
    private string CreateExcel(Row[] rows, string sheetName = "Per gemeente")
    {
        string[] group = ["aantal transacties", "mediaan prijs(€)", "eerste kwartiel prijs(€)", "derde kwartiel prijs(€)", ""];
        List<string[]> cells =
        [
            ["Vastgoedcategorieën op basis van", "", "", "", "", "verkopen van onroerende goederen"],
            ["", "", "", "", "", "Alle huizen met 2, 3, 4 of meer gevels", "", "", "", "", "Huizen met 2 of 3 gevels", "", "", "", "", "Appartementen"],
            ["refnis", "lokaliteit", "jaar", "periode", "", .. group, .. group, .. group],
            .. rows.Select(r => new[]
            {
                r.Nis, "X", r.Year.ToString(), r.Period, "",
                "20", r.AllHouses, "1", "2", "",
                "20", r.TwoOrThreeFacades, "3", "4", "",
                "20", r.Apartments, "5", "6", ""
            })
        ];

        var sheet = new StringBuilder();
        for (var r = 0; r < cells.Count; r++)
        {
            sheet.Append($"<row r=\"{r + 1}\">");
            for (var c = 0; c < cells[r].Length; c++)
                if (cells[r][c].Length > 0)
                    sheet.Append($"<c r=\"{(char)('A' + c)}{r + 1}\" t=\"inlineStr\"><is><t>{cells[r][c]}</t></is></c>");
            sheet.Append("</row>");
        }

        const string main = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        const string rel = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
        const string pkg = "http://schemas.openxmlformats.org/package/2006";

        var path = Path.Combine(_tempDir, "prices.xlsx");
        using var zip = ZipFile.Open(path, ZipArchiveMode.Create);
        Add("[Content_Types].xml", $"<Types xmlns=\"{pkg}/content-types\"><Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/><Default Extension=\"xml\" ContentType=\"application/xml\"/></Types>");
        Add("_rels/.rels", $"<Relationships xmlns=\"{pkg}/relationships\"><Relationship Id=\"rId1\" Type=\"{rel}/officeDocument\" Target=\"xl/workbook.xml\"/></Relationships>");
        Add("xl/_rels/workbook.xml.rels", $"<Relationships xmlns=\"{pkg}/relationships\"><Relationship Id=\"rId1\" Type=\"{rel}/worksheet\" Target=\"worksheets/sheet1.xml\"/></Relationships>");
        Add("xl/workbook.xml", $"<workbook xmlns=\"{main}\" xmlns:r=\"{rel}\"><sheets><sheet name=\"{sheetName}\" sheetId=\"1\" r:id=\"rId1\"/></sheets></workbook>");
        Add("xl/worksheets/sheet1.xml", $"<worksheet xmlns=\"{main}\"><sheetData>{sheet}</sheetData></worksheet>");
        return path;

        void Add(string name, string xml)
        {
            using var writer = new StreamWriter(zip.CreateEntry(name).Open());
            writer.Write(xml);
        }
    }
}

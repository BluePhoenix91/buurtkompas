using FluentAssertions;
using Pipeline.Core.Data.Reference;
using Pipeline.Core.Enums;
using Xunit;

namespace Pipeline.Core.Tests.Data;

public class ReferenceDataTests
{
    [Fact]
    public void SectorPostalCodes_AreCompleteAndUnique()
    {
        var codes = ReferenceData.ReadSectorPostalCodes();

        codes.Should().HaveCount(19862);
        codes.Should().OnlyContain(c => c.NisCode.Length == 9 && c.PostalCode.Length == 4 && c.PostalCode.All(char.IsDigit));
        codes.Select(c => (c.NisCode, c.PostalCode)).Should().OnlyHaveUniqueItems();
    }

    [Fact]
    public void PoiAddressFixes_AreCompleteAndUnique()
    {
        var fixes = ReferenceData.ReadPoiAddressFixes();

        fixes.Should().HaveCount(389);
        fixes.Select(f => f.OsmId).Should().OnlyHaveUniqueItems();
        fixes.Should().OnlyContain(f => f.Street != null && f.Street != "" && f.HouseNumber != "" && f.City != "");
        fixes.Count(f => f.Source == AddressFixSource.Manual).Should().Be(50);
    }
}

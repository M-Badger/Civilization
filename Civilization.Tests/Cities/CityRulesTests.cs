using Civilization.Core.Cities;
using Civilization.Core.World;

namespace Civilization.Tests.Cities;

public class CityRulesTests
{
    [Theory]
    [InlineData(TerrainType.Grassland)]
    [InlineData(TerrainType.Plains)]
    [InlineData(TerrainType.Forest)]
    [InlineData(TerrainType.Mountains)]
    public void CanFoundOn_AcceptsLandTerrain(
        TerrainType terrain)
    {
        Assert.True(CityRules.CanFoundOn(terrain));
    }

    [Fact]
    public void CanFoundOn_RejectsOcean()
    {
        Assert.False(
            CityRules.CanFoundOn(TerrainType.Ocean)
        );
    }

    [Fact]
    public void CanFoundOn_RejectsUnknownTerrain()
    {
        Assert.False(
            CityRules.CanFoundOn((TerrainType)999)
        );
    }
}
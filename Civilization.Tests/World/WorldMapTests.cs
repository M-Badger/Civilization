using Civilization.Core.World;

namespace Civilization.Tests.World;

public class WorldMapTests
{
    [Fact]
    public void Constructor_CreatesCorrectDimensions()
    {
        WorldMap world = new(80, 50);

        Assert.Equal(80, world.Width);
        Assert.Equal(50, world.Height);
    }

    [Fact]
    public void Constructor_RejectsInvalidDimensions()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new WorldMap(0, 50)
        );

        Assert.Throws<ArgumentOutOfRangeException>(
            () => new WorldMap(80, -1)
        );
    }

    [Theory]
    [InlineData(0, 0, true)]
    [InlineData(79, 49, true)]
    [InlineData(80, 49, false)]
    [InlineData(-1, 0, false)]
    [InlineData(0, 50, false)]
    public void IsValidCoordinate_ReturnsExpectedResult(
        int x,
        int y,
        bool expected)
    {
        WorldMap world = new(80, 50);

        Assert.Equal(
            expected,
            world.IsValidCoordinate(x, y)
        );
    }

    [Fact]
    public void GetTile_ReturnsCorrectTile()
    {
        WorldMap world = new(80, 50);

        MapTile tile = world.GetTile(25, 17);

        Assert.Equal(25, tile.X);
        Assert.Equal(17, tile.Y);
        Assert.Equal(TerrainType.Ocean, tile.Terrain);
    }

    [Fact]
    public void GetTile_ReturnsSameInstance()
    {
        WorldMap world = new(80, 50);

        MapTile first = world.GetTile(10, 10);
        MapTile second = world.GetTile(10, 10);

        Assert.Same(first, second);
    }

    [Fact]
    public void TryGetTile_ReturnsFalseOutsideMap()
    {
        WorldMap world = new(80, 50);

        bool found = world.TryGetTile(
            100,
            100,
            out MapTile? tile
        );

        Assert.False(found);
        Assert.Null(tile);
    }

    [Fact]
    public void GetTile_LogicalPositionMatchesStoragePosition()
    {
        WorldMap world = new(20, 20);

        MapTile storageTile = world.GetTile(3, 2);

        MapTile logicalTile = world.GetTile(
            new MapPosition(6, 2)
        );

        Assert.Same(storageTile, logicalTile);
    }
}
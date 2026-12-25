using Civilization.Core.World;

namespace Civilization.Tests.World;

public class MapTopologyTests
{
    [Fact]
    public void ValidPosition_IsRecognised()
    {
        MapTopology topology = new(20, 20);

        Assert.True(
            topology.IsValidPosition(new MapPosition(10, 10))
        );
    }

    [Fact]
    public void InvalidParity_IsRejected()
    {
        MapTopology topology = new(20, 20);

        Assert.False(
            topology.IsValidPosition(new MapPosition(10, 11))
        );
    }

    [Fact]
    public void InteriorTile_HasEightNeighbours()
    {
        MapTopology topology = new(20, 20);

        MapPosition centre = new(10, 10);

        var neighbours = topology.GetNeighbours(centre).ToList();

        Assert.Equal(8, neighbours.Count);
        Assert.Equal(8, neighbours.Distinct().Count());
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(-1, 1)]
    [InlineData(1, -1)]
    [InlineData(-1, -1)]
    [InlineData(2, 0)]
    [InlineData(-2, 0)]
    [InlineData(0, 2)]
    [InlineData(0, -2)]
    public void ExpectedNeighbours_AreAdjacent(
        int dx,
        int dy)
    {
        MapTopology topology = new(20, 20);

        MapPosition centre = new(10, 10);

        MapPosition neighbour = new(
            centre.X + dx,
            centre.Y + dy
        );

        Assert.True(
            topology.AreAdjacent(centre, neighbour)
        );
    }

    [Fact]
    public void DistantTiles_AreNotAdjacent()
    {
        MapTopology topology = new(20, 20);

        Assert.False(
            topology.AreAdjacent(
                new MapPosition(10, 10),
                new MapPosition(14, 10)
            )
        );
    }

    [Fact]
    public void CornerTile_HasFewerNeighbours()
    {
        MapTopology topology = new(20, 20);

        var neighbours =
            topology.GetNeighbours(new MapPosition(0, 0)).ToList();

        Assert.True(neighbours.Count < 8);
        Assert.All(
            neighbours,
            neighbour => Assert.True(
                topology.IsValidPosition(neighbour)
            )
        );
    }
}
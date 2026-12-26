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

    [Fact]
    public void FlatWorld_DoesNotWrapHorizontally()
    {
        MapTopology topology = new(
            20,
            20,
            wrapHorizontally: false
        );

        MapPosition left = MapCoordinates.FromStorage(0, 10);
        MapPosition right = MapCoordinates.FromStorage(19, 10);

        Assert.False(topology.AreAdjacent(left, right));
    }

    [Fact]
    public void CylindricalWorld_WrapsHorizontally()
    {
        MapTopology topology = new(
            20,
            20,
            wrapHorizontally: true
        );

        MapPosition left = MapCoordinates.FromStorage(0, 10);
        MapPosition right = MapCoordinates.FromStorage(19, 10);

        Assert.True(topology.AreAdjacent(left, right));
        Assert.True(topology.AreAdjacent(right, left));
    }

    [Fact]
    public void CylindricalWorld_WrappedNeighboursHaveValidParity()
    {
        MapTopology topology = new(
            20,
            20,
            wrapHorizontally: true
        );

        MapPosition edge = MapCoordinates.FromStorage(0, 10);

        var neighbours = topology.GetNeighbours(edge).ToList();

        Assert.All(
            neighbours,
            neighbour =>
            {
                Assert.True(neighbour.HasValidParity);
                Assert.True(topology.IsValidPosition(neighbour));
            }
        );
    }

    [Fact]
    public void CylindricalWorld_DoesNotWrapNorth()
    {
        MapTopology topology = new(
            20,
            20,
            wrapHorizontally: true
        );

        MapPosition north = MapCoordinates.FromStorage(10, 0);
        MapPosition south = MapCoordinates.FromStorage(10, 19);

        Assert.False(topology.AreAdjacent(north, south));

        Assert.All(
            topology.GetNeighbours(north),
            neighbour => Assert.True(neighbour.Y >= 0)
        );
    }

    [Fact]
    public void CylindricalWorld_DoesNotWrapSouth()
    {
        MapTopology topology = new(
            20,
            20,
            wrapHorizontally: true
        );

        MapPosition south = MapCoordinates.FromStorage(10, 19);

        Assert.All(
            topology.GetNeighbours(south),
            neighbour => Assert.True(neighbour.Y < 20)
        );
    }

    [Fact]
    public void CylindricalWorld_InteriorTileHasEightNeighbours()
    {
        MapTopology topology = new(
            20,
            20,
            wrapHorizontally: true
        );

        MapPosition centre = MapCoordinates.FromStorage(10, 10);

        var neighbours = topology.GetNeighbours(centre).ToList();

        Assert.Equal(8, neighbours.Count);
        Assert.Equal(8, neighbours.Distinct().Count());
    }

    [Fact]
    public void CylindricalWorld_HorizontalEdgeHasEightNeighbours()
    {
        MapTopology topology = new(
            20,
            20,
            wrapHorizontally: true
        );

        MapPosition edge = MapCoordinates.FromStorage(0, 10);

        var neighbours = topology.GetNeighbours(edge).ToList();

        Assert.Equal(8, neighbours.Count);
        Assert.Equal(8, neighbours.Distinct().Count());
    }

    [Fact]
    public void CylindricalWorld_RejectsInvalidParity()
    {
        MapTopology topology = new(
            20,
            20,
            wrapHorizontally: true
        );

        MapPosition invalid = new(10, 11);

        Assert.False(topology.IsValidPosition(invalid));
    }

    [Fact]
    public void NarrowCylindricalWorld_HasNoDuplicateNeighbours()
    {
        MapTopology topology = new(
            1,
            5,
            wrapHorizontally: true
        );

        MapPosition centre = MapCoordinates.FromStorage(0, 2);

        var neighbours = topology.GetNeighbours(centre).ToList();

        Assert.Equal(neighbours.Count, neighbours.Distinct().Count());
        Assert.DoesNotContain(centre, neighbours);
    }

    [Fact]
    public void CylindricalWorld_RejectsNonCanonicalPositions()
    {
        MapTopology topology = new(
            20,
            20,
            wrapHorizontally: true
        );

        Assert.False(
            topology.IsValidPosition(new MapPosition(-2, 10))
        );

        Assert.False(
            topology.IsValidPosition(new MapPosition(40, 10))
        );
    }

    [Fact]
    public void CylindricalWorld_EvenRow_WrapsUpperLeft()
    {
        MapTopology topology = new(
            20,
            20,
            wrapHorizontally: true
        );

        MapPosition start =
            MapCoordinates.FromStorage(0, 10);

        MapPosition expected =
            MapCoordinates.FromStorage(19, 9);

        Assert.True(topology.AreAdjacent(start, expected));

        Assert.Contains(
            expected,
            topology.GetNeighbours(start)
        );
    }

    [Fact]
    public void CylindricalWorld_EvenRow_WrapsLowerLeft()
    {
        MapTopology topology = new(20, 20, wrapHorizontally: true);

        MapPosition start = MapCoordinates.FromStorage(0, 10);
        MapPosition expected = MapCoordinates.FromStorage(19, 11);

        Assert.True(topology.AreAdjacent(start, expected));
        Assert.Contains(expected, topology.GetNeighbours(start));
    }

    [Fact]
    public void CylindricalWorld_OddRow_WrapsUpperRight()
    {
        MapTopology topology = new(20, 20, wrapHorizontally: true);

        MapPosition start = MapCoordinates.FromStorage(19, 11);
        MapPosition expected = MapCoordinates.FromStorage(0, 10);

        Assert.True(topology.AreAdjacent(start, expected));
        Assert.Contains(expected, topology.GetNeighbours(start));
    }

    [Fact]
    public void CylindricalWorld_OddRow_WrapsLowerRight()
    {
        MapTopology topology = new(
            20,
            20,
            wrapHorizontally: true
        );

        MapPosition start =
            MapCoordinates.FromStorage(19, 11);

        MapPosition expected =
            MapCoordinates.FromStorage(0, 12);

        Assert.True(topology.AreAdjacent(start, expected));

        Assert.Contains(
            expected,
            topology.GetNeighbours(start)
        );
    }

    [Fact]
    public void GetDistance_SamePosition_ReturnsZero()
    {
        MapTopology topology = new(20, 20);

        MapPosition position = new(10, 10);

        Assert.Equal(
            0,
            topology.GetDistance(position, position)
        );
    }

    [Fact]
    public void GetDistance_AllNeighboursAreOneStepAway()
    {
        MapTopology topology = new(20, 20);

        MapPosition centre = new(10, 10);

        foreach (MapPosition neighbour
            in topology.GetNeighbours(centre))
        {
            Assert.Equal(
                1,
                topology.GetDistance(centre, neighbour)
            );
        }
    }

    [Fact]
    public void GetDistance_IsSymmetric()
    {
        MapTopology topology = new(20, 20);

        MapPosition first = new(4, 4);
        MapPosition second = new(18, 12);

        Assert.Equal(
            topology.GetDistance(first, second),
            topology.GetDistance(second, first)
        );
    }

    [Fact]
    public void GetDistance_FlatWorld_DoesNotWrap()
    {
        MapTopology topology = new(
            20,
            20,
            wrapHorizontally: false
        );

        MapPosition left =
            MapCoordinates.FromStorage(0, 10);

        MapPosition right =
            MapCoordinates.FromStorage(19, 10);

        Assert.Equal(
            19,
            topology.GetDistance(left, right)
        );
    }

    [Fact]
    public void GetDistance_CylindricalWorld_UsesWrappedDistance()
    {
        MapTopology topology = new(
            20,
            20,
            wrapHorizontally: true
        );

        MapPosition left =
            MapCoordinates.FromStorage(0, 10);

        MapPosition right =
            MapCoordinates.FromStorage(19, 10);

        Assert.Equal(
            1,
            topology.GetDistance(left, right)
        );
    }

    [Fact]
    public void GetDistance_DiagonalWrapping_IsOneStep()
    {
        MapTopology topology = new(
            20,
            20,
            wrapHorizontally: true
        );

        MapPosition first =
            MapCoordinates.FromStorage(0, 10);

        MapPosition second =
            MapCoordinates.FromStorage(19, 9);

        Assert.Equal(
            1,
            topology.GetDistance(first, second)
        );
    }

    [Fact]
    public void GetDistance_NorthSouthDoesNotWrap()
    {
        MapTopology topology = new(
            20,
            20,
            wrapHorizontally: true
        );

        MapPosition north =
            MapCoordinates.FromStorage(10, 0);

        MapPosition south =
            MapCoordinates.FromStorage(10, 18);

        Assert.Equal(
            9,
            topology.GetDistance(north, south)
        );
    }

    [Fact]
    public void GetDistance_RejectsInvalidPositions()
    {
        MapTopology topology = new(20, 20);

        MapPosition valid = new(10, 10);
        MapPosition invalid = new(10, 11);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => topology.GetDistance(invalid, valid)
        );

        Assert.Throws<ArgumentOutOfRangeException>(
            () => topology.GetDistance(valid, invalid)
        );
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void GetDistance_MatchesShortestPath(
        bool wrapHorizontally)
    {
        const int width = 6;
        const int height = 6;

        MapTopology topology = new(
            width,
            height,
            wrapHorizontally
        );

        List<MapPosition> positions = new();

        // Generate every valid position on the map.
        for (int row = 0; row < height; row++)
        {
            for (int column = 0; column < width; column++)
            {
                positions.Add(
                    MapCoordinates.FromStorage(column, row)
                );
            }
        }

        // Compare every possible pair of positions.
        foreach (MapPosition start in positions)
        {
            foreach (MapPosition destination in positions)
            {
                long calculatedDistance =
                    topology.GetDistance(start, destination);

                int actualDistance =
                    FindShortestDistance(
                        topology,
                        start,
                        destination
                    );

                Assert.True(
                    calculatedDistance == actualDistance,
                    $"Distance mismatch from {start} " +
                    $"to {destination}. " +
                    $"Calculated: {calculatedDistance}, " +
                    $"Actual: {actualDistance}, " +
                    $"Wrapping: {wrapHorizontally}"
                );
            }
        }
    }

    private static int FindShortestDistance(
        MapTopology topology,
        MapPosition start,
        MapPosition destination)
    {
        Queue<(MapPosition Position, int Distance)> queue = new();

        HashSet<MapPosition> visited = new();

        queue.Enqueue((start, 0));
        visited.Add(start);

        while (queue.Count > 0)
        {
            var (position, distance) = queue.Dequeue();

            if (position == destination)
                return distance;

            foreach (MapPosition neighbour
                in topology.GetNeighbours(position))
            {
                if (!visited.Add(neighbour))
                    continue;

                queue.Enqueue((neighbour, distance + 1));
            }
        }

        throw new InvalidOperationException(
            "No path exists between the specified positions."
        );
    }
}
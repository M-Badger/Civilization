using Civilization.Core;
using Civilization.Core.Units;
using Civilization.Core.World;

namespace Civilization.Tests.Units;

public class UnitMovementTests
{
    private static GameState CreateGame()
    {
        WorldMap world = new(20, 20);

        // Make the map traversable for movement tests.
        for (int x = 0; x < world.Width; x++)
        {
            for (int y = 0; y < world.Height; y++)
            {
                world.GetTile(x, y).Terrain =
                    TerrainType.Grassland;
            }
        }

        return new GameState(world);
    }

    [Theory]
    [InlineData(-1, -1)]
    [InlineData(0, -1)]
    [InlineData(-1, 0)]
    [InlineData(1, 0)]
    [InlineData(-1, 1)]
    [InlineData(0, 1)]
    [InlineData(0, -2)]
    [InlineData(0, 2)]
    public void TryMoveUnit_AllowsAdjacentMovement(
        int dx,
        int dy)
    {
        GameState game = CreateGame();

        Unit settler = game.PlaceUnit(
            UnitType.Settler,
            10,
            10
        );

        bool moved = game.TryMoveUnit(
            settler.Id,
            10 + dx,
            10 + dy
        );

        Assert.True(moved);
        Assert.Equal(10 + dx, settler.X);
        Assert.Equal(10 + dy, settler.Y);
    }

    [Fact]
    public void TryMoveUnit_RejectsNonAdjacentMovement()
    {
        GameState game = CreateGame();

        Unit settler = game.PlaceUnit(
            UnitType.Settler,
            10,
            10
        );

        bool moved = game.TryMoveUnit(
            settler.Id,
            13,
            10
        );

        Assert.False(moved);
        Assert.Equal(10, settler.X);
        Assert.Equal(10, settler.Y);
    }

    [Fact]
    public void TryMoveUnit_RejectsSameTile()
    {
        GameState game = CreateGame();

        Unit settler = game.PlaceUnit(
            UnitType.Settler,
            10,
            10
        );

        bool moved = game.TryMoveUnit(
            settler.Id,
            10,
            10
        );

        Assert.False(moved);
    }

    [Fact]
    public void TryMoveUnit_RejectsOutOfBoundsMovement()
    {
        GameState game = CreateGame();

        Unit settler = game.PlaceUnit(
            UnitType.Settler,
            0,
            0
        );

        bool moved = game.TryMoveUnit(
            settler.Id,
            -1,
            0
        );

        Assert.False(moved);
        Assert.Equal(0, settler.X);
        Assert.Equal(0, settler.Y);
    }

    [Fact]
    public void TryMoveUnit_RejectsOcean()
    {
        GameState game = CreateGame();

        game.World.GetTile(11, 10).Terrain =
            TerrainType.Ocean;

        Unit settler = game.PlaceUnit(
            UnitType.Settler,
            10,
            10
        );

        bool moved = game.TryMoveUnit(
            settler.Id,
            11,
            10
        );

        Assert.False(moved);
        Assert.Equal(10, settler.X);
        Assert.Equal(10, settler.Y);
    }

    [Fact]
    public void TryMoveUnit_AllowsMovementAcrossMultipleTurns()
    {
        GameState game = CreateGame();

        Unit settler = game.PlaceUnit(
            UnitType.Settler,
            10,
            10
        );

        Assert.True(
            game.TryMoveUnit(settler.Id, 11, 10)
        );

        game.EndTurn();

        Assert.True(
            game.TryMoveUnit(settler.Id, 11, 11)
        );

        game.EndTurn();

        Assert.True(
            game.TryMoveUnit(settler.Id, 11, 12)
        );

        Assert.Equal(11, settler.X);
        Assert.Equal(12, settler.Y);
    }

    [Fact]
    public void TryMoveUnit_UsesStaggeredMapAdjacency()
    {
        GameState game = CreateGame();

        Unit settler = game.PlaceUnit(
            UnitType.Settler,
            10,
            10
        );

        bool moved = game.TryMoveUnit(
            settler.Id,
            10,
            11
        );

        Assert.True(moved);
        Assert.Equal(10, settler.X);
        Assert.Equal(11, settler.Y);
    }

    [Theory]
    [InlineData(1, -1)]
    [InlineData(1, 1)]
    public void TryMoveUnit_RejectsNonAdjacentStorageDiagonals(
        int dx,
        int dy)
    {
        GameState game = CreateGame();

        Unit settler = game.PlaceUnit(
            UnitType.Settler,
            10,
            10
        );

        bool moved = game.TryMoveUnit(
            settler.Id,
            10 + dx,
            10 + dy
        );

        Assert.False(moved);

        Assert.Equal(10, settler.X);
        Assert.Equal(10, settler.Y);
        Assert.Equal(1, settler.MovementPointsRemaining);
    }

    [Fact]
    public void TryMoveUnit_CylindricalWorld_WrapsEast()
    {
        WorldMap world = new(
            20,
            20,
            wrapHorizontally: true
        );

        world.GetTile(0, 10).Terrain =
            TerrainType.Grassland;

        GameState game = new(world);

        Unit settler = game.PlaceUnit(
            UnitType.Settler,
            19,
            10
        );

        bool moved = game.TryMoveUnit(
            settler.Id,
            0,
            10
        );

        Assert.True(moved);
        Assert.Equal(0, settler.X);
        Assert.Equal(10, settler.Y);
    }

    [Fact]
    public void TryMoveUnit_CylindricalWorld_WrapsWest()
    {
        WorldMap world = new(
            20,
            20,
            wrapHorizontally: true
        );

        world.GetTile(19, 10).Terrain =
            TerrainType.Grassland;

        GameState game = new(world);

        Unit settler = game.PlaceUnit(
            UnitType.Settler,
            0,
            10
        );

        bool moved = game.TryMoveUnit(
            settler.Id,
            19,
            10
        );

        Assert.True(moved);
        Assert.Equal(19, settler.X);
        Assert.Equal(10, settler.Y);
    }

    [Fact]
    public void TryMoveUnit_FlatWorld_RejectsSeamCrossing()
    {
        GameState game = CreateGame();

        Unit settler = game.PlaceUnit(
            UnitType.Settler,
            19,
            10
        );

        bool moved = game.TryMoveUnit(
            settler.Id,
            0,
            10
        );

        Assert.False(moved);
        Assert.Equal(19, settler.X);
    }

    [Fact]
    public void TryMoveUnit_CylindricalWorld_ConsumesMovementPoints()
    {
        WorldMap world = new(
            20,
            20,
            wrapHorizontally: true
        );

        world.GetTile(0, 10).Terrain =
            TerrainType.Grassland;

        GameState game = new(world);

        Unit settler = game.PlaceUnit(
            UnitType.Settler,
            19,
            10
        );

        Assert.True(
            game.TryMoveUnit(settler.Id, 0, 10)
        );

        Assert.Equal(0, settler.MovementPointsRemaining);

        Assert.False(
            game.TryMoveUnit(settler.Id, 19, 10)
        );
    }
}
using Civilization.Core;
using Civilization.Core.Units;
using Civilization.Core.World;

namespace Civilization.Tests.Units;

public class UnitMovementPointsTests
{
    private static GameState CreateGame()
    {
        WorldMap world = new(20, 20);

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

    [Fact]
    public void NewSettler_HasFullMovementAllowance()
    {
        GameState game = CreateGame();

        Unit settler = game.PlaceUnit(
            UnitType.Settler,
            10,
            10
        );

        Assert.Equal(1, settler.MovementPointsRemaining);
    }

    [Fact]
    public void SuccessfulMove_ConsumesMovementPoint()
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

        Assert.Equal(0, settler.MovementPointsRemaining);
    }

    [Fact]
    public void UnitCannotMoveWithoutMovementPoints()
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

        Assert.False(
            game.TryMoveUnit(settler.Id, 12, 10)
        );

        Assert.Equal(11, settler.X);
        Assert.Equal(10, settler.Y);
        Assert.Equal(0, settler.MovementPointsRemaining);
    }

    [Fact]
    public void FailedMove_DoesNotConsumeMovementPoints()
    {
        GameState game = CreateGame();

        Unit settler = game.PlaceUnit(
            UnitType.Settler,
            10,
            10
        );

        Assert.False(
            game.TryMoveUnit(settler.Id, 15, 10)
        );

        Assert.Equal(1, settler.MovementPointsRemaining);
    }

    [Fact]
    public void EndTurn_RestoresMovementPoints()
    {
        GameState game = CreateGame();

        Unit settler = game.PlaceUnit(
            UnitType.Settler,
            10,
            10
        );

        game.TryMoveUnit(settler.Id, 11, 10);

        Assert.Equal(0, settler.MovementPointsRemaining);

        game.EndTurn();

        Assert.Equal(1, settler.MovementPointsRemaining);
    }

    [Fact]
    public void EndTurn_RestoresMovementForAllUnits()
    {
        GameState game = CreateGame();

        Unit first = game.PlaceUnit(
            UnitType.Settler,
            10,
            10
        );

        Unit second = game.PlaceUnit(
            UnitType.Settler,
            15,
            15
        );

        game.TryMoveUnit(first.Id, 11, 10);
        game.TryMoveUnit(second.Id, 16, 15);

        game.EndTurn();

        Assert.Equal(1, first.MovementPointsRemaining);
        Assert.Equal(1, second.MovementPointsRemaining);
    }
}
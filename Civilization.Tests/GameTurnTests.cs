using Civilization.Core;
using Civilization.Core.Units;
using Civilization.Core.World;

namespace Civilization.Tests;

public class GameTurnTests
{
    [Fact]
    public void NewGame_StartsAtTurnOne()
    {
        GameState game = new(new WorldMap(20, 20));

        Assert.Equal(1, game.TurnNumber);
    }

    [Fact]
    public void EndTurn_IncrementsTurnNumber()
    {
        GameState game = new(new WorldMap(20, 20));

        game.EndTurn();

        Assert.Equal(2, game.TurnNumber);
    }

    [Fact]
    public void MultipleTurns_IncrementCorrectly()
    {
        GameState game = new(new WorldMap(20, 20));

        game.EndTurn();
        game.EndTurn();
        game.EndTurn();

        Assert.Equal(4, game.TurnNumber);
    }

    [Fact]
    public void NewUnit_HasFullMovementAllowance()
    {
        GameState game = new(new WorldMap(20, 20));

        game.EndTurn();

        Unit settler = game.PlaceUnit(
            UnitType.Settler,
            10,
            10
        );

        Assert.Equal(1, settler.MovementPointsRemaining);
        Assert.Equal(2, game.TurnNumber);
    }

    [Fact]
    public void EndTurn_WorksWithoutUnits()
    {
        GameState game = new(new WorldMap(20, 20));

        game.EndTurn();

        Assert.Equal(2, game.TurnNumber);
        Assert.Empty(game.Units);
    }
}
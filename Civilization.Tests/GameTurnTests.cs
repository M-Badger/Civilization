using Civilization.Core;
using Civilization.Core.Units;
using Civilization.Core.World;
using Civilization.Core.Cities;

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

    [Fact]
    public void EndTurn_AddsShieldsToCityProduction()
    {
        GameState game = CreateGameWithGrassland();

        Unit settler = game.PlaceUnit(
            UnitType.Settler,
            10,
            10
        );

        Assert.True(game.TryFoundCity(settler.Id, "Rome"));

        City city = Assert.Single(game.Cities);

        Assert.Equal(0, city.Production.AccumulatedShields);

        game.EndTurn();

        Assert.Equal(4, city.Production.AccumulatedShields);
    }

    [Fact]
    public void EndTurn_AdvancesProductionForAllCities()
    {
        GameState game = CreateGameWithGrassland();

        Unit firstSettler = game.PlaceUnit(
            UnitType.Settler,
            5,
            5
        );

        Unit secondSettler = game.PlaceUnit(
            UnitType.Settler,
            10,
            10
        );

        Assert.True(game.TryFoundCity(firstSettler.Id, "Rome"));
        Assert.True(game.TryFoundCity(secondSettler.Id, "Athens"));

        game.EndTurn();
        game.EndTurn();

        Assert.All(
            game.Cities,
            city => Assert.Equal(
                8,
                city.Production.AccumulatedShields
            )
        );
    }

    [Fact]
    public void EndTurn_CompletesProductionAndCreatesSettler()
    {
        GameState game = CreateGameWithGrassland();

        Unit founder = game.PlaceUnit(
            UnitType.Settler,
            10,
            10
        );

        Assert.True(game.TryFoundCity(founder.Id, "Rome"));

        City city = Assert.Single(game.Cities);

        city.Production.AddShields(40);

        game.EndTurn();

        Unit produced = Assert.Single(game.Units);

        Assert.Equal(UnitType.Settler, produced.Type);
        Assert.Equal(city.X, produced.X);
        Assert.Equal(city.Y, produced.Y);

        Assert.Equal(0, city.Production.AccumulatedShields);
        Assert.False(city.Production.IsComplete);

        Assert.Equal(1, city.Population);
    }

    [Fact]
    public void City_ProducesSettlerAfterTenTurns()
    {
        GameState game = CreateGameWithGrassland();

        Unit founder = game.PlaceUnit(
            UnitType.Settler,
            10,
            10
        );

        Assert.True(game.TryFoundCity(founder.Id, "Rome"));

        City city = Assert.Single(game.Cities);

        for (int turn = 0; turn < 9; turn++)
        {
            game.EndTurn();
        }

        Assert.Empty(game.Units);
        Assert.Equal(36, city.Production.AccumulatedShields);

        game.EndTurn();

        Assert.Single(game.Units);
        Assert.Equal(0, city.Production.AccumulatedShields);
        Assert.Equal(11, game.TurnNumber);
    }

    [Fact]
    public void ProducedSettlers_ReceiveUniqueIds()
    {
        GameState game = CreateGameWithGrassland();

        Unit founder = game.PlaceUnit(
            UnitType.Settler,
            10,
            10
        );

        Assert.True(game.TryFoundCity(founder.Id, "Rome"));

        for (int turn = 0; turn < 20; turn++)
        {
            game.EndTurn();
        }

        Assert.Equal(2, game.Units.Count);

        Assert.Equal(2, game.Units[0].Id);
        Assert.Equal(3, game.Units[1].Id);
    }

    [Fact]
    public void CompletedProduction_DiscardsExcessShields()
    {
        GameState game = CreateGameWithGrassland();

        Unit founder = game.PlaceUnit(
            UnitType.Settler,
            10,
            10
        );

        Assert.True(game.TryFoundCity(founder.Id, "Rome"));

        City city = Assert.Single(game.Cities);

        city.Production.AddShields(38);

        game.EndTurn();

        Assert.Single(game.Units);
        Assert.Equal(0, city.Production.AccumulatedShields);
    }

    [Fact]
    public void EndTurn_CompletedProduction_CreatesExactlyOneUnit()
    {
        GameState game = CreateGameWithGrassland();

        Unit founder = game.PlaceUnit(
            UnitType.Settler,
            10,
            10
        );

        Assert.True(game.TryFoundCity(founder.Id, "Rome"));

        City city = Assert.Single(game.Cities);

        city.Production.AddShields(40);

        game.EndTurn();

        Assert.Single(game.Units);
        Assert.Equal(0, city.Production.AccumulatedShields);
        Assert.Equal(2, game.TurnNumber);
    }

    [Fact]
    public void EndTurn_MultipleCitiesCompleteProduction()
    {
        GameState game = CreateGameWithGrassland();

        Unit first = game.PlaceUnit(
            UnitType.Settler,
            5,
            5
        );

        Unit second = game.PlaceUnit(
            UnitType.Settler,
            10,
            10
        );

        Assert.True(game.TryFoundCity(first.Id, "Rome"));
        Assert.True(game.TryFoundCity(second.Id, "Athens"));

        foreach (City city in game.Cities)
        {
            city.Production.AddShields(40);
        }

        game.EndTurn();

        Assert.Equal(2, game.Units.Count);

        Assert.Equal(0, game.Cities[0].Production.AccumulatedShields);
        Assert.Equal(0, game.Cities[1].Production.AccumulatedShields);

        Assert.Equal(2, game.TurnNumber);
    }
    
    [Fact]
    public void EndTurn_UnitIdExhaustion_DoesNotModifyGameState()
    {
        GameState game = CreateGameWithGrassland();

        // Found two cities.
        Unit firstFounder = game.PlaceUnit(
            UnitType.Settler,
            5,
            5
        );

        Unit secondFounder = game.PlaceUnit(
            UnitType.Settler,
            10,
            10
        );

        Assert.True(game.TryFoundCity(firstFounder.Id, "Rome"));
        Assert.True(game.TryFoundCity(secondFounder.Id, "Athens"));

        City rome = game.Cities[0];
        City athens = game.Cities[1];

        // Rome will complete production this turn.
        rome.Production.AddShields(36);

        // Athens is still several turns away.
        athens.Production.AddShields(20);

        // Add an existing unit and consume its movement allowance.
        Unit existingUnit = game.PlaceUnit(
            UnitType.Settler,
            15,
            15
        );

        Assert.True(
            game.TryMoveUnit(existingUnit.Id, 16, 15)
        );

        Assert.Equal(0, existingUnit.MovementPointsRemaining);

        // Simulate exhaustion of available unit IDs.
        game.SetNextUnitIdForTesting(int.MaxValue);

        int originalTurn = game.TurnNumber;
        int originalUnitCount = game.Units.Count;
        int originalRomeShields = rome.Production.AccumulatedShields;
        int originalAthensShields = athens.Production.AccumulatedShields;
        int originalMovement = existingUnit.MovementPointsRemaining;

        Assert.Throws<InvalidOperationException>(
            () => game.EndTurn()
        );

        // Verify that absolutely nothing changed.
        Assert.Equal(originalTurn, game.TurnNumber);
        Assert.Equal(originalUnitCount, game.Units.Count);

        Assert.Equal(
            originalRomeShields,
            rome.Production.AccumulatedShields
        );

        Assert.Equal(
            originalAthensShields,
            athens.Production.AccumulatedShields
        );

        Assert.Equal(
            originalMovement,
            existingUnit.MovementPointsRemaining
        );
    }

    private static GameState CreateGameWithGrassland()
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
}
using Civilization.Core;
using Civilization.Core.Units;
using Civilization.Core.World;

namespace Civilization.Tests;

public class GameStateTests
{
    [Fact]
    public void Constructor_StoresWorld()
    {
        WorldMap world = new(80, 50);

        GameState game = new(world);

        Assert.Same(world, game.World);
    }

    [Fact]
    public void Constructor_RejectsNullWorld()
    {
        Assert.Throws<ArgumentNullException>(
            () => new GameState(null!)
        );
    }

    [Fact]
    public void NewGame_HasNoUnits()
    {
        GameState game = new(new WorldMap(80, 50));

        Assert.Empty(game.Units);
    }

    [Fact]
    public void PlaceUnit_AddsUnitToGame()
    {
        GameState game = new(new WorldMap(80, 50));

        Unit settler = game.PlaceUnit(
            UnitType.Settler,
            10,
            15
        );

        Assert.Single(game.Units);
        Assert.Same(settler, game.Units[0]);
    }

    [Fact]
    public void PlaceUnit_AssignsUniqueIds()
    {
        GameState game = new(new WorldMap(80, 50));

        Unit first = game.PlaceUnit(
            UnitType.Settler,
            10,
            15
        );

        Unit second = game.PlaceUnit(
            UnitType.Settler,
            20,
            25
        );

        Assert.Equal(1, first.Id);
        Assert.Equal(2, second.Id);
        Assert.NotEqual(first.Id, second.Id);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(79, 49)]
    public void PlaceUnit_AcceptsValidBoundaryCoordinates(
        int x,
        int y)
    {
        GameState game = new(new WorldMap(80, 50));

        Unit unit = game.PlaceUnit(
            UnitType.Settler,
            x,
            y
        );

        Assert.Equal(x, unit.X);
        Assert.Equal(y, unit.Y);
    }

    [Theory]
    [InlineData(-1, 10)]
    [InlineData(80, 10)]
    [InlineData(10, -1)]
    [InlineData(10, 50)]
    public void PlaceUnit_RejectsOutOfBoundsCoordinates(
        int x,
        int y)
    {
        GameState game = new(new WorldMap(80, 50));

        Assert.Throws<ArgumentOutOfRangeException>(
            () => game.PlaceUnit(
                UnitType.Settler,
                x,
                y
            )
        );

        Assert.Empty(game.Units);
    }

    [Fact]
    public void FailedPlacement_DoesNotConsumeUnitId()
    {
        GameState game = new(new WorldMap(80, 50));

        Assert.Throws<ArgumentOutOfRangeException>(
            () => game.PlaceUnit(
                UnitType.Settler,
                100,
                100
            )
        );

        Unit settler = game.PlaceUnit(
            UnitType.Settler,
            10,
            15
        );

        Assert.Equal(1, settler.Id);
    }

    [Fact]
    public void UnitsCollection_CannotBeModifiedExternally()
    {
        GameState game = new(new WorldMap(80, 50));

        game.PlaceUnit(UnitType.Settler, 10, 15);

        IList<Unit> units = Assert.IsAssignableFrom<IList<Unit>>(
            game.Units
        );

        Assert.Throws<NotSupportedException>(
            () => units.Clear()
        );

        Assert.Single(game.Units);
    }

    [Fact]
    public void SeparateGames_HaveIndependentUnitIds()
    {
        GameState firstGame = new(new WorldMap(80, 50));
        GameState secondGame = new(new WorldMap(80, 50));

        Unit first = firstGame.PlaceUnit(
            UnitType.Settler,
            10,
            15
        );

        Unit second = secondGame.PlaceUnit(
            UnitType.Settler,
            20,
            25
        );

        Assert.Equal(1, first.Id);
        Assert.Equal(1, second.Id);
    }
}
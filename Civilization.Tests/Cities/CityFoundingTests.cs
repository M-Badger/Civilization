using Civilization.Core;
using Civilization.Core.Cities;
using Civilization.Core.Units;
using Civilization.Core.World;

namespace Civilization.Tests.Cities;

public class CityFoundingTests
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
    public void NewGame_HasNoCities()
    {
        GameState game = CreateGame();

        Assert.Empty(game.Cities);
    }

    [Fact]
    public void TryFoundCity_CreatesCity()
    {
        GameState game = CreateGame();

        Unit settler = game.PlaceUnit(
            UnitType.Settler,
            10,
            15
        );

        bool founded = game.TryFoundCity(
            settler.Id,
            "Rome"
        );

        Assert.True(founded);

        City city = Assert.Single(game.Cities);

        Assert.Equal(1, city.Id);
        Assert.Equal("Rome", city.Name);
        Assert.Equal(10, city.X);
        Assert.Equal(15, city.Y);
        Assert.Equal(1, city.Population);
    }

    [Fact]
    public void TryFoundCity_ConsumesSettler()
    {
        GameState game = CreateGame();

        Unit settler = game.PlaceUnit(
            UnitType.Settler,
            10,
            15
        );

        Assert.True(
            game.TryFoundCity(settler.Id, "Rome")
        );

        Assert.Empty(game.Units);
        Assert.Single(game.Cities);
    }

    [Fact]
    public void TryFoundCity_RejectsUnknownUnit()
    {
        GameState game = CreateGame();

        bool founded = game.TryFoundCity(
            999,
            "Rome"
        );

        Assert.False(founded);
        Assert.Empty(game.Cities);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void TryFoundCity_RejectsInvalidName(
        string? name)
    {
        GameState game = CreateGame();

        Unit settler = game.PlaceUnit(
            UnitType.Settler,
            10,
            15
        );

        bool founded = game.TryFoundCity(
            settler.Id,
            name!
        );

        Assert.False(founded);
        Assert.Empty(game.Cities);
        Assert.Single(game.Units);
    }

    [Fact]
    public void TryFoundCity_RejectsOcean()
    {
        GameState game = CreateGame();

        game.World.GetTile(10, 15).Terrain =
            TerrainType.Ocean;

        Unit settler = game.PlaceUnit(
            UnitType.Settler,
            10,
            15
        );

        bool founded = game.TryFoundCity(
            settler.Id,
            "Rome"
        );

        Assert.False(founded);
        Assert.Empty(game.Cities);
        Assert.Single(game.Units);
    }

    [Fact]
    public void TryFoundCity_RejectsOccupiedCityTile()
    {
        GameState game = CreateGame();

        Unit first = game.PlaceUnit(
            UnitType.Settler,
            10,
            15
        );

        Assert.True(
            game.TryFoundCity(first.Id, "Rome")
        );

        Unit second = game.PlaceUnit(
            UnitType.Settler,
            10,
            15
        );

        bool founded = game.TryFoundCity(
            second.Id,
            "Athens"
        );

        Assert.False(founded);
        Assert.Single(game.Cities);
        Assert.Single(game.Units);
    }

    [Fact]
    public void TryFoundCity_AssignsUniqueCityIds()
    {
        GameState game = CreateGame();

        Unit first = game.PlaceUnit(
            UnitType.Settler,
            10,
            15
        );

        Unit second = game.PlaceUnit(
            UnitType.Settler,
            15,
            10
        );

        Assert.True(
            game.TryFoundCity(first.Id, "Rome")
        );

        Assert.True(
            game.TryFoundCity(second.Id, "Athens")
        );

        Assert.Equal(1, game.Cities[0].Id);
        Assert.Equal(2, game.Cities[1].Id);
    }

    [Fact]
    public void FailedFounding_DoesNotConsumeCityId()
    {
        GameState game = CreateGame();

        Unit settler = game.PlaceUnit(
            UnitType.Settler,
            10,
            15
        );

        Assert.False(
            game.TryFoundCity(settler.Id, "")
        );

        Assert.True(
            game.TryFoundCity(settler.Id, "Rome")
        );

        Assert.Equal(1, game.Cities[0].Id);
    }

    [Fact]
    public void TryFoundCity_AllowsSettlerWithNoMovementPoints()
    {
        GameState game = CreateGame();

        Unit settler = game.PlaceUnit(
            UnitType.Settler,
            10,
            15
        );

        Assert.True(
            game.TryMoveUnit(settler.Id, 11, 15)
        );

        Assert.Equal(
            0,
            settler.MovementPointsRemaining
        );

        Assert.True(
            game.TryFoundCity(settler.Id, "Rome")
        );

        Assert.Single(game.Cities);
        Assert.Empty(game.Units);
    }

    [Fact]
    public void CitiesCollection_CannotBeModifiedExternally()
    {
        GameState game = CreateGame();

        Unit settler = game.PlaceUnit(
            UnitType.Settler,
            10,
            15
        );

        game.TryFoundCity(settler.Id, "Rome");

        IList<City> cities =
            Assert.IsAssignableFrom<IList<City>>(
                game.Cities
            );

        Assert.Throws<NotSupportedException>(
            () => cities.Clear()
        );

        Assert.Single(game.Cities);
    }
}
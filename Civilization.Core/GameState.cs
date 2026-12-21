using Civilization.Core.Units;
using Civilization.Core.World;
using Civilization.Core.Cities;

namespace Civilization.Core;

public sealed class GameState
{
    private readonly List<Unit> _units = new();

    private readonly IReadOnlyList<Unit> _readOnlyUnits;

    private int _nextUnitId = 1;

    private readonly List<City> _cities = new();

    private readonly IReadOnlyList<City> _readOnlyCities;

    private int _nextCityId = 1;

    public IReadOnlyList<City> Cities => _readOnlyCities;

    public WorldMap World { get; }

    public IReadOnlyList<Unit> Units => _readOnlyUnits;

    public int TurnNumber { get; private set; } = 1;

    public GameState(WorldMap world)
    {
        World = world ??
            throw new ArgumentNullException(nameof(world));

        _readOnlyUnits = _units.AsReadOnly();
        _readOnlyCities = _cities.AsReadOnly();
    }

    public Unit PlaceUnit(
        UnitType type,
        int x,
        int y)
    {
        if (!World.IsValidCoordinate(x, y))
        {
            throw new ArgumentOutOfRangeException(
                nameof(x),
                $"Position ({x}, {y}) is outside the world map."
            );
        }

        // Validate the unit type before assigning an ID.
        UnitDefinitions.Get(type);

        Unit unit = new(
            id: _nextUnitId,
            type: type,
            x: x,
            y: y
        );

        _units.Add(unit);

        _nextUnitId++;

        return unit;
    }

    public bool TryMoveUnit(
        int unitId,
        int destinationX,
        int destinationY)
    {
        Unit? unit = _units.Find(u => u.Id == unitId);

        if (unit is null)
            return false;

        // No movement allowance remaining.
        if (unit.MovementPointsRemaining < 1)
            return false;

        // Destination must be inside the map.
        if (!World.IsValidCoordinate(destinationX, destinationY))
            return false;

        int dx = Math.Abs(destinationX - unit.X);
        int dy = Math.Abs(destinationY - unit.Y);

        // Only adjacent tiles are allowed.
        if (dx > 1 || dy > 1)
            return false;

        // Moving to the same tile is invalid.
        if (dx == 0 && dy == 0)
            return false;

        MapTile destination = World.GetTile(
            destinationX,
            destinationY
        );

        // Land units cannot enter ocean tiles.
        if (destination.Terrain == TerrainType.Ocean)
            return false;

        const int movementCost = 1;

        if (unit.MovementPointsRemaining < movementCost)
            return false;

        unit.MoveTo(
            destinationX,
            destinationY,
            movementCost
        );

        return true;
    }

    public bool TryFoundCity(int settlerId, string cityName)
    {
        // Find the unit attempting to found the city.
        Unit? settler = _units.Find(
            unit => unit.Id == settlerId
        );

        if (settler is null)
            return false;

        // Only Settlers can found cities.
        if (settler.Type != UnitType.Settler)
            return false;

        // Validate the city name.
        if (string.IsNullOrWhiteSpace(cityName))
            return false;

        // Validate the Settler's location.
        if (!World.IsValidCoordinate(settler.X, settler.Y))
            return false;

        MapTile tile = World.GetTile(
            settler.X,
            settler.Y
        );

        // Check whether the terrain permits founding.
        if (!CityRules.CanFoundOn(tile.Terrain))
            return false;

        // Prevent two cities occupying the same tile.
        if (_cities.Any(city =>
            city.X == settler.X &&
            city.Y == settler.Y))
        {
            return false;
        }

        // Avoid overflowing the city ID counter.
        if (_nextCityId == int.MaxValue)
            return false;

        // All validation has succeeded.
        City city = new(
            id: _nextCityId,
            name: cityName,
            x: settler.X,
            y: settler.Y
        );

        // Commit the founding operation.
        _cities.Add(city);
        _units.Remove(settler);

        _nextCityId++;

        return true;
    }

    public void EndTurn()
    {
        if (TurnNumber == int.MaxValue)
            throw new InvalidOperationException(
                "Maximum turn number reached."
            );

        foreach (Unit unit in _units)
        {
            unit.ResetMovementPoints();
        }

        TurnNumber++;
    }
}
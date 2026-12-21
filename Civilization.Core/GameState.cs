using Civilization.Core.Units;
using Civilization.Core.World;

namespace Civilization.Core;

public sealed class GameState
{
    private readonly List<Unit> _units = new();

    private readonly IReadOnlyList<Unit> _readOnlyUnits;

    private int _nextUnitId = 1;

    public WorldMap World { get; }

    public IReadOnlyList<Unit> Units => _readOnlyUnits;

    public GameState(WorldMap world)
    {
        World = world ?? throw new ArgumentNullException(nameof(world));

        _readOnlyUnits = _units.AsReadOnly();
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

        if (!Enum.IsDefined(type))
        {
            throw new ArgumentOutOfRangeException(nameof(type));
        }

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

        // Destination must be inside the map.
        if (!World.IsValidCoordinate(destinationX, destinationY))
            return false;

        int dx = Math.Abs(destinationX - unit.X);
        int dy = Math.Abs(destinationY - unit.Y);

        // Only adjacent tiles are allowed.
        if (dx > 1 || dy > 1)
            return false;

        // Moving to the same tile is not a valid move.
        if (dx == 0 && dy == 0)
            return false;

        MapTile destination = World.GetTile(
            destinationX,
            destinationY
        );

        // Land units cannot enter ocean tiles.
        if (destination.Terrain == TerrainType.Ocean)
            return false;

        unit.SetPosition(destinationX, destinationY);

        return true;
    }
}
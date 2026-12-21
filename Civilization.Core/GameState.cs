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
}
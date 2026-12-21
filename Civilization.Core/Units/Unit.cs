namespace Civilization.Core.Units;

public sealed class Unit
{
    public int Id { get; }

    public UnitType Type { get; }

    public int X { get; private set; }

    public int Y { get; private set; }

    internal Unit(
        int id,
        UnitType type,
        int x,
        int y)
    {
        if (id < 1)
            throw new ArgumentOutOfRangeException(nameof(id));

        if (!Enum.IsDefined(type))
            throw new ArgumentOutOfRangeException(nameof(type));

        Id = id;
        Type = type;
        X = x;
        Y = y;
    }

    internal void SetPosition(int x, int y)
    {
        X = x;
        Y = y;
    }
}
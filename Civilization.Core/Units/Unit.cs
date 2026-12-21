namespace Civilization.Core.Units;

public sealed class Unit
{
    public int Id { get; }

    public UnitType Type { get; }

    public int X { get; private set; }

    public int Y { get; private set; }

    public int MovementPointsRemaining { get; private set; }

    internal Unit(
        int id,
        UnitType type,
        int x,
        int y)
    {
        if (id < 1)
            throw new ArgumentOutOfRangeException(nameof(id));

        UnitDefinition definition = UnitDefinitions.Get(type);

        Id = id;
        Type = type;
        X = x;
        Y = y;

        MovementPointsRemaining = definition.MovementPoints;
    }

    internal void MoveTo(int x, int y, int movementCost)
    {
        if (movementCost <= 0 ||
            movementCost > MovementPointsRemaining)
        {
            throw new ArgumentOutOfRangeException(
                nameof(movementCost)
            );
        }

        X = x;
        Y = y;

        MovementPointsRemaining -= movementCost;
    }

    internal void ResetMovementPoints()
    {
        MovementPointsRemaining =
            UnitDefinitions.Get(Type).MovementPoints;
    }
}
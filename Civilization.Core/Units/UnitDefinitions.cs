namespace Civilization.Core.Units;

public static class UnitDefinitions
{
    private static readonly UnitDefinition Settler = new(
        UnitType.Settler,
        MovementPoints: 1
    );

    public static UnitDefinition Get(UnitType type)
    {
        return type switch
        {
            UnitType.Settler => Settler,

            _ => throw new ArgumentOutOfRangeException(
                nameof(type),
                $"Unknown unit type: {type}"
            )
        };
    }
}
namespace Civilization.Core.Units;

public sealed record UnitDefinition(
    UnitType Type,
    int MovementPoints
);
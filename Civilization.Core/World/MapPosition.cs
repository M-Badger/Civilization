namespace Civilization.Core.World;

public readonly record struct MapPosition(int X, int Y)
{
    public bool HasValidParity =>
        (X & 1) == (Y & 1);
}
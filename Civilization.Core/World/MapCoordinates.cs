namespace Civilization.Core.World;

public static class MapCoordinates
{
    public static MapPosition FromStorage(int column, int row)
    {
        return new MapPosition(
            checked(2 * column + (row & 1)),
            row
        );
    }

    public static (int Column, int Row) ToStorage(
        MapPosition position)
    {
        if (!position.HasValidParity)
        {
            throw new ArgumentException(
                "Invalid doubled-coordinate parity.",
                nameof(position)
            );
        }

        return (
            (position.X - (position.Y & 1)) / 2,
            position.Y
        );
    }
}
namespace Civilization.Core.World;

public sealed class MapTopology
{
    public int Width { get; }
    public int Height { get; }

    public MapTopology(int width, int height)
    {
        if (width <= 0)
            throw new ArgumentOutOfRangeException(nameof(width));

        if (height <= 0)
            throw new ArgumentOutOfRangeException(nameof(height));

        Width = width;
        Height = height;
    }

    public bool IsValidPosition(MapPosition position)
    {
        if (!position.HasValidParity)
            return false;

        var (column, row) = MapCoordinates.ToStorage(position);

        return column >= 0 &&
               column < Width &&
               row >= 0 &&
               row < Height;
    }

    public IEnumerable<MapPosition> GetNeighbours(
        MapPosition position)
    {
        if (!IsValidPosition(position))
            yield break;

        // Four diagonal neighbours.
        int[] diagonalOffsets = { -1, 1 };

        foreach (int dx in diagonalOffsets)
        {
            foreach (int dy in diagonalOffsets)
            {
                MapPosition neighbour = new(
                    position.X + dx,
                    position.Y + dy
                );

                if (IsValidPosition(neighbour))
                    yield return neighbour;
            }
        }

        // Two horizontal neighbours.
        foreach (int dx in new[] { -2, 2 })
        {
            MapPosition neighbour = new(
                position.X + dx,
                position.Y
            );

            if (IsValidPosition(neighbour))
                yield return neighbour;
        }

        // Two vertical neighbours.
        foreach (int dy in new[] { -2, 2 })
        {
            MapPosition neighbour = new(
                position.X,
                position.Y + dy
            );

            if (IsValidPosition(neighbour))
                yield return neighbour;
        }
    }

    public bool AreAdjacent(
        MapPosition first,
        MapPosition second)
    {
        if (!IsValidPosition(first) ||
            !IsValidPosition(second))
        {
            return false;
        }

        return GetNeighbours(first).Contains(second);
    }
}
namespace Civilization.Core.World;

public sealed class MapTopology
{
    public int Width { get; }
    public int Height { get; }

    public bool WrapHorizontally { get; }

    public MapTopology(
        int width,
        int height,
        bool wrapHorizontally = false)
    {
        if (width <= 0)
            throw new ArgumentOutOfRangeException(nameof(width));

        if (height <= 0)
            throw new ArgumentOutOfRangeException(nameof(height));

        Width = width;
        Height = height;
        WrapHorizontally = wrapHorizontally;
    }

    public bool IsValidPosition(MapPosition position)
    {
        if (!position.HasValidParity)
            return false;

        // Public positions must use canonical coordinates.
        // Wrapping applies to neighbour calculations,
        // not arbitrary out-of-range input positions.

        long column =
            ((long)position.X - (position.Y & 1)) / 2;

        return column >= 0 &&
               column < Width &&
               position.Y >= 0 &&
               position.Y < Height;
    }

    public IEnumerable<MapPosition> GetNeighbours(
        MapPosition position)
    {
        if (!IsValidPosition(position))
            yield break;

        // Offsets in doubled logical coordinates.
        (int Dx, int Dy)[] offsets =
        {
            (-1, -1),
            ( 1, -1),
            (-1,  1),
            ( 1,  1),

            (-2,  0),
            ( 2,  0),

            ( 0, -2),
            ( 0,  2)
        };

        HashSet<MapPosition> visited = new();

        foreach (var (dx, dy) in offsets)
        {
            long x = (long)position.X + dx;
            long y = (long)position.Y + dy;

            // North and south never wrap.
            if (y < 0 || y >= Height)
                continue;

            if (WrapHorizontally)
            {
                long period = 2L * Width;

                // Mathematical modulo, including negative values.
                x = ((x % period) + period) % period;
            }

            // Check before converting back to int.
            if (x < int.MinValue || x > int.MaxValue)
                continue;

            MapPosition neighbour = new(
                (int)x,
                (int)y
            );

            if (!IsValidPosition(neighbour))
                continue;

            // Narrow maps can wrap onto the same tile
            // or produce duplicate neighbours.
            if (neighbour == position)
                continue;

            if (visited.Add(neighbour))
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

    public long GetDistance(
    MapPosition first,
    MapPosition second)
    {
        if (!IsValidPosition(first))
        {
            throw new ArgumentOutOfRangeException(
                nameof(first),
                "Invalid starting map position."
            );
        }

        if (!IsValidPosition(second))
        {
            throw new ArgumentOutOfRangeException(
                nameof(second),
                "Invalid destination map position."
            );
        }

        long dx = Math.Abs(
            (long)second.X - first.X
        );

        long dy = Math.Abs(
            (long)second.Y - first.Y
        );

        if (WrapHorizontally)
        {
            long period = 2L * Width;

            dx = Math.Min(
                dx,
                period - dx
            );
        }

        return (dx + dy) / 2;
    }
}
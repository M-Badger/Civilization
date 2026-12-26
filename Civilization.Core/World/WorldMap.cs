using System;

namespace Civilization.Core.World;

public sealed class WorldMap
{
	private readonly MapTile[,] _tiles;

	public int Width { get; }
	public int Height { get; }

	public MapTopology Topology { get; }

	public WorldMap(int width, int height, bool wrapHorizontally = false)
	{
		if (width <= 0 || height <= 0)
		{
			throw new ArgumentOutOfRangeException(
				nameof(width),
                "Map dimensions must be positive."
			);
		}

		Width = width;
		Height = height;
		Topology = new MapTopology(width, height, wrapHorizontally);

		_tiles = new MapTile[width, height];

		for (int x = 0; x < width; x++)
		{
			for (int y = 0; y < height; y++)
			{
				_tiles[x, y] = new MapTile(
					x,
					y,
					TerrainType.Ocean
				);
			}
		}
	}

	public bool IsValidCoordinate(int x, int y)
	{
		return x >= 0 &&
			   x < Width &&
			   y >= 0 &&
			   y < Height;
	}

	public MapTile GetTile(int x, int y)
	{
		if (!IsValidCoordinate(x, y))
		{
			throw new ArgumentOutOfRangeException(
				nameof(x),
				$"Invalid map coordinates: ({x}, {y})"
			);
		}

		return _tiles[x, y];
	}

	public bool TryGetTile(
		int x,
		int y,
		out MapTile? tile)
	{
		if (!IsValidCoordinate(x, y))
		{
			tile = null;
			return false;
		}

		tile = _tiles[x, y];
		return true;
	}

	public MapTile GetTile(MapPosition position)
	{
		if (!Topology.IsValidPosition(position))
		{
			throw new ArgumentOutOfRangeException(
				nameof(position),
				$"Invalid map position: {position}"
			);
		}

		var (column, row) =
			MapCoordinates.ToStorage(position);

		return _tiles[column, row];
	}
}
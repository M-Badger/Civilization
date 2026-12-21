using System;
using Civilization.Core.World;

namespace Civilization.Core.Generation;

public sealed class NoiseWorldGenerator : IWorldGenerator
{
	public WorldMap Generate(
		int width,
		int height,
		int seed)
	{
		WorldMap world = new(width, height);

		for (int y = 0; y < height; y++)
		{
			for (int x = 0; x < width; x++)
			{
				double elevation = SampleNoise(
					x * 0.035,
					y * 0.035,
					seed
				);

				double vegetation = SampleNoise(
					x * 0.09,
					y * 0.09,
					seed + 1
				);

				TerrainType terrain =
					ClassifyTerrain(elevation, vegetation);

				world.GetTile(x, y).Terrain = terrain;
			}
		}

		return world;
	}

	private static TerrainType ClassifyTerrain(
		double elevation,
		double vegetation)
	{
		if (elevation < -0.15)
			return TerrainType.Ocean;

		if (elevation > 0.45)
			return TerrainType.Mountains;

		if (vegetation > 0.2)
			return TerrainType.Forest;

		if (elevation > 0.15)
			return TerrainType.Plains;

		return TerrainType.Grassland;
	}

	private static double SampleNoise(
		double x,
		double y,
		int seed)
	{
		int x0 = (int)Math.Floor(x);
		int y0 = (int)Math.Floor(y);

		double fx = x - x0;
		double fy = y - y0;

		// Smooth interpolation between neighbouring values.
		double sx = fx * fx * (3.0 - 2.0 * fx);
		double sy = fy * fy * (3.0 - 2.0 * fy);

		double n00 = RandomValue(x0, y0, seed);
		double n10 = RandomValue(x0 + 1, y0, seed);
		double n01 = RandomValue(x0, y0 + 1, seed);
		double n11 = RandomValue(x0 + 1, y0 + 1, seed);

		double top = Lerp(n00, n10, sx);
		double bottom = Lerp(n01, n11, sx);

		return Lerp(top, bottom, sy);
	}

	private static double Lerp(
		double a,
		double b,
		double t)
	{
		return a + (b - a) * t;
	}

	private static double RandomValue(
		int x,
		int y,
		int seed)
	{
		// Deterministic integer hash.
		unchecked
		{
			uint hash = (uint)seed;

			hash ^= (uint)x * 374761393u;
			hash ^= (uint)y * 668265263u;

			hash ^= hash >> 13;
			hash *= 1274126177u;
			hash ^= hash >> 16;

			return (hash / (double)uint.MaxValue) * 2.0 - 1.0;
		}
	}
}

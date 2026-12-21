namespace Civilization.Core.World;

public interface IWorldGenerator
{
	WorldMap Generate(int width, int height, int seed);
}

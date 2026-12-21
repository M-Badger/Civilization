using Civilization.Core.Generation;
using Civilization.Core.World;

namespace Civilization.Tests.Generation;

public class NoiseWorldGeneratorTests
{
    [Fact]
    public void Generate_ReturnsCorrectDimensions()
    {
        IWorldGenerator generator = new NoiseWorldGenerator();

        WorldMap world = generator.Generate(80, 50, 12345);

        Assert.Equal(80, world.Width);
        Assert.Equal(50, world.Height);
    }

    [Fact]
    public void Generate_SameSeedProducesSameWorld()
    {
        IWorldGenerator generator = new NoiseWorldGenerator();

        WorldMap first = generator.Generate(80, 50, 12345);
        WorldMap second = generator.Generate(80, 50, 12345);

        for (int x = 0; x < first.Width; x++)
        {
            for (int y = 0; y < first.Height; y++)
            {
                Assert.Equal(
                    first.GetTile(x, y).Terrain,
                    second.GetTile(x, y).Terrain
                );
            }
        }
    }

    [Fact]
    public void Generate_ProducesValidTerrainTypes()
    {
        IWorldGenerator generator = new NoiseWorldGenerator();

        WorldMap world = generator.Generate(80, 50, 12345);

        foreach (int x in Enumerable.Range(0, world.Width))
        {
            foreach (int y in Enumerable.Range(0, world.Height))
            {
                TerrainType terrain =
                    world.GetTile(x, y).Terrain;

                Assert.True(
                    Enum.IsDefined(terrain),
                    $"Invalid terrain at ({x}, {y})"
                );
            }
        }
    }
}
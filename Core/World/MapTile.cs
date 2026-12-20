namespace Civilization.Core.World;

public sealed class MapTile
{
    public int X { get; }
    public int Y { get; }

    public TerrainType Terrain { get; set; }

    public MapTile(int x, int y, TerrainType terrain)
    {
        X = x;
        Y = y;
        Terrain = terrain;
    }
}
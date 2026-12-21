using Civilization.Core.World;

namespace Civilization.Core.Cities;

public static class CityRules
{
    public static bool CanFoundOn(TerrainType terrain)
    {
        return terrain switch
        {
            TerrainType.Grassland => true,
            TerrainType.Plains => true,
            TerrainType.Forest => true,
            TerrainType.Mountains => true,
            TerrainType.Ocean => false,
            _ => false
        };
    }
}
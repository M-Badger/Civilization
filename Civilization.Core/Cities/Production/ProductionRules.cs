namespace Civilization.Core.Cities.Production;

public static class ProductionRules
{
    public static int GetCost(ProductionType type)
    {
        return type switch
        {
            ProductionType.Settler => 40,

            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };
    }
}
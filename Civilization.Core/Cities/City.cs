using Civilization.Core.Cities.Production;

namespace Civilization.Core.Cities;

public sealed class City
{
    public int Id { get; }

    public string Name { get; }

    public int X { get; }

    public int Y { get; }

    public int Population { get; private set; }

    public CityProduction Production { get; }

    internal City(
        int id,
        string name,
        int x,
        int y)
    {
        if (id < 1)
            throw new ArgumentOutOfRangeException(nameof(id));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException(
                "City name cannot be empty.",
                nameof(name)
            );

        Id = id;
        Name = name.Trim();
        X = x;
        Y = y;

        Population = 1;
        Production = new CityProduction(ProductionType.Settler);
    }
}
using Civilization.Core.Cities.Production;
using Xunit;

namespace Civilization.Tests.Cities;

public sealed class CityProductionTests
{
    [Fact]
    public void NewProductionStartsWithZeroShields()
    {
        var production = new CityProduction(ProductionType.Settler);

        Assert.Equal(ProductionType.Settler, production.Target);
        Assert.Equal(0, production.AccumulatedShields);
    }

    [Fact]
    public void SettlerCostsFortyShields()
    {
        var production = new CityProduction(ProductionType.Settler);

        Assert.Equal(40, production.RequiredShields);
    }

    [Fact]
    public void AddingShieldsIncreasesProductionProgress()
    {
        var production = new CityProduction(ProductionType.Settler);

        production.AddShields(10);
        production.AddShields(15);

        Assert.Equal(25, production.AccumulatedShields);
        Assert.False(production.IsComplete);
    }

    [Fact]
    public void ProductionCompletesWhenCostIsReached()
    {
        var production = new CityProduction(ProductionType.Settler);

        production.AddShields(40);

        Assert.True(production.IsComplete);
    }

    [Fact]
    public void NegativeShieldAmountIsRejected()
    {
        var production = new CityProduction(ProductionType.Settler);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => production.AddShields(-1)
        );
    }

    [Fact]
    public void AddShields_Overflow_DoesNotChangeProduction()
    {
        var production = new CityProduction(ProductionType.Settler);

        production.AddShields(int.MaxValue);

        Assert.Throws<OverflowException>(
            () => production.AddShields(1)
        );

        Assert.Equal(
            int.MaxValue,
            production.AccumulatedShields
        );
    }
}
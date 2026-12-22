namespace Civilization.Core.Cities.Production;

public sealed class CityProduction
{
    public ProductionType Target { get; }

    public int AccumulatedShields { get; private set; }

    public int RequiredShields =>
        ProductionRules.GetCost(Target);

    public bool IsComplete =>
        AccumulatedShields >= RequiredShields;

    public CityProduction(ProductionType target)
    {
        Target = target;
        AccumulatedShields = 0;
    }

    public void AddShields(int amount)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount));

        AccumulatedShields = checked(AccumulatedShields + amount);
    }

    public void CompleteProduction()
    {
        if (!IsComplete)
            throw new InvalidOperationException(
                "Production is not complete."
            );

        // Excess shields are discarded.
        AccumulatedShields = 0;
    }
}
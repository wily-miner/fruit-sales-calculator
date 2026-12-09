namespace FruitShop.Pricing;

/// <summary>
/// Strategy pattern: each implementation knows how to turn a quantity into a price.
/// </summary>
public interface IPricingStrategy
{
    /// <summary>The unit this strategy expects quantities to be expressed in.</summary>
    QuantityUnit Unit { get; }

    /// <summary>Human readable description, e.g. "$2.00 per kg".</summary>
    string Description { get; }

    /// <summary>Calculates the price for the given quantity (kg or item count).</summary>
    /// <exception cref="ArgumentOutOfRangeException">If quantity is not positive.</exception>
    decimal CalculatePrice(decimal quantity);
}

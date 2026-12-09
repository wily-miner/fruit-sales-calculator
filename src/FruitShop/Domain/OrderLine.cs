namespace FruitShop.Domain;

/// <summary>One fruit and how much of it was ordered (kg or item count, depending on the fruit).</summary>
public sealed record OrderLine
{
    public OrderLine(Fruit fruit, decimal quantity)
    {
        ArgumentNullException.ThrowIfNull(fruit);
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");

        Fruit = fruit;
        Quantity = quantity;
    }

    public Fruit Fruit { get; }
    public decimal Quantity { get; }

    /// <summary>Line total, rounded to cents (midpoint away from zero) so every line is a real monetary amount.</summary>
    public decimal Total => Math.Round(
        Fruit.Pricing.CalculatePrice(Quantity),
        2,
        MidpointRounding.AwayFromZero);
}

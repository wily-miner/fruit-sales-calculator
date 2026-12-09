using FruitShop.Pricing;

namespace FruitShop.Domain;

/// <summary>A fruit the shop sells, along with how it is priced.</summary>
public sealed class Fruit
{
    public Fruit(string name, IPricingStrategy pricing)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.", nameof(name));
        ArgumentNullException.ThrowIfNull(pricing);

        Name = name.Trim();
        Pricing = pricing;
    }

    public string Name { get; }
    public IPricingStrategy Pricing { get; }
}

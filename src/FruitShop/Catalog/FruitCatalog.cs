using FruitShop.Domain;
using FruitShop.Pricing;

namespace FruitShop.Catalog;

/// <summary>
/// Simple factory / registry for the fruit the shop sells.
/// Adding a new fruit is a single <see cref="Register"/> call (or one more line in <see cref="CreateDefault"/>).
/// </summary>
public sealed class FruitCatalog
{
    private readonly Dictionary<string, Fruit> _fruits = new(StringComparer.OrdinalIgnoreCase);

    public IEnumerable<Fruit> All => _fruits.Values;

    public FruitCatalog Register(Fruit fruit)
    {
        ArgumentNullException.ThrowIfNull(fruit);

        if (!_fruits.TryAdd(fruit.Name, fruit))
            throw new InvalidOperationException($"'{fruit.Name}' is already in the catalog.");

        return this;
    }

    public Fruit Get(string name) =>
        TryGet(name, out var fruit)
            ? fruit
            : throw new KeyNotFoundException($"Unknown fruit '{name}'.");

    public bool TryGet(string name, out Fruit fruit) => _fruits.TryGetValue(name, out fruit!);

    /// <summary>The shop's standard stock, as described in the brief.</summary>
    public static FruitCatalog CreateDefault(TimeProvider? timeProvider = null) => new FruitCatalog()
        .Register(new Fruit("Apple", new PerKilogramPricing(2.00m)))
        .Register(new Fruit("Banana", new PerItemPricing(0.30m)))
        .Register(new Fruit("Cherry",
            new ThresholdPercentageDiscount(
                new PerKilogramPricing(5.00m),
                threshold: 2m,
                discountPercent: 10m)))
        .Register(new Fruit("Chestnut",
            new XmasDiscount(
                new PerKilogramPricing(5.00m), timeProvider)));
}

namespace FruitShop.Pricing;

/// <summary>
/// The unit in which a fruit is sold. Used to stop callers mixing up
/// "2 items" and "2 kg" for the same fruit.
/// </summary>
public enum QuantityUnit
{
    Kilograms,
    Items
}

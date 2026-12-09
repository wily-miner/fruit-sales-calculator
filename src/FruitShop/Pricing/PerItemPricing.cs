using System.Globalization;

namespace FruitShop.Pricing;

/// <summary>Charges a fixed price for every whole item.</summary>
public sealed class PerItemPricing : IPricingStrategy
{
    private readonly decimal _pricePerItem;

    public PerItemPricing(decimal pricePerItem)
    {
        if (pricePerItem < 0)
            throw new ArgumentOutOfRangeException(nameof(pricePerItem), "Price cannot be negative.");

        _pricePerItem = pricePerItem;
    }

    public QuantityUnit Unit => QuantityUnit.Items;

    public string Description => string.Create(CultureInfo.InvariantCulture, $"${_pricePerItem:0.00} per item");

    public decimal CalculatePrice(decimal itemCount)
    {
        if (itemCount <= 0)
            throw new ArgumentOutOfRangeException(nameof(itemCount), "Item count must be greater than zero.");

        if (itemCount != decimal.Truncate(itemCount))
            throw new ArgumentException("Items must be sold as whole numbers.", nameof(itemCount));

        return _pricePerItem * itemCount;
    }
}

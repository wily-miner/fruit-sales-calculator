using System.Globalization;

namespace FruitShop.Pricing;

/// <summary>Charges a fixed price for every kilogram.</summary>
public sealed class PerKilogramPricing : IPricingStrategy
{
    private readonly decimal _pricePerKilogram;

    public PerKilogramPricing(decimal pricePerKilogram)
    {
        if (pricePerKilogram < 0)
            throw new ArgumentOutOfRangeException(nameof(pricePerKilogram), "Price cannot be negative.");

        _pricePerKilogram = pricePerKilogram;
    }

    public QuantityUnit Unit => QuantityUnit.Kilograms;

    public string Description => string.Create(CultureInfo.InvariantCulture, $"${_pricePerKilogram:0.00} per kg");

    public decimal CalculatePrice(decimal weightInKilograms)
    {
        if (weightInKilograms <= 0)
            throw new ArgumentOutOfRangeException(nameof(weightInKilograms), "Weight must be greater than zero.");

        return _pricePerKilogram * weightInKilograms;
    }
}

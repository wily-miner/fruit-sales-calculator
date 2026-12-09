using System.Globalization;

namespace FruitShop.Pricing;

/// <summary>
/// Decorator pattern: wraps any <see cref="IPricingStrategy"/> and applies a percentage
/// discount to the whole line once the quantity is strictly greater than a threshold.
///
/// Because it is itself an <see cref="IPricingStrategy"/>, it can wrap per-kg, per-item,
/// or even another decorator without any of them knowing.
/// </summary>
public sealed class ThresholdPercentageDiscount : IPricingStrategy
{
    private readonly IPricingStrategy _inner;
    private readonly decimal _threshold;
    private readonly decimal _discountPercent;

    /// <param name="inner">The pricing strategy being decorated.</param>
    /// <param name="threshold">Discount applies when quantity is strictly greater than this.</param>
    /// <param name="discountPercent">Percentage off, between 0 and 100 (e.g. 10 for 10%).</param>
    public ThresholdPercentageDiscount(IPricingStrategy inner, decimal threshold, decimal discountPercent)
    {
        ArgumentNullException.ThrowIfNull(inner);

        if (threshold < 0)
            throw new ArgumentOutOfRangeException(nameof(threshold), "Threshold cannot be negative.");
        if (discountPercent is < 0 or > 100)
            throw new ArgumentOutOfRangeException(nameof(discountPercent), "Discount must be between 0 and 100.");

        _inner = inner;
        _threshold = threshold;
        _discountPercent = discountPercent;
    }

    public QuantityUnit Unit => _inner.Unit;

    public string Description => string.Create(
        CultureInfo.InvariantCulture,
        $"{_inner.Description}, {_discountPercent:0.##}% off when more than {_threshold:0.##}");

    public decimal CalculatePrice(decimal quantity)
    {
        var basePrice = _inner.CalculatePrice(quantity);

        return quantity > _threshold
            ? basePrice * (1 - _discountPercent / 100m)
            : basePrice;
    }
}

using System.Globalization;

namespace FruitShop.Pricing;

/// <summary>
/// Decorator pattern: wraps any <see cref="IPricingStrategy"/> and applies a percentage discount
/// while the current date falls in the two weeks before Christmas.
///
/// The window is the 14 days leading up to Christmas Day: 11 December to 24 December inclusive.
/// Christmas Day itself is not discounted.
///
/// "Now" comes from an injected <see cref="TimeProvider"/> (read on every call, in the provider's
/// local time zone), so tests can control the date and a long-lived instance stays correct.
/// </summary>
public sealed class XmasDiscount : IPricingStrategy
{
    public const decimal DefaultDiscountPercent = 10m;
    private const int WindowLengthInDays = 21;

    private readonly IPricingStrategy _inner;
    private readonly TimeProvider _timeProvider;
    private readonly decimal _discountPercent;

    /// <param name="inner">The pricing strategy being decorated.</param>
    /// <param name="timeProvider">Source of the current date/time (use <see cref="TimeProvider.System"/> in production).</param>
    /// <param name="discountPercent">Percentage off, between 0 and 100. Defaults to 10.</param>
    public XmasDiscount(
        IPricingStrategy inner,
        TimeProvider timeProvider,
        decimal discountPercent = DefaultDiscountPercent)
    {
        ArgumentNullException.ThrowIfNull(inner);
        ArgumentNullException.ThrowIfNull(timeProvider);

        if (discountPercent is < 0 or > 100)
            throw new ArgumentOutOfRangeException(nameof(discountPercent), "Discount must be between 0 and 100.");

        _inner = inner;
        _timeProvider = timeProvider;
        _discountPercent = discountPercent;
    }

    public QuantityUnit Unit => _inner.Unit;

    public string Description => string.Create(
        CultureInfo.InvariantCulture,
        $"{_inner.Description}, {_discountPercent:0.##}% Christmas discount ({WindowLengthInDays} days before 25 Dec)");

    public decimal CalculatePrice(decimal quantity)
    {
        var basePrice = _inner.CalculatePrice(quantity);

        return IsDiscountActive()
            ? basePrice * (1 - _discountPercent / 100m)
            : basePrice;
    }

    private bool IsDiscountActive()
    {
        var today = DateOnly.FromDateTime(_timeProvider.GetLocalNow().DateTime);

        var christmasDay = new DateOnly(today.Year, 12, 25);
        var windowStart = christmasDay.AddDays(-WindowLengthInDays);

        return today >= windowStart && today < christmasDay;
    }
}
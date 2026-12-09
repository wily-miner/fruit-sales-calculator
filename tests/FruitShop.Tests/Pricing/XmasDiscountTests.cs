using FruitShop.Domain;
using FruitShop.Pricing;
using FruitShop.Tests.Support;

namespace FruitShop.Tests.Pricing;

public class XmasDiscountTests
{
    // $10/kg keeps the arithmetic obvious: 2kg = $20.00, or $18.00 with 10% off.
    private static XmasDiscount Create(TimeProvider clock, decimal percent = 10m) =>
        new(new PerKilogramPricing(10.00m), clock, percent);

    [Theory]
    [InlineData(2026, 12, 11, 0, 0, 0)]    // first moment of the window
    [InlineData(2026, 12, 18, 12, 0, 0)]   // middle of the window
    [InlineData(2026, 12, 24, 0, 0, 0)]    // last day, start
    [InlineData(2026, 12, 24, 23, 59, 59)] // last moment of the window
    public void CalculatePrice_InsideWindow_AppliesDiscount(int y, int m, int d, int h, int min, int s)
    {
        // Arrange
        var pricing = Create(StubTimeProvider.At(y, m, d, h, min, s));

        // Act
        var result = pricing.CalculatePrice(2m);

        // Assert
        Assert.Equal(18.00m, result);
    }

    [Theory]
    [InlineData(2026, 12, 3, 23, 59, 59)] // last moment before the window
    [InlineData(2026, 12, 25, 0, 0, 0)]    // Christmas Day is not discounted
    [InlineData(2026, 12, 31, 12, 0, 0)]
    [InlineData(2026, 1, 1, 12, 0, 0)]
    [InlineData(2026, 7, 4, 12, 0, 0)]
    public void CalculatePrice_OutsideWindow_NoDiscount(int y, int m, int d, int h, int min, int s)
    {
        // Arrange
        var pricing = Create(StubTimeProvider.At(y, m, d, h, min, s));

        // Act
        var result = pricing.CalculatePrice(2m);

        // Assert
        Assert.Equal(20.00m, result);
    }

    [Theory]
    [InlineData(2027, 12, 15, 18.00)]  // inside the window in a different year
    [InlineData(2027, 12, 2, 20.00)]  // outside it in a different year
    [InlineData(2028, 12, 24, 18.00)]  // leap year
    public void CalculatePrice_UsesTheWindowOfTheCurrentYear(int y, int m, int d, double expected)
    {
        // Arrange
        var pricing = Create(StubTimeProvider.At(y, m, d, 12));

        // Act
        var result = pricing.CalculatePrice(2m);

        // Assert
        Assert.Equal((decimal)expected, result);
    }

    [Fact]
    public void CalculatePrice_ReadsTheClockOnEveryCall()
    {
        // Arrange - one long-lived instance, as it would be in the catalog
        var clock = StubTimeProvider.At(2026, 12, 1);
        var pricing = Create(clock);

        // Act
        var before = pricing.CalculatePrice(1m);
        clock.SetUtcNow(new DateTimeOffset(2026, 12, 20, 9, 0, 0, TimeSpan.Zero));
        var during = pricing.CalculatePrice(1m);
        clock.SetUtcNow(new DateTimeOffset(2026, 12, 26, 9, 0, 0, TimeSpan.Zero));
        var after = pricing.CalculatePrice(1m);

        // Assert
        Assert.Equal(10.00m, before);
        Assert.Equal(9.00m, during);
        Assert.Equal(10.00m, after);
    }

    [Fact]
    public void CalculatePrice_CustomPercentage_IsApplied()
    {
        // Arrange
        var pricing = Create(StubTimeProvider.At(2026, 12, 20), percent: 25m);

        // Act
        var result = pricing.CalculatePrice(2m);

        // Assert
        Assert.Equal(15.00m, result);
    }

    [Fact]
    public void CalculatePrice_DecoratesPerItemPricingToo()
    {
        // Arrange - 10 bananas at $0.50
        var pricing = new XmasDiscount(new PerItemPricing(0.50m), StubTimeProvider.At(2026, 12, 20));

        // Act
        var result = pricing.CalculatePrice(10);

        // Assert - $5.00 less 10%
        Assert.Equal(4.50m, result);
    }

    [Fact]
    public void CalculatePrice_CanStackWithThresholdDiscount()
    {
        // Arrange - cherries: 10% off over 2kg, plus the Christmas 10%
        var cherries = new ThresholdPercentageDiscount(new PerKilogramPricing(5.00m), 2m, 10m);
        var pricing = new XmasDiscount(cherries, StubTimeProvider.At(2026, 12, 20));

        // Act
        var result = pricing.CalculatePrice(3m);

        // Assert - 3kg * $5 = $15.00 * 0.9 * 0.9 = $12.15
        Assert.Equal(12.15m, result);
    }

    [Fact]
    public void CalculatePrice_InvalidQuantity_PropagatesInnerValidation()
    {
        // Arrange
        var pricing = Create(StubTimeProvider.At(2026, 12, 20));

        // Act
        Action act = () => pricing.CalculatePrice(0m);

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(act);
    }

    [Fact]
    public void Unit_ComesFromWrappedStrategy()
    {
        // Arrange
        var pricing = Create(StubTimeProvider.At(2026, 12, 20));

        // Act
        var unit = pricing.Unit;

        // Assert
        Assert.Equal(QuantityUnit.Kilograms, unit);
    }

    [Fact]
    public void Description_IncludesInnerDescriptionAndDiscount()
    {
        // Arrange
        var pricing = Create(StubTimeProvider.At(2026, 12, 20));

        // Act
        var description = pricing.Description;

        // Assert
        Assert.Equal("$10.00 per kg, 10% Christmas discount (21 days before 25 Dec)", description);
    }

    [Fact]
    public void Order_WithXmasFruitInsideWindow_TotalsDiscountedPrice()
    {
        // Arrange
        var clock = StubTimeProvider.At(2026, 12, 20);
        var apple = new Fruit("Apple", new XmasDiscount(new PerKilogramPricing(2.00m), clock));
        var order = new Order().Add(apple, 5m);

        // Act
        var total = order.Total;

        // Assert - 5kg * $2 = $10.00, less 10%
        Assert.Equal(9.00m, total);
    }

    [Fact]
    public void Constructor_NullInner_Throws()
    {
        // Arrange / Act
        Action act = () => new XmasDiscount(null!, TimeProvider.System);

        // Assert
        Assert.Throws<ArgumentNullException>(act);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(100.5)]
    public void Constructor_DiscountOutOfRange_Throws(double percent)
    {
        // Arrange / Act
        Action act = () => new XmasDiscount(
            new PerKilogramPricing(2m), TimeProvider.System, (decimal)percent);

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(act);
    }

    [Fact]
    public void Constructor_DefaultDiscount_IsTenPercent()
    {
        // Arrange
        var pricing = new XmasDiscount(new PerKilogramPricing(10m), StubTimeProvider.At(2026, 12, 20));

        // Act
        var result = pricing.CalculatePrice(1m);

        // Assert
        Assert.Equal(9.00m, result);
    }
}
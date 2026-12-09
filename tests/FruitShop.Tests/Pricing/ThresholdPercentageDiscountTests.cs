using FruitShop.Pricing;

namespace FruitShop.Tests.Pricing;

public class ThresholdPercentageDiscountTests
{
    private static ThresholdPercentageDiscount CherryPricing() =>
        new(new PerKilogramPricing(5.00m), threshold: 2m, discountPercent: 10m);

    [Fact]
    public void CalculatePrice_BelowThreshold_NoDiscount()
    {
        // Arrange
        var pricing = CherryPricing();

        // Act
        var result = pricing.CalculatePrice(1.5m);

        // Assert
        Assert.Equal(7.50m, result);
    }

    [Fact]
    public void CalculatePrice_ExactlyAtThreshold_NoDiscount()
    {
        // Arrange - "more than 2kg" means exactly 2kg is NOT discounted
        var pricing = CherryPricing();

        // Act
        var result = pricing.CalculatePrice(2m);

        // Assert
        Assert.Equal(10.00m, result);
    }

    [Fact]
    public void CalculatePrice_AboveThreshold_AppliesDiscountToWholeLine()
    {
        // Arrange
        var pricing = CherryPricing();

        // Act
        var result = pricing.CalculatePrice(3m);

        // Assert - 3kg * $5 = $15, less 10% = $13.50
        Assert.Equal(13.50m, result);
    }

    [Fact]
    public void CalculatePrice_DecoratesPerItemPricingToo()
    {
        // Arrange - 10% off bananas when buying more than 12
        var pricing = new ThresholdPercentageDiscount(new PerItemPricing(0.50m), 12m, 10m);

        // Act
        var result = pricing.CalculatePrice(20);

        // Assert - 20 * 0.50 = 10.00, less 10% = 9.00
        Assert.Equal(9.00m, result);
    }

    [Fact]
    public void CalculatePrice_CanStackWithAnotherDecorator()
    {
        // Arrange - 10% off over 2kg, then a further 50% off over 10kg
        var pricing = new ThresholdPercentageDiscount(
            new ThresholdPercentageDiscount(new PerKilogramPricing(10m), 2m, 10m),
            10m, 50m);

        // Act
        var result = pricing.CalculatePrice(20m);

        // Assert - 200 * 0.9 * 0.5 = 90
        Assert.Equal(90m, result);
    }

    [Fact]
    public void Unit_ComesFromWrappedStrategy()
    {
        // Arrange
        var pricing = CherryPricing();

        // Act
        var unit = pricing.Unit;

        // Assert
        Assert.Equal(QuantityUnit.Kilograms, unit);
    }

    [Fact]
    public void Description_IncludesInnerDescriptionAndDiscount()
    {
        // Arrange
        var pricing = CherryPricing();

        // Act
        var description = pricing.Description;

        // Assert
        Assert.Equal("$5.00 per kg, 10% off when more than 2", description);
    }

    [Fact]
    public void CalculatePrice_InvalidQuantity_PropagatesInnerValidation()
    {
        // Arrange
        var pricing = CherryPricing();

        // Act
        Action act = () => pricing.CalculatePrice(0m);

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(act);
    }

    [Fact]
    public void Constructor_NullInner_Throws()
    {
        // Arrange / Act
        var act = () => new ThresholdPercentageDiscount(null!, 2m, 10m);

        // Assert
        Assert.Throws<ArgumentNullException>(act);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void Constructor_DiscountOutOfRange_Throws(double percent)
    {
        // Arrange / Act
        var act = () => new ThresholdPercentageDiscount(new PerKilogramPricing(5m), 2m, (decimal)percent);

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(act);
    }

    [Fact]
    public void Constructor_NegativeThreshold_Throws()
    {
        // Arrange / Act
        var act = () => new ThresholdPercentageDiscount(new PerKilogramPricing(5m), -1m, 10m);

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(act);
    }
}

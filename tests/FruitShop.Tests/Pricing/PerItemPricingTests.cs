using FruitShop.Pricing;

namespace FruitShop.Tests.Pricing;

public class PerItemPricingTests
{
    [Theory]
    [InlineData(1, 0.30)]
    [InlineData(10, 3.00)]
    public void CalculatePrice_MultipliesPriceByItemCount(int count, double expected)
    {
        // Arrange
        var pricing = new PerItemPricing(0.30m);

        // Act
        var result = pricing.CalculatePrice(count);

        // Assert
        Assert.Equal((decimal)expected, result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void CalculatePrice_NonPositiveCount_Throws(int count)
    {
        // Arrange
        var pricing = new PerItemPricing(0.30m);

        // Act
        Action act = () => pricing.CalculatePrice(count);

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(act);
    }

    [Fact]
    public void CalculatePrice_FractionalCount_Throws()
    {
        // Arrange
        var pricing = new PerItemPricing(0.30m);

        // Act
        Action act = () => pricing.CalculatePrice(1.5m);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void Constructor_NegativePrice_Throws()
    {
        // Arrange / Act
        var act = () => new PerItemPricing(-1m);

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(act);
    }

    [Fact]
    public void Unit_IsItems()
    {
        // Arrange
        var pricing = new PerItemPricing(0.30m);

        // Act
        var unit = pricing.Unit;

        // Assert
        Assert.Equal(QuantityUnit.Items, unit);
    }

    [Fact]
    public void Description_ShowsPricePerItem()
    {
        // Arrange
        var pricing = new PerItemPricing(0.3m);

        // Act
        var description = pricing.Description;

        // Assert
        Assert.Equal("$0.30 per item", description);
    }
}

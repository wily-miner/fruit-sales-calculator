using FruitShop.Pricing;

namespace FruitShop.Tests.Pricing;

public class PerKilogramPricingTests
{
    [Theory]
    [InlineData(2.00, 1.0, 2.00)]
    [InlineData(2.00, 2.5, 5.00)]
    [InlineData(2.00, 0.25, 0.50)]
    public void CalculatePrice_MultipliesPriceByWeight(double price, double kg, double expected)
    {
        // Arrange
        var pricing = new PerKilogramPricing((decimal)price);

        // Act
        var result = pricing.CalculatePrice((decimal)kg);

        // Assert
        Assert.Equal((decimal)expected, result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void CalculatePrice_NonPositiveWeight_Throws(double kg)
    {
        // Arrange
        var pricing = new PerKilogramPricing(2.00m);

        // Act
        Action act = () => pricing.CalculatePrice((decimal)kg);

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(act);
    }

    [Fact]
    public void Constructor_NegativePrice_Throws()
    {
        // Arrange / Act
        Action act = () => new PerKilogramPricing(-0.01m);

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(act);
    }

    [Fact]
    public void Unit_IsKilograms()
    {
        // Arrange
        var pricing = new PerKilogramPricing(2.00m);

        // Act
        var unit = pricing.Unit;

        // Assert
        Assert.Equal(QuantityUnit.Kilograms, unit);
    }

    [Fact]
    public void Description_ShowsPricePerKg()
    {
        // Arrange
        var pricing = new PerKilogramPricing(2m);

        // Act
        var description = pricing.Description;

        // Assert
        Assert.Equal("$2.00 per kg", description);
    }
}

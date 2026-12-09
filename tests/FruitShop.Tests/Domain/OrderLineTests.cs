using FruitShop.Domain;
using FruitShop.Pricing;

namespace FruitShop.Tests.Domain;

public class OrderLineTests
{
    private static Fruit Apple() => new("Apple", new PerKilogramPricing(2.00m));

    [Fact]
    public void Total_UsesFruitPricingStrategy()
    {
        // Arrange
        var line = new OrderLine(Apple(), 1.5m);

        // Act
        var total = line.Total;

        // Assert
        Assert.Equal(3.00m, total);
    }

    [Fact]
    public void Total_RoundsToTwoDecimalPlaces_AwayFromZero()
    {
        // Arrange - 0.333kg * $2.50 = 0.8325 -> 0.83 ; 0.35kg * $2.50 = 0.875 -> 0.88
        var fruit = new Fruit("Pear", new PerKilogramPricing(2.50m));
        var roundsDown = new OrderLine(fruit, 0.333m);
        var midpoint = new OrderLine(fruit, 0.35m);

        // Act
        var down = roundsDown.Total;
        var up = midpoint.Total;

        // Assert
        Assert.Equal(0.83m, down);
        Assert.Equal(0.88m, up);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_NonPositiveQuantity_Throws(double quantity)
    {
        // Arrange / Act
        var act = () => new OrderLine(Apple(), (decimal)quantity);

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(act);
    }

    [Fact]
    public void Constructor_NullFruit_Throws()
    {
        // Arrange / Act
        var act = () => new OrderLine(null!, 1m);

        // Assert
        Assert.Throws<ArgumentNullException>(act);
    }
}

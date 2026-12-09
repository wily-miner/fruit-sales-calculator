using FruitShop.Domain;
using FruitShop.Pricing;

namespace FruitShop.Tests.Domain;

public class FruitTests
{
    [Fact]
    public void Constructor_ValidArguments_SetsProperties()
    {
        // Arrange
        var pricing = new PerKilogramPricing(2m);

        // Act
        var fruit = new Fruit("  Apple ", pricing);

        // Assert
        Assert.Equal("Apple", fruit.Name);
        Assert.Same(pricing, fruit.Pricing);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Constructor_BlankName_Throws(string? name)
    {
        // Arrange / Act
        var act = () => new Fruit(name!, new PerKilogramPricing(2m));

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void Constructor_NullPricing_Throws()
    {
        // Arrange / Act
        var act = () => new Fruit("Apple", null!);

        // Assert
        Assert.Throws<ArgumentNullException>(act);
    }
}

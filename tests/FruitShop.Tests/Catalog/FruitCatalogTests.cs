using FruitShop.Catalog;
using FruitShop.Domain;
using FruitShop.Pricing;

namespace FruitShop.Tests.Catalog;

public class FruitCatalogTests
{
    [Fact]
    public void CreateDefault_ContainsAppleBananaAndCherry()
    {
        // Arrange / Act
        var catalog = FruitCatalog.CreateDefault();

        // Assert
        Assert.Equal(new[] { "Apple", "Banana", "Cherry", "Chestnut"}, catalog.All.Select(f => f.Name).OrderBy(n => n));
    }

    [Theory]
    [InlineData("Apple", QuantityUnit.Kilograms)]
    [InlineData("Banana", QuantityUnit.Items)]
    [InlineData("Cherry", QuantityUnit.Kilograms)]
    public void CreateDefault_FruitsUseExpectedUnits(string name, QuantityUnit expected)
    {
        // Arrange
        var catalog = FruitCatalog.CreateDefault();

        // Act
        var fruit = catalog.Get(name);

        // Assert
        Assert.Equal(expected, fruit.Pricing.Unit);
    }

    [Fact]
    public void Get_IsCaseInsensitive()
    {
        // Arrange
        var catalog = FruitCatalog.CreateDefault();

        // Act
        var fruit = catalog.Get("aPpLe");

        // Assert
        Assert.Equal("Apple", fruit.Name);
    }

    [Fact]
    public void Get_UnknownFruit_Throws()
    {
        // Arrange
        var catalog = FruitCatalog.CreateDefault();

        // Act
        var act = () => catalog.Get("Durian");

        // Assert
        Assert.Throws<KeyNotFoundException>(act);
    }

    [Fact]
    public void TryGet_UnknownFruit_ReturnsFalse()
    {
        // Arrange
        var catalog = FruitCatalog.CreateDefault();

        // Act
        var found = catalog.TryGet("Durian", out _);

        // Assert
        Assert.False(found);
    }

    [Fact]
    public void Register_NewFruit_CanBeRetrievedAndPriced()
    {
        // Arrange
        var catalog = FruitCatalog.CreateDefault();

        // Act
        catalog.Register(new Fruit("Mango", new PerItemPricing(1.50m)));
        var total = new Order().Add(catalog.Get("Mango"), 4).Total;

        // Assert
        Assert.Equal(6.00m, total);
    }

    [Fact]
    public void Register_DuplicateName_Throws()
    {
        // Arrange
        var catalog = FruitCatalog.CreateDefault();

        // Act
        var act = () => catalog.Register(new Fruit("apple", new PerKilogramPricing(9m)));

        // Assert
        Assert.Throws<InvalidOperationException>(act);
    }

    [Fact]
    public void Cherry_DefaultPricing_AppliesDiscountOverTwoKg()
    {
        // Arrange
        var catalog = FruitCatalog.CreateDefault();
        var cherry = catalog.Get("Cherry");

        // Act
        var twoKg = new OrderLine(cherry, 2m).Total;
        var threeKg = new OrderLine(cherry, 3m).Total;

        // Assert
        Assert.Equal(10.00m, twoKg);
        Assert.Equal(13.50m, threeKg);
    }
}

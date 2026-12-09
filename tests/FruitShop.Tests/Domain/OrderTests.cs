using FruitShop.Catalog;
using FruitShop.Domain;

namespace FruitShop.Tests.Domain;

public class OrderTests
{
    private readonly FruitCatalog _catalog = FruitCatalog.CreateDefault();

    [Fact]
    public void Total_EmptyOrder_IsZero()
    {
        // Arrange
        var order = new Order();

        // Act
        var total = order.Total;

        // Assert
        Assert.Equal(0m, total);
    }

    [Fact]
    public void Total_SingleLine_EqualsLineTotal()
    {
        // Arrange
        var order = new Order().Add(_catalog.Get("Apple"), 2m);

        // Act
        var total = order.Total;

        // Assert
        Assert.Equal(4.00m, total);
    }

    [Fact]
    public void Total_MixedPricingModels_SumsAllLines()
    {
        // Arrange - $3.00 (per kg) + $1.80 (per item) + $13.50 (discounted per kg)
        var order = new Order()
            .Add(_catalog.Get("Apple"), 1.5m)
            .Add(_catalog.Get("Banana"), 6)
            .Add(_catalog.Get("Cherry"), 3m);

        // Act
        var total = order.Total;

        // Assert
        Assert.Equal(18.30m, total);
    }

    [Fact]
    public void Total_SameFruitOnTwoLines_PricesEachLineIndependently()
    {
        // Arrange - each 1.5kg line is below the cherry discount threshold
        var order = new Order()
            .Add(_catalog.Get("Cherry"), 1.5m)
            .Add(_catalog.Get("Cherry"), 1.5m);

        // Act
        var total = order.Total;

        // Assert - 2 x $7.50, no discount
        Assert.Equal(15.00m, total);
    }

    [Fact]
    public void Add_AppendsLinesInOrder()
    {
        // Arrange
        var order = new Order();

        // Act
        order.Add(_catalog.Get("Apple"), 1m).Add(_catalog.Get("Banana"), 2);

        // Assert
        Assert.Collection(order.Lines,
            first => Assert.Equal("Apple", first.Fruit.Name),
            second => Assert.Equal("Banana", second.Fruit.Name));
    }

    [Fact]
    public void Add_InvalidQuantity_ThrowsAndLeavesOrderUnchanged()
    {
        // Arrange
        var order = new Order();

        // Act
        var act = () => order.Add(_catalog.Get("Apple"), 0m);

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(act);
        Assert.Empty(order.Lines);
    }
}

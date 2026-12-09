using FruitShop.Catalog;
using FruitShop.Domain;
using FruitShop.Tests.Support;

namespace FruitShop.Tests.Domain;

public class OrderPrinterTests
{
    private readonly FruitCatalog _catalog = FruitCatalog.CreateDefault(StubTimeProvider.At(2026, 12, 15));

    [Fact]
    public void Format_ContainsEachLineAndTheTotal()
    {
        // Arrange
        var order = new Order()
            .Add(_catalog.Get("Apple"), 1.5m)
            .Add(_catalog.Get("Banana"), 6)
            .Add(_catalog.Get("Cherry"), 3m)
            .Add(_catalog.Get("Chestnut"), 2m);

        // Act
        var text = OrderPrinter.Format(order);

        // Assert
        Assert.Contains("Apple", text);
        Assert.Contains("$    3.00", text);
        Assert.Contains("Banana", text);
        Assert.Contains("$    1.80", text);
        Assert.Contains("Cherry", text);
        Assert.Contains("$   13.50", text);
        Assert.Contains("Chestnut", text);
        Assert.Contains("$    9.00", text);
        Assert.Contains("TOTAL", text);
        Assert.Contains("$   27.30", text);
    }

    [Fact]
    public void Format_EmptyOrder_ShowsZeroTotal()
    {
        // Arrange
        var order = new Order();

        // Act
        var text = OrderPrinter.Format(order);

        // Assert
        Assert.Contains("$    0.00", text);
    }

    [Fact]
    public void Print_WritesFormattedReceiptToWriter()
    {
        // Arrange
        var order = new Order().Add(_catalog.Get("Apple"), 1m);
        using var writer = new StringWriter();

        // Act
        OrderPrinter.Print(order, writer);

        // Assert
        Assert.Contains("Apple", writer.ToString());
        Assert.Contains("TOTAL", writer.ToString());
    }

    [Fact]
    public void Format_NullOrder_Throws()
    {
        // Arrange / Act
        var act = () => OrderPrinter.Format(null!);

        // Assert
        Assert.Throws<ArgumentNullException>(act);
    }
}

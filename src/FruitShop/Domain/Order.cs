namespace FruitShop.Domain;

/// <summary>A collection of order lines. The order total is the sum of the (rounded) line totals.</summary>
public sealed class Order
{
    private readonly List<OrderLine> _lines = new();

    public IReadOnlyList<OrderLine> Lines => _lines;

    public decimal Total => _lines.Sum(line => line.Total);

    public Order Add(Fruit fruit, decimal quantity)
    {
        _lines.Add(new OrderLine(fruit, quantity));
        return this; // fluent, so orders can be built in one expression
    }
}

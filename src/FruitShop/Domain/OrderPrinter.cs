using System.Globalization;
using System.Text;

namespace FruitShop.Domain;

/// <summary>Formats an order as a plain-text receipt. Kept separate from <see cref="Order"/> so it can be tested without Console.</summary>
public static class OrderPrinter
{
    public static string Format(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);

        var inv = CultureInfo.InvariantCulture;
        var sb = new StringBuilder();

        sb.AppendLine("Fruit Shop Receipt");
        sb.AppendLine("------------------");

        foreach (var line in order.Lines)
        {
            var unit = line.Fruit.Pricing.Unit == Pricing.QuantityUnit.Kilograms ? "kg" : "x";
            sb.AppendLine(string.Create(inv,
                $"{line.Fruit.Name,-10} {line.Quantity,6:0.##} {unit,-2} ${line.Total,8:0.00}"));
        }

        sb.AppendLine("------------------");
        sb.Append(string.Create(inv, $"{"TOTAL",-10} {"",9} ${order.Total,8:0.00}"));

        return sb.ToString();
    }

    public static void Print(Order order, TextWriter writer) => writer.WriteLine(Format(order));
}

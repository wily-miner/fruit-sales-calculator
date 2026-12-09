# Fruit Sales Calculator

A small C# (.NET 10) system for a fruit shop that prices orders made up of different fruit,
where each fruit can use a different pricing model.

## Requirements

* .NET 10 SDK (the current LTS; the brief asks for .NET 8 or higher). To target a newer release, change `<TargetFramework>` in both `.csproj` files; no code changes are needed.

## Running it

```bash
dotnet run --project src/FruitShop     # prints a sample receipt
dotnet test                            # runs the xUnit tests
```

Sample output:

```
Fruit Shop Receipt
------------------
Apple         1.5 kg $    3.00
Banana          6 x  $    1.80
Cherry          3 kg $   13.50
------------------
TOTAL                $   18.30
```

## Project layout

```
src/FruitShop/
  Pricing/    IPricingStrategy, PerKilogramPricing, PerItemPricing,
              ThresholdPercentageDiscount, XmasDiscount
  Domain/     Fruit, OrderLine, Order, OrderPrinter
  Catalog/    FruitCatalog (registry of the shop's fruit + the default stock)
  Program.cs  Demo entry point
tests/FruitShop.Tests/   xUnit tests mirroring the structure above
```

## Design decisions

* **A fruit owns a pricing strategy; it does not contain price logic itself.** `Fruit` is just a
  name plus an `IPricingStrategy`. `Order` and `OrderLine` never ask "what kind of fruit is this?",
  they just ask the strategy for a price. That keeps the order code free of `if`/`switch` on fruit type.
* **`decimal` for money**, never `double`.
* **Rounding happens once per order line** (to cents, midpoint away from zero), and the order total is
  the sum of the rounded lines, so the printed lines always add up to the printed total.
* **Quantity is a plain `decimal`** (kg or item count) and each strategy declares its `QuantityUnit`.
  Per-item pricing rejects fractional quantities; all strategies reject zero/negative quantities.
* **Receipt formatting is separate from calculation** (`OrderPrinter.Format` returns a string), so it can
  be unit tested without capturing the console.

### Assumptions

* "10% discount for more than 2kg" means **strictly greater than 2kg** (exactly 2kg is not discounted)
  and the discount applies to **the whole line**, not only the kilograms above 2. Both are one-line
  changes in `ThresholdPercentageDiscount` if the shop meant otherwise.
* "The two weeks before Christmas" is taken as **11 to 24 December inclusive** (the 14 days before 25 Dec);
  Christmas Day itself is not discounted. The date is evaluated in the `TimeProvider`'s local time zone.
* The same fruit appearing on two order lines is priced as two independent lines (discount thresholds
  are per line). Merging lines would be a small change in `Order.Add`.

## Design patterns used

### Strategy (`IPricingStrategy`)
Pricing is the part that varies, so each pricing model is its own class behind one interface:
`PerKilogramPricing` and `PerItemPricing`. A fruit is given whichever strategy applies. Adding a model
means adding a class; nothing existing is modified (open/closed).

### Decorator (`ThresholdPercentageDiscount`)
A discount is not a pricing model in its own right, it *modifies* one. The decorator implements
`IPricingStrategy` and wraps another `IPricingStrategy`, so a discount can be layered over per-kg,
per-item, or another decorator without combinatorial classes like `DiscountedPerKilogramPricing`.
Cherry is `new ThresholdPercentageDiscount(new PerKilogramPricing(5.00m), 2m, 10m)`.

### Seasonal discount (`XmasDiscount`)
Another decorator: it takes 10% (configurable) off whatever the wrapped strategy returns while the date is
in the two weeks before Christmas. The current time is injected as a `TimeProvider` (built into .NET since 8),
so production code passes `TimeProvider.System` and tests pass a stub clock, with no static `DateTime.Now`
in the logic. The clock is read on every `CalculatePrice` call, so a long-lived catalog stays correct as
the date changes. Example: `new XmasDiscount(new PerKilogramPricing(2.00m), TimeProvider.System)`.

### Registry / simple factory (`FruitCatalog`)
`FruitCatalog.CreateDefault()` builds the shop's standard stock in one place, and `Get` looks a fruit up
by name (case-insensitive). It is deliberately light: it keeps construction of fruit out of `Program`
and out of the tests.

## How to extend it

| I want to add...                    | What to do                                                                                   |
|-------------------------------------|----------------------------------------------------------------------------------------------|
| A new fruit with an existing model  | `catalog.Register(new Fruit("Mango", new PerItemPricing(1.50m)))`                            |
| A new discount (e.g. bulk "buy N, get M free", loyalty %) | New class implementing `IPricingStrategy` that wraps an inner strategy, like `ThresholdPercentageDiscount`. |
| A new pricing model (e.g. per bunch, tiered/volume pricing) | New `IPricingStrategy` implementation, plus a unit test. No changes to `Order`/`Fruit`. |
| Another seasonal discount           | Copy `XmasDiscount` and change the window. It already takes the clock as a `TimeProvider`, so tests control "today". |
| Loyalty pricing                     | Two options: (a) a decorator constructed per customer, or (b) pass a customer/context into `CalculatePrice`. (b) is cleaner if several rules need it, but changes the interface. |
| Stacked discounts                   | Wrap one decorator in another. This is already covered by a unit test.                       |
| Loading fruit from JSON/DB          | Replace `CreateDefault()` with a loader that maps config rows to strategies (a factory keyed on a `type` field). |

### Worked example: bulk discount

"Buy more than 10 bananas, pay $0.25 each" could be added without touching existing code:

```csharp
public sealed class BulkPriceOverride : IPricingStrategy
{
    private readonly IPricingStrategy _normal;
    private readonly IPricingStrategy _bulk;
    private readonly decimal _minimum;

    public BulkPriceOverride(IPricingStrategy normal, IPricingStrategy bulk, decimal minimum)
        => (_normal, _bulk, _minimum) = (normal, bulk, minimum);

    public QuantityUnit Unit => _normal.Unit;
    public string Description => $"{_normal.Description}; {_bulk.Description} for {_minimum}+";
    public decimal CalculatePrice(decimal quantity)
        => quantity >= _minimum ? _bulk.CalculatePrice(quantity) : _normal.CalculatePrice(quantity);
}
```

## Testing approach

* All tests use xUnit and **Arrange / Act / Assert** with those comments.
* Every public method has tests, including the unhappy paths (zero/negative quantity, fractional items,
  invalid discount percent, unknown/duplicate fruit, null arguments).
* **Boundary cases for the discount** are tested explicitly: below, exactly at, and above the threshold.
* **Rounding** is tested with one value that rounds down and one on the midpoint.
* **Composition** is tested: the decorator over both pricing models, and decorators stacked.
* The `Order` tests use the real default catalog and check the headline example end to end
  ($3.00 + $1.80 + $13.50 = $18.30).
* Tests are independent (no shared mutable state, no console capture, no clock) so they are fast and deterministic.
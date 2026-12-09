using FruitShop.Catalog;
using FruitShop.Domain;

var catalog = FruitCatalog.CreateDefault();

var order = new Order()
    .Add(catalog.Get("Apple"), 1.5m)    // 1.5 kg  -> $3.00
    .Add(catalog.Get("Banana"), 6)      // 6 items -> $1.80
    .Add(catalog.Get("Cherry"), 3m)    // 3 kg    -> $15.00 less 10% = $13.50
    .Add(catalog.Get("Chestnut"), 2m);  // 2 kg    -> $10.00 less 10% = $9.00

OrderPrinter.Print(order, Console.Out);

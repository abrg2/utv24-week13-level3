enum Currency
{
    USD,
    EUR,
    SEK
}

class Office
{
    public string Name { get; set; }
    public Currency Currency { get; set; }

    public Office(string name, Currency currency)
    {
        Name = name;
        Currency = currency;
    }
}

class Price
{
    public double AmountUSD { get; set; }

    public Price(double amountUSD)
    {
        AmountUSD = amountUSD;
    }

    public double ConvertTo(Currency currency)
    {
        // Simple static conversion rates
        return currency switch
        {
            Currency.USD => AmountUSD,
            Currency.EUR => AmountUSD * 0.85,
            Currency.SEK => AmountUSD * 10.5,
            _ => AmountUSD
        };
    }
}

abstract class Asset
{
    public string Brand { get; set; }
    public string Model { get; set; }
    public Office Office { get; set; }
    public DateTime PurchaseDate { get; set; }
    public Price Price { get; set; }

    protected Asset(string brand, string model, Office office, DateTime purchaseDate, Price price)
    {
        Brand = brand;
        Model = model;
        Office = office;
        PurchaseDate = purchaseDate;
        Price = price;
    }

    public virtual string Type => "Asset";

    public DateTime EndOfLife => PurchaseDate.AddYears(3);

    public int MonthsToEndOfLife()
    {
        return (EndOfLife.Year - DateTime.Now.Year) * 12 + EndOfLife.Month - DateTime.Now.Month;
    }

    public ConsoleColor GetColor()
    {
        int monthsLeft = MonthsToEndOfLife();

        if (monthsLeft <= 3)
            return ConsoleColor.Red;
        if (monthsLeft <= 6)
            return ConsoleColor.Yellow;

        return ConsoleColor.White;
    }

    public virtual void Print()
    {
        Console.ForegroundColor = GetColor();

        Console.WriteLine(
            $"{Type,-12} {Brand,-12} {Model,-17} {Office.Name,-12} {PurchaseDate,-15:yyyy-MM-dd} " +
            $"{Price.AmountUSD,-14} {Office.Currency,-12} {Price.ConvertTo(Office.Currency),-12}"
        );

        Console.ResetColor();
    }
}

class Computer : Asset
{
    public Computer(string brand, string model, Office office, DateTime purchaseDate, Price price)
        : base(brand, model, office, purchaseDate, price) { }

    public override string Type => "Computer";
}

class Phone : Asset
{
    public Phone(string brand, string model, Office office, DateTime purchaseDate, Price price)
        : base(brand, model, office, purchaseDate, price) { }

    public override string Type => "Phone";
}

class AssetTracker
{
    private List<Asset> assets = new List<Asset>();

    public void AddAsset(Asset asset)
    {
        assets.Add(asset);
    }

    public void PrintAssets()
    {
        var sorted = assets
            .OrderBy(a => a.Office.Name)
            .ThenBy(a => a.PurchaseDate);

        Console.WriteLine();
        Console.WriteLine("----------------------------------------------------------------------------------------------------------------------");
        Console.WriteLine($"{"Type",-10} | {"Brand",-10} | {"Model",-15} | {"Office",-10} | {"Purchase Date",-12} | {"Price in USD",9} | {"Currency",-10} | {"Local Price today",12}");
        Console.WriteLine("----------------------------------------------------------------------------------------------------------------------");

        foreach (var asset in sorted)
        {
            asset.Print();
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        var tracker = new AssetTracker();

        var usa = new Office("USA", Currency.USD);
        var sweden = new Office("Sweden", Currency.SEK);
        var spain = new Office("Spain", Currency.EUR);

        while (true)
        {
            Console.WriteLine("\nAsset Tracker");
            Console.WriteLine("  1. Add Asset");
            Console.WriteLine("  2. Show Assets");
            Console.WriteLine("  3. Exit");
            Console.Write("Choose option: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddAssetMenu(tracker, usa, sweden, spain);
                    break;

                case "2":
                    tracker.PrintAssets();
                    break;

                case "3":
                    return;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }

    static void AddAssetMenu(AssetTracker tracker, Office usa, Office sweden, Office spain)
    {
        var typeInput = "";
        while (typeInput != "1" && typeInput != "2")
        {
            Console.Write("Type (1=Computer, 2=Phone): ");
            typeInput = Console.ReadLine().Trim();
            if (typeInput == "1" || typeInput == "2")
            {
                break;
            }
            else
            {
                Console.WriteLine("Type must be 1 or 2. Try again.");
            }
        }

        Console.Write("Brand: ");
        string brand = Console.ReadLine().Trim();

        Console.Write("Model: ");
        string model = Console.ReadLine().Trim();

        Console.Write("Purchase Date (yyyy-mm-dd): ");
        DateTime date;
        while (!DateTime.TryParse(Console.ReadLine(), out date))
        {
            Console.Write("Invalid date, try again: ");
        }

        Console.Write("Price in USD: ");
        double priceValue;
        while (!double.TryParse(Console.ReadLine(), out priceValue))
        {
            Console.Write("Invalid number, try again: ");
        }

        Console.Write("Office (1=USA, 2=Sweden, 3=Spain): ");
        var officeInput = Console.ReadLine();

        Office selectedOffice = officeInput switch
        {
            "1" => usa,
            "2" => sweden,
            "3" => spain,
            _ => usa
        };

        Asset asset;

        if (typeInput == "1")
            asset = new Computer(brand, model, selectedOffice, date, new Price(priceValue));
        else
            asset = new Phone(brand, model, selectedOffice, date, new Price(priceValue));

        tracker.AddAsset(asset);

        Console.WriteLine("Asset added successfully!");
    }
}
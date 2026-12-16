
using System;

public partial class Freezer
{
    private string brand;
    private int volume;
    private int temperature;
    private bool noFrost;
    private double price;
    private string color;

    private static int count;
    private static string country;

    public string Brand
    {
        get { return brand; }
        set { brand = value; }
    }

    public int Volume
    {
        get { return volume; }
        set { volume = value; }
    }

    public int Temperature
    {
        get { return temperature; }
        set { temperature = value; }
    }

    public bool NoFrost
    {
        get { return noFrost; }
        set { noFrost = value; }
    }

    public double Price
    {
        get { return price; }
        set { price = value; }
    }

    public string Color
    {
        get { return color; }
        set { color = value; }
    }

    static Freezer()
    {
        count = 0;
        country = "Україна";
    }

    public Freezer() : this("Samsung", 200, -18, true, 15000, "Білий")
    {
    }

    public Freezer(string brand, int volume)
        : this(brand, volume, -18, false, 12000, "Білий")
    {
    }

    public Freezer(string brand, int volume, int temperature, bool noFrost, double price, string color)
    {
        this.brand = brand;
        this.volume = volume;
        this.temperature = temperature;
        this.noFrost = noFrost;
        this.price = price;
        this.color = color;

        count++;
    }
}

public partial class Freezer
{
    public override string ToString()
    {
        return "Марка: " + brand +
               "\nОб'єм: " + volume + " л" +
               "\nТемпература: " + temperature + " °C" +
               "\nNo Frost: " + (noFrost ? "Так" : "Ні") +
               "\nЦіна: " + price + " грн" +
               "\nКолір: " + color +
               "\nКраїна виробника: " + country +
               "\nКількість створених морозильників: " + count;
    }
}

class Program
{
    static void Main()
    {
        Freezer[] freezers =
        {
            new Freezer(),
            new Freezer("LG", 250),
            new Freezer("Bosch", 300, -20, true, 22000, "Срібний"),
            new Freezer("Beko", 180, -18, false, 11000, "Білий"),
            new Freezer("Whirlpool", 280, -22, true, 19000, "Чорний")
        };

        foreach (Freezer freezer in freezers)
        {
            Console.WriteLine(freezer);
            Console.WriteLine("-------------------------");
        }

        Console.ReadKey();
    }
}


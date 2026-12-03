using System;
using System.Globalization;
using System.Text;

class Currency
{
    private string name = "Undefined";
    private double exRate;

    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public double ExRate
    {
        get { return exRate; }
        set { exRate = value; }
    }

    public Currency()
    {
        name = "UAH";
        exRate = 1.0;
    }

    public Currency(string name, double exRate)
    {
        this.name = name;
        this.exRate = exRate;
    }

    public Currency(string name)
    {
        this.name = name;
        this.exRate = 1.0;
    }

    public Currency(Currency other)
    {
        name = other.name;
        exRate = other.exRate;
    }

    public override string ToString()
    {
        return $"{name} (курс: {exRate:F2} грн)";
    }
}

class Product
{
    private string name = "Undefined";
    private double price;
    private Currency cost = new Currency();
    private int quantity;
    private string producer = "Undefined";
    private double weight;   // кг

    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public double Price
    {
        get { return price; }
        set { price = value; }
    }

    public Currency Cost
    {
        get { return cost; }
        set { cost = value; }
    }

    public int Quantity
    {
        get { return quantity; }
        set { quantity = value; }
    }

    public string Producer
    {
        get { return producer; }
        set { producer = value; }
    }

    public double Weight
    {
        get { return weight; }
        set { weight = value; }
    }

    public Product()
    {
        name = "Невідомий товар";
        price = 0;
        cost = new Currency();
        quantity = 0;
        producer = "Невідомо";
        weight = 0;
    }

    public Product(string name, double price, Currency cost, int quantity, string producer, double weight)
    {
        this.name = name;
        this.price = price;
        this.cost = cost;
        this.quantity = quantity;
        this.producer = producer;
        this.weight = weight;
    }

    public Product(string name, double price, Currency cost)
    {
        this.name = name;
        this.price = price;
        this.cost = cost;
        quantity = 0;
        producer = "Невідомо";
        weight = 0;
    }

    public Product(Product other)
    {
        name = other.name;
        price = other.price;
        cost = new Currency(other.cost);
        quantity = other.quantity;
        producer = other.producer;
        weight = other.weight;
    }

    public double GetPriceInUAH()
    {
        return price * cost.ExRate;
    }

    public double GetWeightInPounds()
    {
        return weight * 2.20462;
    }

    public override string ToString()
    {
        return $"Товар: {name}\n" +
               $"  Ціна: {price:F2} {cost.Name}\n" +
               $"  Валюта: {cost}\n" +
               $"  Кількість на складі: {quantity}\n" +
               $"  Виробник: {producer}\n" +
               $"  Вага: {weight:F3} кг";
    }
}

class Program
{
    static int ReadInt(string prompt, int min = int.MinValue)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int v) && v >= min)
                return v;
            Console.WriteLine("Некоректне значення, спробуйте ще раз.");
        }
    }

    static double ReadDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string s = (Console.ReadLine() ?? "").Replace(',', '.');
            if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double v) && v >= 0)
                return v;
            Console.WriteLine("Некоректне значення, спробуйте ще раз.");
        }
    }

    static string ReadString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string s = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(s))
                return s.Trim();
            Console.WriteLine("Рядок не може бути порожнім.");
        }
    }

    static Product[] ReadProducts(int n)
    {
        Product[] products = new Product[n];
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"\n--- Товар #{i + 1} ---");
            string name = ReadString("Назва товару: ");
            double price = ReadDouble("Ціна одиниці товару: ");

            Console.WriteLine("Валюта:");
            string curName = ReadString("  Назва валюти: ");
            double exRate = ReadDouble("  Курс (грн за 1 одиницю валюти): ");
            Currency currency = new Currency(curName, exRate);

            int quantity = ReadInt("Кількість на складі: ", 0);
            string producer = ReadString("Виробник: ");
            double weight = ReadDouble("Вага одиниці товару (кг): ");

            products[i] = new Product(name, price, currency, quantity, producer, weight);
        }
        return products;
    }

    static void PrintProduct(Product p)
    {
        Console.WriteLine(p);
        Console.WriteLine($"  Ціна в гривнях: {p.GetPriceInUAH():F2} грн");
        Console.WriteLine($"  Вага у фунтах: {p.GetWeightInPounds():F3} lb");
    }

    static void PrintAll(Product[] products)
    {
        if (products == null || products.Length == 0)
        {
            Console.WriteLine("Масив порожній. Спочатку введіть дані (пункт 1).");
            return;
        }
        for (int i = 0; i < products.Length; i++)
        {
            Console.WriteLine($"\n[{i + 1}]");
            PrintProduct(products[i]);
        }
    }

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Product[] products = null;
        bool exit = false;

        while (!exit)
        {
            Console.WriteLine("\n========== МЕНЮ ==========");
            Console.WriteLine("1 - Ввести масив товарів з клавіатури");
            Console.WriteLine("2 - Вивести один товар (за номером)");
            Console.WriteLine("3 - Вивести всі товари");
            Console.WriteLine("4 - Демонстрація конструкторів (за замовч. / скорочений / копіювання)");
            Console.WriteLine("0 - Вихід");
            Console.Write("Ваш вибір: ");

            switch (Console.ReadLine())
            {
                case "1":
                    int n = ReadInt("Кількість товарів n: ", 1);
                    products = ReadProducts(n);
                    break;

                case "2":
                    if (products == null)
                    {
                        Console.WriteLine("Спочатку введіть дані (пункт 1).");
                        break;
                    }
                    int idx = ReadInt($"Номер товару (1..{products.Length}): ", 1);
                    if (idx > products.Length)
                        Console.WriteLine("Немає товару з таким номером.");
                    else
                        PrintProduct(products[idx - 1]);
                    break;

                case "3":
                    PrintAll(products);
                    break;

                case "4":
                    Product def = new Product();
                    Product shortP = new Product("Молоко", 40, new Currency("UAH"));
                    Product src = new Product("Ноутбук", 800, new Currency("USD", 41.5), 5, "Lenovo", 2.1);
                    Product copy = new Product(src);
                    copy.Name = "Ноутбук (копія)";
                    copy.Cost.ExRate = 42.0; 

                    Console.WriteLine("\nКонструктор за замовчуванням:");
                    PrintProduct(def);
                    Console.WriteLine("\nСкорочений конструктор:");
                    PrintProduct(shortP);
                    Console.WriteLine("\nОригінал:");
                    PrintProduct(src);
                    Console.WriteLine("\nКопія (змінено назву та курс):");
                    PrintProduct(copy);
                    break;

                case "0":
                    exit = true;
                    break;

                default:
                    Console.WriteLine("Невідомий пункт меню.");
                    break;
            }
        }
    }
}

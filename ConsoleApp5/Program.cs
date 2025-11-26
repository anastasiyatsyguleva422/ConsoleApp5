using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;

public class JewelryCustomer
{
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string JewelryType { get; set; } = string.Empty;
    public string Material { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal DiscountPercent { get; set; }

    public decimal CalculateFinalPrice()
    {
        return Price * (1 - DiscountPercent / 100);
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"\n=== Информация о покупателе ===");
        Console.WriteLine($"ФИО: {FullName}");
        Console.WriteLine($"Телефон: {PhoneNumber}");
        Console.WriteLine($"Тип украшения: {JewelryType}");
        Console.WriteLine($"Материал: {Material}");
        Console.WriteLine($"Цена: {FormatMoney(Price)}");
        Console.WriteLine($"Скидка: {DiscountPercent}%");
        Console.WriteLine($"Итоговая стоимость: {FormatMoney(CalculateFinalPrice())}");
    }

    private string FormatMoney(decimal amount)
    {
        return amount.ToString("N2", CultureInfo.GetCultureInfo("ru-RU")) + " руб.";
    }
}

class Program
{
    static List<JewelryCustomer> customers = new List<JewelryCustomer>();

    static void Main(string[] args)
    {
        Console.WriteLine("Магазин ювелирных украшений - система учета покупателей");

        while (true)
        {
            DisplayMenu();
            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddCustomer();
                    break;
                case "2":
                    DisplayAllCustomers();
                    break;
                case "3":
                    SearchByPhone();
                    break;
                case "4":
                    CalculateTotalProfit();
                    break;
                case "5":
                    GenerateStatistics();
                    break;
                case "0":
                    Console.WriteLine("До свидания!");
                    return;
                default:
                    Console.WriteLine("Неверный выбор! Попробуйте снова.");
                    break;
            }
        }
    }

    static void DisplayMenu()
    {
        Console.WriteLine("\n Меню");
        Console.WriteLine("1. Добавить покупателя");
        Console.WriteLine("2. Показать всех покупателей");
        Console.WriteLine("3. Поиск по номеру телефона");
        Console.WriteLine("4. Общая прибыль магазина");
        Console.WriteLine("5. Статистика по материалам");
        Console.WriteLine("0. Выход");
        Console.Write("Выберите действие: ");
    }

    static void AddCustomer()
    {
        JewelryCustomer customer = new JewelryCustomer();

        Console.WriteLine("\n Добавление нового покупателя");

        Console.Write("ФИО покупателя: ");
        customer.FullName = Console.ReadLine() ?? string.Empty;

        Console.Write("Номер телефона: ");
        customer.PhoneNumber = Console.ReadLine() ?? string.Empty;
        Console.WriteLine("Тип украшения:");
        Console.WriteLine("1 - Кольцо");
        Console.WriteLine("2 - Серьги");
        Console.WriteLine("3 - Браслет");
        Console.WriteLine("4 - Колье");
        Console.WriteLine("5 - Подвеска");
        Console.WriteLine("6 - Другое");
        Console.Write("Выберите тип: ");
        string? typeChoice = Console.ReadLine();
        customer.JewelryType = typeChoice switch
        {
            "1" => "Кольцо",
            "2" => "Серьги",
            "3" => "Браслет",
            "4" => "Колье",
            "5" => "Подвеска",
            _ => "Другое"
        };

        Console.WriteLine("Материал:");
        Console.WriteLine("1 - Золото");
        Console.WriteLine("2 - Серебро");
        Console.WriteLine("3 - Платина");
        Console.WriteLine("4 - Другой");
        Console.Write("Выберите материал: ");
        string? materialChoice = Console.ReadLine();
        customer.Material = materialChoice switch
        {
            "1" => "Золото",
            "2" => "Серебро",
            "3" => "Платина",
            _ => "Другой"
        };

        Console.Write("Цена украшения: ");
        if (decimal.TryParse(Console.ReadLine(), out decimal price))
        {
            customer.Price = price;
        }
        else
        {
            Console.WriteLine("Неверный формат! Установлена цена 0.");
            customer.Price = 0;
        }

        Console.Write("Скидка в процентах: ");
        if (decimal.TryParse(Console.ReadLine(), out decimal discount))
        {
            customer.DiscountPercent = discount;
        }
        else
        {
            Console.WriteLine("Неверный формат! Установлена скидка 0%.");
            customer.DiscountPercent = 0;
        }

        customers.Add(customer);
        Console.WriteLine($"\nПокупатель {customer.FullName} успешно добавлен!");
        Console.WriteLine($"Итоговая стоимость: {FormatMoney(customer.CalculateFinalPrice())}");
    }

    static void DisplayAllCustomers()
    {
        if (customers.Count == 0)
        {
            Console.WriteLine("Список покупателей пуст.");
            return;
        }

        Console.WriteLine($"\nПокупатели все: (всего: {customers.Count}) ===");
        foreach (var customer in customers)
        {
            customer.DisplayInfo();
        }
    }

    static void SearchByPhone()
    {
        Console.Write("\nВведите номер телефона для поиска: ");
        string? searchPhone = Console.ReadLine() ?? string.Empty;

        var foundCustomers = customers
            .Where(c => c.PhoneNumber.Contains(searchPhone, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (foundCustomers.Any())
        {
            Console.WriteLine($"\nНайдено покупателей: {foundCustomers.Count}");
            foreach (var customer in foundCustomers)
            {
                customer.DisplayInfo();
            }
        }
        else
        {
            Console.WriteLine("Покупатели с таким номером телефона не найдены.");
        }
    }

    static void CalculateTotalProfit()
    {
        decimal totalProfit = customers.Sum(c => c.CalculateFinalPrice());
        decimal totalWithoutDiscount = customers.Sum(c => c.Price);
        decimal totalDiscount = totalWithoutDiscount - totalProfit;

        Console.WriteLine($"\nФинансовая статистика");
        Console.WriteLine($"Общая стоимость без скидок: {FormatMoney(totalWithoutDiscount)}");
        Console.WriteLine($"Общая сумма предоставленных скидок: {FormatMoney(totalDiscount)}");
        Console.WriteLine($"ОБЩАЯ ПРИБЫЛЬ МАГАЗИНА: {FormatMoney(totalProfit)}");
        Console.WriteLine($"Количество совершенных покупок: {customers.Count}");
    }

    static void GenerateStatistics()
    {
        if (customers.Count == 0)
        {
            Console.WriteLine("Нет данных для статистики.");
            return;
        }

        Console.WriteLine($"\nСтатистика по материалам");

        var materialStats = customers
            .GroupBy(c => c.Material)
            .Select(g => new
            {
                Material = g.Key,
                Count = g.Count(),
                TotalRevenue = g.Sum(c => c.CalculateFinalPrice()),
                Percentage = (decimal)g.Count() / customers.Count * 100
            })
            .OrderByDescending(x => x.TotalRevenue);

        foreach (var stat in materialStats)
        {
            Console.WriteLine($"{stat.Material}:");
            Console.WriteLine($"  Количество продаж: {stat.Count}");
            Console.WriteLine($"  Общая выручка: {FormatMoney(stat.TotalRevenue)}");
            Console.WriteLine($"  Доля в продажах: {stat.Percentage:N1}%");
        }

        Console.WriteLine($"\n Статистика по типам украшений");

        var typeStats = customers
            .GroupBy(c => c.JewelryType)
            .Select(g => new
            {
                Type = g.Key,
                Count = g.Count(),
                TotalRevenue = g.Sum(c => c.CalculateFinalPrice())
            })
            .OrderByDescending(x => x.TotalRevenue);

        foreach (var stat in typeStats)
        {
            Console.WriteLine($"{stat.Type}: {stat.Count} продаж, выручка: {FormatMoney(stat.TotalRevenue)}");
        }
    }

    static string FormatMoney(decimal amount)
    {
        return amount.ToString("N2", CultureInfo.GetCultureInfo("ru-RU")) + " руб.";
    }
}

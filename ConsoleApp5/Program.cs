using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;

public class SportCustomer
{
    public string FullName { get; set; } = string.Empty;
    public int Age { get; set; }
    public string ProductType { get; set; } = string.Empty;
    public string Size { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;

    public void DisplayInfo()
    {
        Console.WriteLine($"\n Информация о покупателе");
        Console.WriteLine($"ФИО: {FullName}");
        Console.WriteLine($"Возраст: {Age} лет");
        Console.WriteLine($"Товар: {ProductType}");
        Console.WriteLine($"Размер: {Size}");
        Console.WriteLine($"Цена: {FormatMoney(Price)}");
        Console.WriteLine($"Способ оплаты: {PaymentMethod}");
    }

    private string FormatMoney(decimal amount)
    {
        return amount.ToString("N2", CultureInfo.GetCultureInfo("ru-RU")) + " руб.";
    }
}

class Program
{
    static List<SportCustomer> customers = new List<SportCustomer>();

    static void Main(string[] args)
    {
        Console.WriteLine("Магазин спортивной одежды - система учета покупателей");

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
                    SearchByAge();
                    break;
                case "4":
                    SortByPrice();
                    break;
                case "5":
                    DisplayStatistics();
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
        Console.WriteLine("\n МЕНЮ ");
        Console.WriteLine("1. Добавить покупателя");
        Console.WriteLine("2. Показать всех покупателей");
        Console.WriteLine("3. Поиск по возрасту");
        Console.WriteLine("4. Сортировка по стоимости");
        Console.WriteLine("5. Статистика магазина");
        Console.WriteLine("0. Выход");
        Console.Write("Выберите действие: ");
    }

    static void AddCustomer()
    {
        SportCustomer customer = new SportCustomer();

        Console.WriteLine("\n=== ДОБАВЛЕНИЕ НОВОГО ПОКУПАТЕЛЯ ===");

        Console.Write("ФИО покупателя: ");
        customer.FullName = Console.ReadLine() ?? string.Empty;

        Console.Write("Возраст: ");
        if (int.TryParse(Console.ReadLine(), out int age))
        {
            customer.Age = age;
        }
        else
        {
            Console.WriteLine("Неверный формат! Установлен возраст 18 лет.");
            customer.Age = 18;
        }

        Console.WriteLine("Тип товара:");
        Console.WriteLine("1 - Кроссовки");
        Console.WriteLine("2 - Футболка");
        Console.WriteLine("3 - Спортивные шорты");
        Console.WriteLine("4 - Спортивный костюм");
        Console.WriteLine("5 - Куртка");
        Console.WriteLine("6 - Шапка");
        Console.WriteLine("7 - Другое");
        Console.Write("Выберите тип товара: ");
        string? productChoice = Console.ReadLine();
        customer.ProductType = productChoice switch
        {
            "1" => "Кроссовки",
            "2" => "Футболка",
            "3" => "Спортивные шорты",
            "4" => "Спортивный костюм",
            "5" => "Куртка",
            "6" => "Шапка",
            _ => "Другое"
        };

        Console.Write("Размер: ");
        customer.Size = Console.ReadLine() ?? string.Empty;

        Console.Write("Цена товара: ");
        if (decimal.TryParse(Console.ReadLine(), out decimal price))
        {
            customer.Price = price;
        }
        else
        {
            Console.WriteLine("Неверный формат! Установлена цена 0.");
            customer.Price = 0;
        }

        Console.WriteLine("Способ оплаты:");
        Console.WriteLine("1 - Наличные");
        Console.WriteLine("2 - Карта");
        Console.Write("Выберите способ оплаты: ");
        string? paymentChoice = Console.ReadLine();
        customer.PaymentMethod = paymentChoice == "1" ? "Наличные" : "Карта";

        customers.Add(customer);
        Console.WriteLine($"\nПокупатель {customer.FullName} успешно добавлен!");
    }

    static void DisplayAllCustomers()
    {
        if (customers.Count == 0)
        {
            Console.WriteLine("Список покупателей пуст.");
            return;
        }

        Console.WriteLine($"\nВсе покупатели(всего: {customers.Count}) ===");
        for (int i = 0; i < customers.Count; i++)
        {
            Console.WriteLine($"\n--- Покупатель #{i + 1} ---");
            customers[i].DisplayInfo();
        }
    }

    static void SearchByAge()
    {
        if (customers.Count == 0)
        {
            Console.WriteLine("Список покупателей пуст. Нечего искать.");
            return;
        }

        Console.WriteLine("\nПоиск по возрасту");
        Console.WriteLine("1. Поиск по точному возрасту");
        Console.WriteLine("2. Поиск по диапазону возрастов");
        Console.Write("Выберите тип поиска: ");

        string? searchType = Console.ReadLine();

        if (searchType == "1")
        {
            Console.Write("Введите возраст для поиска: ");
            if (int.TryParse(Console.ReadLine(), out int exactAge))
            {
                var foundCustomers = customers
                    .Where(c => c.Age == exactAge)
                    .ToList();

                DisplaySearchResults(foundCustomers, $"покупатели возраста {exactAge} лет");
            }
            else
            {
                Console.WriteLine("Неверный формат возраста!");
            }
        }
        else if (searchType == "2")
        {
            Console.Write("Введите минимальный возраст: ");
            if (int.TryParse(Console.ReadLine(), out int minAge))
            {
                Console.Write("Введите максимальный возраст: ");
                if (int.TryParse(Console.ReadLine(), out int maxAge))
                {
                    var foundCustomers = customers
                        .Where(c => c.Age >= minAge && c.Age <= maxAge)
                        .ToList();

                    DisplaySearchResults(foundCustomers, $"покупатели возраста от {minAge} до {maxAge} лет");
                }
                else
                {
                    Console.WriteLine("Неверный формат возраста!");
                }
            }
            else
            {
                Console.WriteLine("Неверный формат возраста!");
            }
        }
        else
        {
            Console.WriteLine("Неверный выбор!");
        }
    }

    static void SortByPrice()
    {
        if (customers.Count == 0)
        {
            Console.WriteLine("Список покупателей пуст. Нечего сортировать.");
            return;
        }

        Console.WriteLine("\nСортировка по стоимости");
        Console.WriteLine("1. По возрастанию цены");
        Console.WriteLine("2. По убыванию цены");
        Console.Write("Выберите тип сортировки: ");

        string? sortType = Console.ReadLine();
        List<SportCustomer> sortedCustomers;

        if (sortType == "1")
        {
            sortedCustomers = customers.OrderBy(c => c.Price).ToList();
            Console.WriteLine("\nПокупатели(сортировка по возрастанию цены) ===");
        }
        else if (sortType == "2")
        {
            sortedCustomers = customers.OrderByDescending(c => c.Price).ToList();
            Console.WriteLine("\nПокупатели (сортировка по убыванию цены) ===");
        }
        else
        {
            Console.WriteLine("Неверный выбор!");
            return;
        }

        for (int i = 0; i < sortedCustomers.Count; i++)
        {
            Console.WriteLine($"\n--- #{i + 1} ---");
            sortedCustomers[i].DisplayInfo();
        }
    }

    static void DisplayStatistics()
    {
        if (customers.Count == 0)
        {
            Console.WriteLine("Нет данных для статистики.");
            return;
        }

        Console.WriteLine($"\nСтатистика магазина: ");

        decimal totalRevenue = customers.Sum(c => c.Price);
        decimal averagePrice = customers.Average(c => c.Price);
        int totalCustomers = customers.Count;

        Console.WriteLine($"Общее количество покупателей: {totalCustomers}");
        Console.WriteLine($"Общая выручка: {FormatMoney(totalRevenue)}");
        Console.WriteLine($"Средний чек: {FormatMoney(averagePrice)}");

        Console.WriteLine($"\nВозрастные группы: ");
        var ageGroups = new[]
        {
            new { Name = "До 18 лет", Min = 0, Max = 18 },
            new { Name = "19-25 лет", Min = 19, Max = 25 },
            new { Name = "26-35 лет", Min = 26, Max = 35 },
            new { Name = "36-50 лет", Min = 36, Max = 50 },
            new { Name = "Старше 50", Min = 51, Max = 150 }
        };

        foreach (var group in ageGroups)
        {
            var groupCustomers = customers.Where(c => c.Age >= group.Min && c.Age <= group.Max).ToList();
            if (groupCustomers.Count > 0)
            {
                decimal groupRevenue = groupCustomers.Sum(c => c.Price);
                Console.WriteLine($"{group.Name}: {groupCustomers.Count} чел., выручка: {FormatMoney(groupRevenue)}");
            }
        }

        Console.WriteLine($"\nПопулярность товаров: ");
        var productStats = customers
            .GroupBy(c => c.ProductType)
            .Select(g => new
            {
                Product = g.Key,
                Count = g.Count(),
                Revenue = g.Sum(c => c.Price),
                Percentage = (decimal)g.Count() / customers.Count * 100
            })
            .OrderByDescending(x => x.Revenue);

        foreach (var stat in productStats)
        {
            Console.WriteLine($"{stat.Product}: {stat.Count} продаж, выручка: {FormatMoney(stat.Revenue)} ({stat.Percentage:N1}%)");
        }

        Console.WriteLine($"\nСпособ оплаты: ");
        var paymentStats = customers
            .GroupBy(c => c.PaymentMethod)
            .Select(g => new
            {
                Method = g.Key,
                Count = g.Count(),
                Revenue = g.Sum(c => c.Price)
            });

        foreach (var stat in paymentStats)
        {
            Console.WriteLine($"{stat.Method}: {stat.Count} покупок, выручка: {FormatMoney(stat.Revenue)}");
        }
    }

    static void DisplaySearchResults(List<SportCustomer> foundCustomers, string searchDescription)
    {
        if (foundCustomers.Any())
        {
            Console.WriteLine($"\nНайдено {foundCustomers.Count} {searchDescription}:");
            foreach (var customer in foundCustomers)
            {
                customer.DisplayInfo();
            }
        }
        else
        {
            Console.WriteLine($"Покупатели {searchDescription} не найдены.");
        }
    }

    static string FormatMoney(decimal amount)
    {
        return amount.ToString("N2", CultureInfo.GetCultureInfo("ru-RU")) + " руб.";
    }
}

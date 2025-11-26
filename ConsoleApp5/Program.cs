using System;
using System.Collections.Generic;
using System.Linq;

public class BuildingItem
{
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public int MinStock { get; set; }

    public void DisplayInfo()
    {
        Console.WriteLine($"\nназвание: {Name}");
        Console.WriteLine($"категория: {Category}");
        Console.WriteLine($"цена: {Price} руб.");
        Console.WriteLine($"количество: {Quantity}");
        Console.WriteLine($"мин. остаток: {MinStock}");
        CheckStock();
    }

    public void ReduceQuantity(int amount)
    {
        if (amount <= Quantity)
        {
            Quantity -= amount;
            Console.WriteLine($"продано {amount} ед. товара {Name}");
            CheckStock();
        }
        else
        {
            Console.WriteLine("недостаточно товара на складе");
        }
    }

    public void CheckStock()
    {
        if (Quantity <= MinStock)
        {
            Console.WriteLine($"внимание! товар {Name} почти закончился (осталось: {Quantity})");
        }
    }
}

class Program
{
    static List<BuildingItem> items = new List<BuildingItem>();

    static void Main(string[] args)
    {
        Console.WriteLine("строительный магазин - система учета товаров");

        while (true)
        {
            Console.WriteLine("\nменю:");
            Console.WriteLine("1. добавить товар");
            Console.WriteLine("2. удалить товар");
            Console.WriteLine("3. просмотреть все товары");
            Console.WriteLine("4. поиск по названию");
            Console.WriteLine("5. продать товар");
            Console.WriteLine("6. проверить остатки");
            Console.WriteLine("0. выход");
            Console.Write("выберите действие: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddItem();
                    break;
                case "2":
                    RemoveItem();
                    break;
                case "3":
                    DisplayAllItems();
                    break;
                case "4":
                    SearchByName();
                    break;
                case "5":
                    SellItem();
                    break;
                case "6":
                    CheckAllStock();
                    break;
                case "0":
                    Console.WriteLine("до свидания!");
                    return;
                default:
                    Console.WriteLine("неверный выбор!");
                    break;
            }
        }
    }

    static void AddItem()
    {
        BuildingItem item = new BuildingItem();

        Console.WriteLine("\nдобавление нового товара");

        Console.Write("название товара: ");
        item.Name = Console.ReadLine() ?? "";

        Console.WriteLine("категория:");
        Console.WriteLine("1 - инструмент");
        Console.WriteLine("2 - отделка");
        Console.WriteLine("3 - сантехника");
        Console.WriteLine("4 - электротовары");
        Console.WriteLine("5 - строительные материалы");
        Console.WriteLine("6 - другое");
        Console.Write("выберите категорию: ");

        string? categoryChoice = Console.ReadLine();
        item.Category = categoryChoice switch
        {
            "1" => "инструмент",
            "2" => "отделка",
            "3" => "сантехника",
            "4" => "электротовары",
            "5" => "строительные материалы",
            _ => "другое"
        };

        Console.Write("цена за единицу: ");
        if (decimal.TryParse(Console.ReadLine(), out decimal price))
        {
            item.Price = price;
        }
        else
        {
            Console.WriteLine("неверный формат! установлена цена 0");
            item.Price = 0;
        }

        Console.Write("количество на складе: ");
        if (int.TryParse(Console.ReadLine(), out int quantity))
        {
            item.Quantity = quantity;
        }
        else
        {
            Console.WriteLine("неверный формат! установлено количество 0");
            item.Quantity = 0;
        }

        Console.Write("минимальный остаток: ");
        if (int.TryParse(Console.ReadLine(), out int minStock))
        {
            item.MinStock = minStock;
        }
        else
        {
            Console.WriteLine("неверный формат! установлен минимум 0");
            item.MinStock = 0;
        }

        items.Add(item);
        Console.WriteLine($"товар {item.Name} успешно добавлен!");
    }

    static void RemoveItem()
    {
        if (items.Count == 0)
        {
            Console.WriteLine("список товаров пуст");
            return;
        }

        Console.Write("введите название товара для удаления: ");
        string? name = Console.ReadLine();

        var item = items.FirstOrDefault(i => i.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

        if (item != null)
        {
            items.Remove(item);
            Console.WriteLine($"товар {name} удален");
        }
        else
        {
            Console.WriteLine("товар не найден");
        }
    }

    static void DisplayAllItems()
    {
        if (items.Count == 0)
        {
            Console.WriteLine("список товаров пуст");
            return;
        }

        Console.WriteLine($"\nвсе товары (всего: {items.Count})");

        foreach (var item in items)
        {
            item.DisplayInfo();
        }
    }

    static void SearchByName()
    {
        if (items.Count == 0)
        {
            Console.WriteLine("список товаров пуст");
            return;
        }

        Console.Write("введите название для поиска: ");
        string? searchName = Console.ReadLine();

        var foundItems = items
            .Where(i => i.Name.Contains(searchName ?? "", StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (foundItems.Count > 0)
        {
            Console.WriteLine($"найдено товаров: {foundItems.Count}");
            foreach (var item in foundItems)
            {
                item.DisplayInfo();
            }
        }
        else
        {
            Console.WriteLine("товары не найдены");
        }
    }

    static void SellItem()
    {
        if (items.Count == 0)
        {
            Console.WriteLine("список товаров пуст");
            return;
        }

        Console.Write("введите название товара для продажи: ");
        string? name = Console.ReadLine();

        var item = items.FirstOrDefault(i => i.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

        if (item != null)
        {
            Console.Write($"введите количество для продажи (доступно: {item.Quantity}): ");
            if (int.TryParse(Console.ReadLine(), out int amount))
            {
                item.ReduceQuantity(amount);
            }
            else
            {
                Console.WriteLine("неверный формат количества");
            }
        }
        else
        {
            Console.WriteLine("товар не найден");
        }
    }

    static void CheckAllStock()
    {
        if (items.Count == 0)
        {
            Console.WriteLine("список товаров пуст");
            return;
        }

        var lowStockItems = items.Where(i => i.Quantity <= i.MinStock).ToList();

        if (lowStockItems.Count > 0)
        {
            Console.WriteLine("\nтовары с низким остатком:");
            foreach (var item in lowStockItems)
            {
                Console.WriteLine($"{item.Name} - осталось {item.Quantity} (мин: {item.MinStock})");
            }
        }
        else
        {
            Console.WriteLine("все товары в достаточном количестве");
        }
    }
}

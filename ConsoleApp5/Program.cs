using System;
using System.Collections.Generic;
using System.Linq;

public class TaxiCar
{
    public string Brand { get; set; } = "";
    public string Model { get; set; } = "";
    public int Year { get; set; }
    public int Mileage { get; set; }
    public string Condition { get; set; } = "в работе";
    public string Driver { get; set; } = "";

    public void DisplayInfo()
    {
        Console.WriteLine($"\nмарка: {Brand}");
        Console.WriteLine($"модель: {Model}");
        Console.WriteLine($"год выпуска: {Year}");
        Console.WriteLine($"пробег: {Mileage} км");
        Console.WriteLine($"состояние: {Condition}");
        Console.WriteLine($"водитель: {Driver}");
    }

    public void SetCondition(string newCondition)
    {
        Condition = newCondition;
        Console.WriteLine($"состояние автомобиля {Brand} {Model} изменено на: {newCondition}");
    }

    public void UpdateMileage(int newMileage)
    {
        if (newMileage >= Mileage)
        {
            Mileage = newMileage;
            Console.WriteLine($"пробег автомобиля {Brand} {Model} обновлен: {newMileage} км");
        }
        else
        {
            Console.WriteLine("новый пробег не может быть меньше текущего");
        }
    }
}

class Program
{
    static List<TaxiCar> cars = new List<TaxiCar>();

    static void Main(string[] args)
    {
        Console.WriteLine("такcопарк - система учета автомобилей");

        while (true)
        {
            Console.WriteLine("\nменю:");
            Console.WriteLine("1. добавить автомобиль");
            Console.WriteLine("2. показать все автомобили");
            Console.WriteLine("3. изменить состояние");
            Console.WriteLine("4. обновить пробег");
            Console.WriteLine("5. поиск по водителю");
            Console.WriteLine("6. статистика");
            Console.WriteLine("0. выход");
            Console.Write("выберите действие: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddCar();
                    break;
                case "2":
                    DisplayAllCars();
                    break;
                case "3":
                    ChangeCondition();
                    break;
                case "4":
                    UpdateCarMileage();
                    break;
                case "5":
                    SearchByDriver();
                    break;
                case "6":
                    ShowStatistics();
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

    static void AddCar()
    {
        TaxiCar car = new TaxiCar();

        Console.WriteLine("\nдобавление нового автомобиля");

        Console.Write("марка: ");
        car.Brand = Console.ReadLine() ?? "";

        Console.Write("модель: ");
        car.Model = Console.ReadLine() ?? "";

        Console.Write("год выпуска: ");
        if (int.TryParse(Console.ReadLine(), out int year))
        {
            car.Year = year;
        }
        else
        {
            Console.WriteLine("неверный формат! установлен 2020 год");
            car.Year = 2020;
        }

        Console.Write("пробег (км): ");
        if (int.TryParse(Console.ReadLine(), out int mileage))
        {
            car.Mileage = mileage;
        }
        else
        {
            Console.WriteLine("неверный формат! установлен пробег 0");
            car.Mileage = 0;
        }

        Console.WriteLine("состояние:");
        Console.WriteLine("1 - в работе");
        Console.WriteLine("2 - на ремонте");
        Console.Write("выберите состояние: ");

        string? conditionChoice = Console.ReadLine();
        car.Condition = conditionChoice == "2" ? "на ремонте" : "в работе";

        Console.Write("водитель: ");
        car.Driver = Console.ReadLine() ?? "";

        cars.Add(car);
        Console.WriteLine($"автомобиль {car.Brand} {car.Model} успешно добавлен!");
    }

    static void DisplayAllCars()
    {
        if (cars.Count == 0)
        {
            Console.WriteLine("список автомобилей пуст");
            return;
        }

        Console.WriteLine($"\nвсе автомобили (всего: {cars.Count})");

        foreach (var car in cars)
        {
            car.DisplayInfo();
        }
    }

    static void ChangeCondition()
    {
        if (cars.Count == 0)
        {
            Console.WriteLine("список автомобилей пуст");
            return;
        }

        Console.Write("введите марку автомобиля: ");
        string? brand = Console.ReadLine();

        Console.Write("введите модель автомобиля: ");
        string? model = Console.ReadLine();

        var car = cars.FirstOrDefault(c =>
            c.Brand.Equals(brand, StringComparison.OrdinalIgnoreCase) &&
            c.Model.Equals(model, StringComparison.OrdinalIgnoreCase));

        if (car != null)
        {
            Console.WriteLine("выберите новое состояние:");
            Console.WriteLine("1 - в работе");
            Console.WriteLine("2 - на ремонте");
            string? conditionChoice = Console.ReadLine();

            string newCondition = conditionChoice == "2" ? "на ремонте" : "в работе";
            car.SetCondition(newCondition);
        }
        else
        {
            Console.WriteLine("автомобиль не найден");
        }
    }

    static void UpdateCarMileage()
    {
        if (cars.Count == 0)
        {
            Console.WriteLine("список автомобилей пуст");
            return;
        }

        Console.Write("введите марку автомобиля: ");
        string? brand = Console.ReadLine();

        Console.Write("введите модель автомобиля: ");
        string? model = Console.ReadLine();

        var car = cars.FirstOrDefault(c =>
            c.Brand.Equals(brand, StringComparison.OrdinalIgnoreCase) &&
            c.Model.Equals(model, StringComparison.OrdinalIgnoreCase));

        if (car != null)
        {
            Console.Write($"текущий пробег: {car.Mileage} км. введите новый пробег: ");
            if (int.TryParse(Console.ReadLine(), out int newMileage))
            {
                car.UpdateMileage(newMileage);
            }
            else
            {
                Console.WriteLine("неверный формат пробега");
            }
        }
        else
        {
            Console.WriteLine("автомобиль не найден");
        }
    }

    static void SearchByDriver()
    {
        if (cars.Count == 0)
        {
            Console.WriteLine("список автомобилей пуст");
            return;
        }

        Console.Write("введите имя водителя для поиска: ");
        string? driverName = Console.ReadLine();

        var foundCars = cars
            .Where(c => c.Driver.Contains(driverName ?? "", StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (foundCars.Count > 0)
        {
            Console.WriteLine($"найдено автомобилей: {foundCars.Count}");
            foreach (var car in foundCars)
            {
                car.DisplayInfo();
            }
        }
        else
        {
            Console.WriteLine("автомобили не найдены");
        }
    }

    static void ShowStatistics()
    {
        if (cars.Count == 0)
        {
            Console.WriteLine("нет данных для статистики");
            return;
        }

        int working = cars.Count(c => c.Condition == "в работе");
        int repairing = cars.Count(c => c.Condition == "на ремонте");
        int totalMileage = cars.Sum(c => c.Mileage);
        double avgMileage = cars.Average(c => c.Mileage);
        int oldestYear = cars.Min(c => c.Year);

        Console.WriteLine("\nстатистика таксопарка:");
        Console.WriteLine($"всего автомобилей: {cars.Count}");
        Console.WriteLine($"в работе: {working}");
        Console.WriteLine($"на ремонте: {repairing}");
        Console.WriteLine($"общий пробег: {totalMileage} км");
        Console.WriteLine($"средний пробег: {avgMileage:F0} км");
        Console.WriteLine($"самый старый автомобиль: {oldestYear} года");

        var brandStats = cars
            .GroupBy(c => c.Brand)
            .Select(g => new
            {
                Brand = g.Key,
                Count = g.Count()
            })
            .OrderByDescending(x => x.Count);

        Console.WriteLine("\nраспределение по маркам:");
        foreach (var stat in brandStats)
        {
            Console.WriteLine($"{stat.Brand}: {stat.Count}");
        }
    }
}

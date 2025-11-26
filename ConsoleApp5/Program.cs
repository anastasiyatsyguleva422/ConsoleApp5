using System;
using System.Collections.Generic;
using System.Linq;

public class ShelterAnimal
{
    public string Name { get; set; } = "";
    public string AnimalType { get; set; } = "";
    public int Age { get; set; }
    public bool HasVaccinations { get; set; }
    public DateTime AdmissionDate { get; set; }
    public string Status { get; set; } = "в приюте";

    public void DisplayInfo()
    {
        Console.WriteLine($"\nкличка: {Name}");
        Console.WriteLine($"вид: {AnimalType}");
        Console.WriteLine($"возраст: {Age} лет");
        Console.WriteLine($"прививки: {(HasVaccinations ? "да" : "нет")}");
        Console.WriteLine($"дата поступления: {AdmissionDate:dd.MM.yyyy}");
        Console.WriteLine($"статус: {Status}");
    }

    public void TakeHome()
    {
        Status = "забрали домой";
        Console.WriteLine($"животное {Name} теперь отмечено как забранное домой");
    }
}

class Program
{
    static List<ShelterAnimal> animals = new List<ShelterAnimal>();

    static void Main(string[] args)
    {
        Console.WriteLine("питомник для бездомных животных - система учета");

        while (true)
        {
            Console.WriteLine("\nменю:");
            Console.WriteLine("1. добавить животное");
            Console.WriteLine("2. показать всех животных");
            Console.WriteLine("3. животные без прививок");
            Console.WriteLine("4. поиск по кличке");
            Console.WriteLine("5. забрать домой");
            Console.WriteLine("6. статистика");
            Console.WriteLine("0. выход");
            Console.Write("выберите действие: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddAnimal();
                    break;
                case "2":
                    DisplayAllAnimals();
                    break;
                case "3":
                    ShowUnvaccinated();
                    break;
                case "4":
                    SearchByName();
                    break;
                case "5":
                    MarkAsTakenHome();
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

    static void AddAnimal()
    {
        ShelterAnimal animal = new ShelterAnimal();

        Console.WriteLine("\nдобавление нового животного");

        Console.Write("кличка: ");
        animal.Name = Console.ReadLine() ?? "";

        Console.WriteLine("вид животного:");
        Console.WriteLine("1 - кот");
        Console.WriteLine("2 - собака");
        Console.WriteLine("3 - кролик");
        Console.WriteLine("4 - птица");
        Console.WriteLine("5 - другое");
        Console.Write("выберите вид: ");

        string? typeChoice = Console.ReadLine();
        animal.AnimalType = typeChoice switch
        {
            "1" => "кот",
            "2" => "собака",
            "3" => "кролик",
            "4" => "птица",
            _ => "другое"
        };

        Console.Write("возраст (лет): ");
        if (int.TryParse(Console.ReadLine(), out int age))
        {
            animal.Age = age;
        }
        else
        {
            Console.WriteLine("неверный формат! установлен возраст 1 год");
            animal.Age = 1;
        }

        Console.Write("есть прививки? (да/нет): ");
        string? vaccinesInput = Console.ReadLine();
        animal.HasVaccinations = vaccinesInput?.ToLower() == "да";

        Console.Write("дата поступления (дд.мм.гггг): ");
        string? dateInput = Console.ReadLine();
        if (DateTime.TryParseExact(dateInput, "dd.MM.yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime admissionDate))
        {
            animal.AdmissionDate = admissionDate;
        }
        else
        {
            Console.WriteLine("неверный формат! установлена текущая дата");
            animal.AdmissionDate = DateTime.Today;
        }

        animals.Add(animal);
        Console.WriteLine($"животное {animal.Name} успешно добавлено!");
    }

    static void DisplayAllAnimals()
    {
        if (animals.Count == 0)
        {
            Console.WriteLine("список животных пуст");
            return;
        }

        Console.WriteLine($"\nвсе животные (всего: {animals.Count})");

        foreach (var animal in animals)
        {
            animal.DisplayInfo();
        }
    }

    static void ShowUnvaccinated()
    {
        var unvaccinated = animals.Where(a => !a.HasVaccinations && a.Status == "в приюте").ToList();

        if (unvaccinated.Count > 0)
        {
            Console.WriteLine($"\nживотные без прививок (всего: {unvaccinated.Count})");
            foreach (var animal in unvaccinated)
            {
                animal.DisplayInfo();
            }
        }
        else
        {
            Console.WriteLine("нет животных без прививок");
        }
    }

    static void SearchByName()
    {
        if (animals.Count == 0)
        {
            Console.WriteLine("список животных пуст");
            return;
        }

        Console.Write("введите кличку для поиска: ");
        string? searchName = Console.ReadLine();

        var foundAnimals = animals
            .Where(a => a.Name.Contains(searchName ?? "", StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (foundAnimals.Count > 0)
        {
            Console.WriteLine($"найдено животных: {foundAnimals.Count}");
            foreach (var animal in foundAnimals)
            {
                animal.DisplayInfo();
            }
        }
        else
        {
            Console.WriteLine("животные не найдены");
        }
    }

    static void MarkAsTakenHome()
    {
        if (animals.Count == 0)
        {
            Console.WriteLine("список животных пуст");
            return;
        }

        Console.Write("введите кличку животного, которого забрали домой: ");
        string? name = Console.ReadLine();

        var animal = animals.FirstOrDefault(a => a.Name.Equals(name, StringComparison.OrdinalIgnoreCase) && a.Status == "в приюте");

        if (animal != null)
        {
            animal.TakeHome();
        }
        else
        {
            Console.WriteLine("животное не найдено или уже забрано домой");
        }
    }

    static void ShowStatistics()
    {
        if (animals.Count == 0)
        {
            Console.WriteLine("нет данных для статистики");
            return;
        }

        int inShelter = animals.Count(a => a.Status == "в приюте");
        int takenHome = animals.Count(a => a.Status == "забрали домой");
        int withVaccines = animals.Count(a => a.HasVaccinations);
        int withoutVaccines = animals.Count(a => !a.HasVaccinations);

        Console.WriteLine("\nстатистика приюта:");
        Console.WriteLine($"всего животных: {animals.Count}");
        Console.WriteLine($"в приюте: {inShelter}");
        Console.WriteLine($"забрали домой: {takenHome}");
        Console.WriteLine($"с прививками: {withVaccines}");
        Console.WriteLine($"без прививок: {withoutVaccines}");

        var typeStats = animals
            .GroupBy(a => a.AnimalType)
            .Select(g => new
            {
                Type = g.Key,
                Count = g.Count()
            })
            .OrderByDescending(x => x.Count);

        Console.WriteLine("\nраспределение по видам:");
        foreach (var stat in typeStats)
        {
            Console.WriteLine($"{stat.Type}: {stat.Count}");
        }
    }
}

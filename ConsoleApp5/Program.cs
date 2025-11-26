using System;
using System.Collections.Generic;
using System.Linq;

public class TourCustomer
{
    public string FullName { get; set; } = string.Empty;
    public string PassportNumber { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string TourDestination { get; set; } = string.Empty;
    public DateTime DepartureDate { get; set; }
    public DateTime ReturnDate { get; set; }
    public int NumberOfTravelers { get; set; }
    public decimal TourPrice { get; set; }
    public bool IsPaid { get; set; }

    public void DisplayCustomerInfo()
    {
        Console.WriteLine($"\n Информация о туристе ");
        Console.WriteLine($"ФИО: {FullName}");
        Console.WriteLine($"Паспорт: {PassportNumber}");
        Console.WriteLine($"Телефон: {PhoneNumber}");
        Console.WriteLine($"Email: {Email}");
        Console.WriteLine($"Тур: {TourDestination}");
        Console.WriteLine($"Дата вылета: {DepartureDate:dd.MM.yyyy}");
        Console.WriteLine($"Дата возврата: {ReturnDate:dd.MM.yyyy}");
        Console.WriteLine($"Количество путешественников: {NumberOfTravelers}");
        Console.WriteLine($"Стоимость тура: {TourPrice:N2} руб.");
        Console.WriteLine($"Оплачено: {(IsPaid ? "Да" : "Нет")}");
    }

    public int CalculateTripDuration()
    {
        return (ReturnDate - DepartureDate).Days;
    }

    public decimal CalculateTotalCost()
    {
        return TourPrice * NumberOfTravelers;
    }

    public void MarkAsPaid()
    {
        IsPaid = true;
        Console.WriteLine($"Тур для {FullName} отмечен как оплаченный");
    }
}

class Program
{
    static List<TourCustomer> customers = new List<TourCustomer>();

    static void Main(string[] args)
    {
        Console.WriteLine("Туристическое агентство - система управления клиентами");

        while (true)
        {
            DisplayMenu();
            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddNewCustomer();
                    break;
                case "2":
                    DisplayAllCustomers();
                    break;
                case "3":
                    SearchCustomerByName();
                    break;
                case "4":
                    MarkCustomerAsPaid();
                    break;
                case "5":
                    DisplayUpcomingTours();
                    break;
                case "6":
                    CalculateTotalRevenue();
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
        Console.WriteLine("1. Добавить нового клиента");
        Console.WriteLine("2. Показать всех клиентов");
        Console.WriteLine("3. Поиск клиента по имени");
        Console.WriteLine("4. Отметить тур как оплаченный");
        Console.WriteLine("5. Показать ближайшие туры");
        Console.WriteLine("6. Общая выручка агентства");
        Console.WriteLine("0. Выход");
        Console.Write("Выберите действие: ");
    }

    static void AddNewCustomer()
    {
        TourCustomer customer = new TourCustomer();

        Console.WriteLine("\n Добавление нового клиента ");

        Console.Write("ФИО: ");
        customer.FullName = Console.ReadLine() ?? string.Empty;

        Console.Write("Номер паспорта: ");
        customer.PassportNumber = Console.ReadLine() ?? string.Empty;

        Console.Write("Телефон: ");
        customer.PhoneNumber = Console.ReadLine() ?? string.Empty;

        Console.Write("Email: ");
        customer.Email = Console.ReadLine() ?? string.Empty;

        Console.Write("Направление тура: ");
        customer.TourDestination = Console.ReadLine() ?? string.Empty;

        Console.Write("Дата вылета (дд.мм.гггг): ");
        string? departureInput = Console.ReadLine();
        if (DateTime.TryParseExact(departureInput, "dd.MM.yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime departureDate))
        {
            customer.DepartureDate = departureDate;
        }
        else
        {
            Console.WriteLine("Неверный формат даты! Установлена текущая дата.");
            customer.DepartureDate = DateTime.Today;
        }

        Console.Write("Дата возврата (дд.мм.гггг): ");
        string? returnInput = Console.ReadLine();
        if (DateTime.TryParseExact(returnInput, "dd.MM.yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime returnDate))
        {
            customer.ReturnDate = returnDate;
        }
        else
        {
            Console.WriteLine("Неверный формат даты! Установлена дата через 7 дней.");
            customer.ReturnDate = DateTime.Today.AddDays(7);
        }

        Console.Write("Количество путешественников: ");
        if (int.TryParse(Console.ReadLine(), out int travelers))
        {
            customer.NumberOfTravelers = travelers;
        }
        else
        {
            Console.WriteLine("Неверный формат! Установлено значение 1.");
            customer.NumberOfTravelers = 1;
        }

        Console.Write("Стоимость тура на одного: ");
        if (decimal.TryParse(Console.ReadLine(), out decimal price))
        {
            customer.TourPrice = price;
        }
        else
        {
            Console.WriteLine("Неверный формат! Установлена стоимость 0.");
            customer.TourPrice = 0;
        }

        Console.Write("Оплачено? (да/нет): ");
        string? paidInput = Console.ReadLine();
        customer.IsPaid = paidInput?.ToLower() == "да";

        customers.Add(customer);
        Console.WriteLine($"Клиент {customer.FullName} успешно добавлен!");
    }

    static void DisplayAllCustomers()
    {
        if (customers.Count == 0)
        {
            Console.WriteLine("Список клиентов пуст.");
            return;
        }

        Console.WriteLine("\n СПИСОК ВСЕХ КЛИЕНТОВ ");
        foreach (var customer in customers)
        {
            customer.DisplayCustomerInfo();
        }
    }

    static void SearchCustomerByName()
    {
        Console.Write("Введите фамилию или часть имени для поиска: ");
        string? searchTerm = Console.ReadLine()?.ToLower() ?? string.Empty;

        var foundCustomers = customers.Where(c => c.FullName.ToLower().Contains(searchTerm)).ToList();

        if (foundCustomers.Any())
        {
            Console.WriteLine($"\nНайдено клиентов: {foundCustomers.Count}");
            foreach (var customer in foundCustomers)
            {
                customer.DisplayCustomerInfo();
            }
        }
        else
        {
            Console.WriteLine("Клиенты не найдены.");
        }
    }

    static void MarkCustomerAsPaid()
    {
        Console.Write("Введите ФИО клиента для отметки об оплате: ");
        string? name = Console.ReadLine();

        var customer = customers.FirstOrDefault(c => c.FullName.Equals(name, StringComparison.OrdinalIgnoreCase));

        if (customer != null)
        {
            customer.MarkAsPaid();
        }
        else
        {
            Console.WriteLine("Клиент не найден.");
        }
    }

    static void DisplayUpcomingTours()
    {
        var upcomingTours = customers
            .Where(c => c.DepartureDate >= DateTime.Today)
            .OrderBy(c => c.DepartureDate)
            .ToList();

        if (upcomingTours.Count > 0)
        {
            Console.WriteLine("\n БЛИЖАЙШИЕ ТУРЫ ");
            foreach (var customer in upcomingTours)
            {
                Console.WriteLine($"{customer.DepartureDate:dd.MM.yyyy} - {customer.FullName} - {customer.TourDestination}");
            }
        }
        else
        {
            Console.WriteLine("Ближайшие туры не найдены.");
        }
    }

    static void CalculateTotalRevenue()
    {
        decimal totalRevenue = customers
            .Where(c => c.IsPaid)
            .Sum(c => c.CalculateTotalCost());

        decimal potentialRevenue = customers
            .Where(c => !c.IsPaid)
            .Sum(c => c.CalculateTotalCost());

        Console.WriteLine($"\n ФИНАНСОВАЯ СТАТИСТИКА ");
        Console.WriteLine($"Полученная выручка: {totalRevenue:N2} руб.");
        Console.WriteLine($"Ожидаемая выручка: {potentialRevenue:N2} руб.");
        Console.WriteLine($"Общая стоимость всех туров: {totalRevenue + potentialRevenue:N2} руб.");
    }
}

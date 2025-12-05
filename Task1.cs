using System;
using System.Collections.Generic;
using System.Linq;

namespace TouristAgency
{
    /// <summary>
    /// Класс для хранения данных о пользователе туристического агентства
    /// </summary>
    public class Tourist
    {
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string Destination { get; set; }
        public DateTime DepartureDate { get; set; }
        public int NumberOfDays { get; set; }
        public decimal PricePerDay { get; set; }

        // Конструктор
        public Tourist(string fullName, string phoneNumber, string destination, 
                      DateTime departureDate, int numberOfDays, decimal pricePerDay)
        {
            FullName = fullName;
            PhoneNumber = phoneNumber;
            Destination = destination;
            DepartureDate = departureDate;
            NumberOfDays = numberOfDays;
            PricePerDay = pricePerDay;
        }

        // Метод расчета общей стоимости тура
        public decimal CalculateTotalCost()
        {
            return NumberOfDays * PricePerDay;
        }

        // Метод вывода информации о туристе
        public void DisplayInfo()
        {
            Console.WriteLine($"ФИО: {FullName}");
            Console.WriteLine($"Телефон: {PhoneNumber}");
            Console.WriteLine($"Направление: {Destination}");
            Console.WriteLine($"Дата выезда: {DepartureDate:dd.MM.yyyy}");
            Console.WriteLine($"Количество дней: {NumberOfDays}");
            Console.WriteLine($"Цена за день: {PricePerDay:C}");
            Console.WriteLine($"Общая стоимость: {CalculateTotalCost():C}");
            Console.WriteLine(new string('-', 50));
        }
    }

    class Program
    {
        static List<Tourist> tourists = new List<Tourist>();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n=== ТУРИСТИЧЕСКОЕ АГЕНТСТВО ===");
                Console.WriteLine("1. Добавить туриста");
                Console.WriteLine("2. Показать всех туристов");
                Console.WriteLine("3. Поиск по направлению");
                Console.WriteLine("4. Поиск по телефону");
                Console.WriteLine("5. Показать общий доход агентства");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddTourist();
                        break;
                    case "2":
                        DisplayAllTourists();
                        break;
                    case "3":
                        SearchByDestination();
                        break;
                    case "4":
                        SearchByPhone();
                        break;
                    case "5":
                        ShowTotalRevenue();
                        break;
                    case "0":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Неверный выбор!");
                        break;
                }
            }
        }

        static void AddTourist()
        {
            Console.WriteLine("\n--- Добавление нового туриста ---");
            
            Console.Write("Введите ФИО: ");
            string fullName = Console.ReadLine();

            Console.Write("Введите номер телефона: ");
            string phoneNumber = Console.ReadLine();

            Console.Write("Введите направление: ");
            string destination = Console.ReadLine();

            Console.Write("Введите дату выезда (дд.мм.гггг): ");
            DateTime departureDate;
            while (!DateTime.TryParse(Console.ReadLine(), out departureDate))
            {
                Console.Write("Неверный формат! Введите дату (дд.мм.гггг): ");
            }

            Console.Write("Введите количество дней: ");
            int numberOfDays;
            while (!int.TryParse(Console.ReadLine(), out numberOfDays) || numberOfDays <= 0)
            {
                Console.Write("Неверное значение! Введите количество дней: ");
            }

            Console.Write("Введите цену за день: ");
            decimal pricePerDay;
            while (!decimal.TryParse(Console.ReadLine(), out pricePerDay) || pricePerDay <= 0)
            {
                Console.Write("Неверное значение! Введите цену за день: ");
            }

            Tourist tourist = new Tourist(fullName, phoneNumber, destination, 
                                         departureDate, numberOfDays, pricePerDay);
            tourists.Add(tourist);

            Console.WriteLine("\n✓ Турист успешно добавлен!");
            Console.WriteLine($"Общая стоимость тура: {tourist.CalculateTotalCost():C}");
        }

        static void DisplayAllTourists()
        {
            Console.WriteLine("\n--- Список всех туристов ---");
            
            if (tourists.Count == 0)
            {
                Console.WriteLine("Список пуст.");
                return;
            }

            foreach (var tourist in tourists)
            {
                tourist.DisplayInfo();
            }
        }

        static void SearchByDestination()
        {
            Console.Write("\nВведите направление для поиска: ");
            string destination = Console.ReadLine();

            var found = tourists.Where(t => t.Destination.ToLower().Contains(destination.ToLower())).ToList();

            if (found.Count == 0)
            {
                Console.WriteLine("Туристы не найдены.");
                return;
            }

            Console.WriteLine($"\nНайдено туристов: {found.Count}");
            foreach (var tourist in found)
            {
                tourist.DisplayInfo();
            }
        }

        static void SearchByPhone()
        {
            Console.Write("\nВведите номер телефона: ");
            string phone = Console.ReadLine();

            var found = tourists.FirstOrDefault(t => t.PhoneNumber.Contains(phone));

            if (found == null)
            {
                Console.WriteLine("Турист не найден.");
                return;
            }

            Console.WriteLine("\nТурист найден:");
            found.DisplayInfo();
        }

        static void ShowTotalRevenue()
        {
            if (tourists.Count == 0)
            {
                Console.WriteLine("\nНет данных для расчета.");
                return;
            }

            decimal totalRevenue = tourists.Sum(t => t.CalculateTotalCost());
            Console.WriteLine($"\n=== СТАТИСТИКА ===");
            Console.WriteLine($"Всего туристов: {tourists.Count}");
            Console.WriteLine($"Общий доход агентства: {totalRevenue:C}");
            Console.WriteLine($"Средняя стоимость тура: {totalRevenue / tourists.Count:C}");
        }
    }
}

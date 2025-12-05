using System;
using System.Collections.Generic;
using System.Linq;

namespace TaxiPark
{
    /// <summary>
    /// Класс для описания автомобиля в таксопарке
    /// </summary>
    public class TaxiCar
    {
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public int Mileage { get; set; }
        public string Status { get; set; } // "В работе" или "На ремонте"
        public string Driver { get; set; }

        // Конструктор
        public TaxiCar(string brand, string model, int year, int mileage, string driver)
        {
            Brand = brand;
            Model = model;
            Year = year;
            Mileage = mileage;
            Status = "В работе";
            Driver = driver;
        }

        // Метод вывода информации об автомобиле
        public void DisplayInfo()
        {
            Console.WriteLine($"Марка: {Brand}");
            Console.WriteLine($"Модель: {Model}");
            Console.WriteLine($"Год выпуска: {Year}");
            Console.WriteLine($"Пробег: {Mileage:N0} км");
            Console.WriteLine($"Статус: {Status}");
            Console.WriteLine($"Водитель: {Driver}");
            Console.WriteLine($"Возраст автомобиля: {DateTime.Now.Year - Year} лет");
            Console.WriteLine(new string('-', 50));
        }

        // Метод установки состояния
        public void SetStatus(string newStatus)
        {
            if (newStatus != "В работе" && newStatus != "На ремонте")
            {
                Console.WriteLine("❌ Неверный статус! Используйте: 'В работе' или 'На ремонте'");
                return;
            }

            string oldStatus = Status;
            Status = newStatus;
            
            Console.WriteLine($"✓ Статус автомобиля {Brand} {Model} изменен:");
            Console.WriteLine($"  Было: {oldStatus}");
            Console.WriteLine($"  Стало: {newStatus}");
        }

        // Метод обновления пробега
        public void UpdateMileage(int additionalKm)
        {
            if (additionalKm <= 0)
            {
                Console.WriteLine("❌ Неверное значение пробега!");
                return;
            }

            if (Status == "На ремонте")
            {
                Console.WriteLine("❌ Автомобиль на ремонте! Обновление пробега невозможно.");
                return;
            }

            int oldMileage = Mileage;
            Mileage += additionalKm;
            
            Console.WriteLine($"✓ Пробег автомобиля {Brand} {Model} обновлен:");
            Console.WriteLine($"  Было: {oldMileage:N0} км");
            Console.WriteLine($"  Добавлено: {additionalKm:N0} км");
            Console.WriteLine($"  Стало: {Mileage:N0} км");

            // Проверка на необходимость технического обслуживания
            if (Mileage % 10000 < additionalKm && Mileage >= 10000)
            {
                Console.WriteLine($"⚠️  ВНИМАНИЕ! Необходимо техническое обслуживание!");
                Console.WriteLine($"   Пробег достиг: {Mileage:N0} км");
            }
        }

        // Метод смены водителя
        public void ChangeDriver(string newDriver)
        {
            string oldDriver = Driver;
            Driver = newDriver;
            
            Console.WriteLine($"✓ Водитель автомобиля {Brand} {Model} изменен:");
            Console.WriteLine($"  Было: {oldDriver}");
            Console.WriteLine($"  Стало: {newDriver}");
        }
    }

    class Program
    {
        static List<TaxiCar> cars = new List<TaxiCar>();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            
            // Добавляем тестовые данные
            AddSampleData();
            
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n=== ТАКСОПАРК ===");
                Console.WriteLine("1. Добавить автомобиль");
                Console.WriteLine("2. Показать все автомобили");
                Console.WriteLine("3. Изменить статус автомобиля");
                Console.WriteLine("4. Обновить пробег");
                Console.WriteLine("5. Поиск по водителю");
                Console.WriteLine("6. Сменить водителя");
                Console.WriteLine("7. Показать автомобили в работе");
                Console.WriteLine("8. Показать автомобили на ремонте");
                Console.WriteLine("9. Статистика таксопарка");
                Console.WriteLine("10. Автомобили требующие ТО");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddCar();
                        break;
                    case "2":
                        DisplayAllCars();
                        break;
                    case "3":
                        ChangeCarStatus();
                        break;
                    case "4":
                        UpdateCarMileage();
                        break;
                    case "5":
                        SearchByDriver();
                        break;
                    case "6":
                        ChangeCarDriver();
                        break;
                    case "7":
                        ShowWorkingCars();
                        break;
                    case "8":
                        ShowCarsInRepair();
                        break;
                    case "9":
                        ShowStatistics();
                        break;
                    case "10":
                        ShowCarsNeedingMaintenance();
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

        static void AddSampleData()
        {
            cars.Add(new TaxiCar("Toyota", "Camry", 2020, 85000, "Иванов И.И."));
            cars.Add(new TaxiCar("Hyundai", "Solaris", 2019, 120000, "Петров П.П."));
            cars.Add(new TaxiCar("Skoda", "Octavia", 2021, 55000, "Сидоров С.С."));
            cars.Add(new TaxiCar("Volkswagen", "Polo", 2018, 150000, "Козлов К.К."));
            cars.Add(new TaxiCar("Kia", "Rio", 2022, 30000, "Новиков Н.Н."));
            
            // Один автомобиль на ремонте
            cars[3].SetStatus("На ремонте");
        }

        static void AddCar()
        {
            Console.WriteLine("\n--- Добавление нового автомобиля ---");
            
            Console.Write("Введите марку: ");
            string brand = Console.ReadLine();

            Console.Write("Введите модель: ");
            string model = Console.ReadLine();

            Console.Write("Введите год выпуска: ");
            int year;
            while (!int.TryParse(Console.ReadLine(), out year) || year < 1990 || year > DateTime.Now.Year)
            {
                Console.Write($"Неверное значение! Введите год (1990-{DateTime.Now.Year}): ");
            }

            Console.Write("Введите пробег (км): ");
            int mileage;
            while (!int.TryParse(Console.ReadLine(), out mileage) || mileage < 0)
            {
                Console.Write("Неверное значение! Введите пробег: ");
            }

            Console.Write("Введите ФИО водителя: ");
            string driver = Console.ReadLine();

            TaxiCar car = new TaxiCar(brand, model, year, mileage, driver);
            cars.Add(car);

            Console.WriteLine($"\n✓ Автомобиль {brand} {model} добавлен в таксопарк!");
        }

        static void DisplayAllCars()
        {
            Console.WriteLine("\n--- Список всех автомобилей ---");
            
            if (cars.Count == 0)
            {
                Console.WriteLine("Таксопарк пуст.");
                return;
            }

            for (int i = 0; i < cars.Count; i++)
            {
                Console.WriteLine($"\nАвтомобиль #{i + 1}:");
                cars[i].DisplayInfo();
            }

            Console.WriteLine($"\nВсего автомобилей: {cars.Count}");
        }

        static void ChangeCarStatus()
        {
            if (cars.Count == 0)
            {
                Console.WriteLine("\nТаксопарк пуст.");
                return;
            }

            Console.WriteLine("\n--- Изменение статуса автомобиля ---");
            DisplayCarsList();

            Console.Write("\nВведите номер автомобиля: ");
            int index;
            if (!int.TryParse(Console.ReadLine(), out index) || index < 1 || index > cars.Count)
            {
                Console.WriteLine("Неверный номер!");
                return;
            }

            Console.WriteLine("\n1. В работе");
            Console.WriteLine("2. На ремонте");
            Console.Write("Выберите новый статус: ");
            string choice = Console.ReadLine();

            string newStatus = choice == "1" ? "В работе" : choice == "2" ? "На ремонте" : "";
            
            if (string.IsNullOrEmpty(newStatus))
            {
                Console.WriteLine("Неверный выбор!");
                return;
            }

            cars[index - 1].SetStatus(newStatus);
        }

        static void UpdateCarMileage()
        {
            var workingCars = cars.Where(c => c.Status == "В работе").ToList();

            if (workingCars.Count == 0)
            {
                Console.WriteLine("\nНет автомобилей в работе.");
                return;
            }

            Console.WriteLine("\n--- Обновление пробега ---");
            for (int i = 0; i < workingCars.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {workingCars[i].Brand} {workingCars[i].Model} - {workingCars[i].Mileage:N0} км ({workingCars[i].Driver})");
            }

            Console.Write("\nВведите номер автомобиля: ");
            int index;
            if (!int.TryParse(Console.ReadLine(), out index) || index < 1 || index > workingCars.Count)
            {
                Console.WriteLine("Неверный номер!");
                return;
            }

            Console.Write("Введите дополнительный пробег (км): ");
            int additionalKm;
            if (!int.TryParse(Console.ReadLine(), out additionalKm))
            {
                Console.WriteLine("Неверное значение!");
                return;
            }

            workingCars[index - 1].UpdateMileage(additionalKm);
        }

        static void SearchByDriver()
        {
            Console.Write("\nВведите ФИО водителя: ");
            string driver = Console.ReadLine().ToLower();

            var found = cars.Where(c => c.Driver.ToLower().Contains(driver)).ToList();

            if (found.Count == 0)
            {
                Console.WriteLine("Автомобили не найдены.");
                return;
            }

            Console.WriteLine($"\nНайдено автомобилей: {found.Count}");
            foreach (var car in found)
            {
                car.DisplayInfo();
            }
        }

        static void ChangeCarDriver()
        {
            if (cars.Count == 0)
            {
                Console.WriteLine("\nТаксопарк пуст.");
                return;
            }

            Console.WriteLine("\n--- Смена водителя ---");
            DisplayCarsList();

            Console.Write("\nВведите номер автомобиля: ");
            int index;
            if (!int.TryParse(Console.ReadLine(), out index) || index < 1 || index > cars.Count)
            {
                Console.WriteLine("Неверный номер!");
                return;
            }

            Console.Write("Введите ФИО нового водителя: ");
            string newDriver = Console.ReadLine();

            cars[index - 1].ChangeDriver(newDriver);
        }

        static void ShowWorkingCars()
        {
            var workingCars = cars.Where(c => c.Status == "В работе").ToList();

            if (workingCars.Count == 0)
            {
                Console.WriteLine("\nНет автомобилей в работе.");
                return;
            }

            Console.WriteLine($"\n=== АВТОМОБИЛИ В РАБОТЕ ({workingCars.Count}) ===");
            foreach (var car in workingCars)
            {
                car.DisplayInfo();
            }
        }

        static void ShowCarsInRepair()
        {
            var carsInRepair = cars.Where(c => c.Status == "На ремонте").ToList();

            if (carsInRepair.Count == 0)
            {
                Console.WriteLine("\n✓ Все автомобили в работе!");
                return;
            }

            Console.WriteLine($"\n⚠️  АВТОМОБИЛИ НА РЕМОНТЕ ({carsInRepair.Count}) ⚠️");
            foreach (var car in carsInRepair)
            {
                car.DisplayInfo();
            }
        }

        static void ShowStatistics()
        {
            if (cars.Count == 0)
            {
                Console.WriteLine("\nНет данных для анализа.");
                return;
            }

            int working = cars.Count(c => c.Status == "В работе");
            int inRepair = cars.Count(c => c.Status == "На ремонте");
            int totalMileage = cars.Sum(c => c.Mileage);
            double avgMileage = cars.Average(c => c.Mileage);
            double avgAge = cars.Average(c => DateTime.Now.Year - c.Year);

            Console.WriteLine("\n=== СТАТИСТИКА ТАКСОПАРКА ===");
            Console.WriteLine($"Всего автомобилей: {cars.Count}");
            Console.WriteLine($"В работе: {working} ({(double)working / cars.Count * 100:F1}%)");
            Console.WriteLine($"На ремонте: {inRepair} ({(double)inRepair / cars.Count * 100:F1}%)");
            Console.WriteLine($"Общий пробег всех автомобилей: {totalMileage:N0} км");
            Console.WriteLine($"Средний пробег: {avgMileage:N0} км");
            Console.WriteLine($"Средний возраст автомобилей: {avgAge:F1} лет");

            // Статистика по маркам
            Console.WriteLine("\n=== ПО МАРКАМ ===");
            var brandGroups = cars.GroupBy(c => c.Brand);
            foreach (var group in brandGroups)
            {
                Console.WriteLine($"{group.Key}: {group.Count()} шт.");
            }
        }

        static void ShowCarsNeedingMaintenance()
        {
            // Автомобили с пробегом, кратным 10000 км или более 100000 км
            var needMaintenance = cars.Where(c => c.Mileage >= 100000 || c.Mileage % 10000 == 0).ToList();

            if (needMaintenance.Count == 0)
            {
                Console.WriteLine("\n✓ Все автомобили в хорошем состоянии!");
                return;
            }

            Console.WriteLine($"\n⚠️  АВТОМОБИЛИ, ТРЕБУЮЩИЕ ТО ({needMaintenance.Count}) ⚠️");
            foreach (var car in needMaintenance)
            {
                car.DisplayInfo();
            }
        }

        static void DisplayCarsList()
        {
            for (int i = 0; i < cars.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {cars[i].Brand} {cars[i].Model} ({cars[i].Year}) - {cars[i].Driver} [{cars[i].Status}]");
            }
        }
    }
}

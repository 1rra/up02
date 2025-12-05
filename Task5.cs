using System;
using System.Collections.Generic;
using System.Linq;

namespace AnimalShelter
{
    /// <summary>
    /// Класс для описания животного в приюте
    /// </summary>
    public class ShelterAnimal
    {
        public string Nickname { get; set; }
        public string AnimalType { get; set; } // кот, собака и др.
        public int Age { get; set; }
        public bool HasVaccinations { get; set; } // наличие прививок
        public DateTime ArrivalDate { get; set; }
        public string Status { get; set; } // "В приюте" или "Забрали домой"

        // Конструктор
        public ShelterAnimal(string nickname, string animalType, int age, 
                            bool hasVaccinations, DateTime arrivalDate)
        {
            Nickname = nickname;
            AnimalType = animalType;
            Age = age;
            HasVaccinations = hasVaccinations;
            ArrivalDate = arrivalDate;
            Status = "В приюте";
        }

        // Метод вывода информации о животном
        public void DisplayInfo()
        {
            Console.WriteLine($"Кличка: {Nickname}");
            Console.WriteLine($"Вид: {AnimalType}");
            Console.WriteLine($"Возраст: {Age} лет");
            Console.WriteLine($"Прививки: {(HasVaccinations ? "✓ Есть" : "✗ Нет")}");
            Console.WriteLine($"Дата поступления: {ArrivalDate:dd.MM.yyyy}");
            Console.WriteLine($"Дней в приюте: {(DateTime.Now - ArrivalDate).Days}");
            Console.WriteLine($"Статус: {Status}");
            Console.WriteLine(new string('-', 50));
        }

        // Метод изменения статуса
        public void Adopt(string newOwner)
        {
            if (Status == "Забрали домой")
            {
                Console.WriteLine($"❌ Животное \"{Nickname}\" уже забрали!");
                return;
            }

            Status = "Забрали домой";
            Console.WriteLine($"✓ Животное \"{Nickname}\" нашло новый дом!");
            Console.WriteLine($"  Новый владелец: {newOwner}");
            Console.WriteLine($"  Дней в приюте: {(DateTime.Now - ArrivalDate).Days}");
        }

        // Метод добавления прививок
        public void Vaccinate()
        {
            if (HasVaccinations)
            {
                Console.WriteLine($"❌ У животного \"{Nickname}\" уже есть прививки!");
                return;
            }

            HasVaccinations = true;
            Console.WriteLine($"✓ Животное \"{Nickname}\" привито!");
        }
    }

    class Program
    {
        static List<ShelterAnimal> animals = new List<ShelterAnimal>();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            
            // Добавляем тестовые данные
            AddSampleData();
            
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n=== ПРИЮТ ДЛЯ БЕЗДОМНЫХ ЖИВОТНЫХ ===");
                Console.WriteLine("1. Добавить животное");
                Console.WriteLine("2. Показать всех животных");
                Console.WriteLine("3. Поиск по кличке");
                Console.WriteLine("4. Фильтр: животные без прививок");
                Console.WriteLine("5. Отметить \"Забрали домой\"");
                Console.WriteLine("6. Сделать прививку");
                Console.WriteLine("7. Статистика приюта");
                Console.WriteLine("8. Животные по видам");
                Console.WriteLine("9. Самые старые животные в приюте");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddAnimal();
                        break;
                    case "2":
                        DisplayAllAnimals();
                        break;
                    case "3":
                        SearchByNickname();
                        break;
                    case "4":
                        FilterUnvaccinated();
                        break;
                    case "5":
                        AdoptAnimal();
                        break;
                    case "6":
                        VaccinateAnimal();
                        break;
                    case "7":
                        ShowStatistics();
                        break;
                    case "8":
                        ShowAnimalsByType();
                        break;
                    case "9":
                        ShowOldestAnimals();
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
            animals.Add(new ShelterAnimal("Барсик", "Кот", 3, true, new DateTime(2024, 5, 15)));
            animals.Add(new ShelterAnimal("Рекс", "Собака", 5, false, new DateTime(2024, 8, 20)));
            animals.Add(new ShelterAnimal("Мурка", "Кошка", 2, true, new DateTime(2024, 10, 1)));
            animals.Add(new ShelterAnimal("Бобик", "Собака", 4, false, new DateTime(2024, 9, 10)));
            animals.Add(new ShelterAnimal("Тузик", "Собака", 6, true, new DateTime(2024, 7, 5)));
            animals.Add(new ShelterAnimal("Васька", "Кот", 1, false, new DateTime(2024, 11, 1)));
        }

        static void AddAnimal()
        {
            Console.WriteLine("\n--- Добавление нового животного ---");
            
            Console.Write("Введите кличку: ");
            string nickname = Console.ReadLine();

            Console.Write("Введите вид животного (кот/собака/другое): ");
            string animalType = Console.ReadLine();

            Console.Write("Введите возраст: ");
            int age;
            while (!int.TryParse(Console.ReadLine(), out age) || age < 0)
            {
                Console.Write("Неверное значение! Введите возраст: ");
            }

            Console.Write("Есть ли прививки? (да/нет): ");
            bool hasVaccinations = Console.ReadLine().ToLower() == "да";

            Console.Write("Введите дату поступления (дд.мм.гггг): ");
            DateTime arrivalDate;
            while (!DateTime.TryParse(Console.ReadLine(), out arrivalDate))
            {
                Console.Write("Неверный формат! Введите дату (дд.мм.гггг): ");
            }

            ShelterAnimal animal = new ShelterAnimal(nickname, animalType, age, 
                                                     hasVaccinations, arrivalDate);
            animals.Add(animal);

            Console.WriteLine($"\n✓ Животное \"{nickname}\" добавлено в приют!");
        }

        static void DisplayAllAnimals()
        {
            Console.WriteLine("\n--- Список всех животных ---");
            
            if (animals.Count == 0)
            {
                Console.WriteLine("В приюте нет животных.");
                return;
            }

            for (int i = 0; i < animals.Count; i++)
            {
                Console.WriteLine($"\nЖивотное #{i + 1}:");
                animals[i].DisplayInfo();
            }

            Console.WriteLine($"\nВсего животных: {animals.Count}");
        }

        static void SearchByNickname()
        {
            Console.Write("\nВведите кличку для поиска: ");
            string nickname = Console.ReadLine().ToLower();

            var found = animals.Where(a => a.Nickname.ToLower().Contains(nickname)).ToList();

            if (found.Count == 0)
            {
                Console.WriteLine("Животные не найдены.");
                return;
            }

            Console.WriteLine($"\nНайдено животных: {found.Count}");
            foreach (var animal in found)
            {
                animal.DisplayInfo();
            }
        }

        static void FilterUnvaccinated()
        {
            var unvaccinated = animals.Where(a => !a.HasVaccinations && a.Status == "В приюте").ToList();

            if (unvaccinated.Count == 0)
            {
                Console.WriteLine("\n✓ Все животные в приюте привиты!");
                return;
            }

            Console.WriteLine($"\n⚠️  ЖИВОТНЫЕ БЕЗ ПРИВИВОК ({unvaccinated.Count}) ⚠️");
            foreach (var animal in unvaccinated)
            {
                animal.DisplayInfo();
            }
        }

        static void AdoptAnimal()
        {
            var availableAnimals = animals.Where(a => a.Status == "В приюте").ToList();

            if (availableAnimals.Count == 0)
            {
                Console.WriteLine("\nВ приюте нет доступных животных.");
                return;
            }

            Console.WriteLine("\n--- Животные в приюте ---");
            for (int i = 0; i < availableAnimals.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {availableAnimals[i].Nickname} ({availableAnimals[i].AnimalType})");
            }

            Console.Write("\nВведите номер животного: ");
            int index;
            if (!int.TryParse(Console.ReadLine(), out index) || index < 1 || index > availableAnimals.Count)
            {
                Console.WriteLine("Неверный номер!");
                return;
            }

            Console.Write("Введите имя нового владельца: ");
            string newOwner = Console.ReadLine();

            availableAnimals[index - 1].Adopt(newOwner);
        }

        static void VaccinateAnimal()
        {
            var unvaccinatedAnimals = animals.Where(a => !a.HasVaccinations && a.Status == "В приюте").ToList();

            if (unvaccinatedAnimals.Count == 0)
            {
                Console.WriteLine("\nВсе животные в приюте уже привиты!");
                return;
            }

            Console.WriteLine("\n--- Животные без прививок ---");
            for (int i = 0; i < unvaccinatedAnimals.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {unvaccinatedAnimals[i].Nickname} ({unvaccinatedAnimals[i].AnimalType})");
            }

            Console.Write("\nВведите номер животного: ");
            int index;
            if (!int.TryParse(Console.ReadLine(), out index) || index < 1 || index > unvaccinatedAnimals.Count)
            {
                Console.WriteLine("Неверный номер!");
                return;
            }

            unvaccinatedAnimals[index - 1].Vaccinate();
        }

        static void ShowStatistics()
        {
            if (animals.Count == 0)
            {
                Console.WriteLine("\nНет данных для анализа.");
                return;
            }

            int inShelter = animals.Count(a => a.Status == "В приюте");
            int adopted = animals.Count(a => a.Status == "Забрали домой");
            int vaccinated = animals.Count(a => a.HasVaccinations);
            int unvaccinated = animals.Count(a => !a.HasVaccinations);

            Console.WriteLine("\n=== СТАТИСТИКА ПРИЮТА ===");
            Console.WriteLine($"Всего животных в базе: {animals.Count}");
            Console.WriteLine($"В приюте: {inShelter}");
            Console.WriteLine($"Нашли дом: {adopted}");
            Console.WriteLine($"С прививками: {vaccinated}");
            Console.WriteLine($"Без прививок: {unvaccinated}");

            if (inShelter > 0)
            {
                var inShelterAnimals = animals.Where(a => a.Status == "В приюте");
                double avgDays = inShelterAnimals.Average(a => (DateTime.Now - a.ArrivalDate).Days);
                Console.WriteLine($"Среднее время в приюте: {avgDays:F0} дней");
            }
        }

        static void ShowAnimalsByType()
        {
            if (animals.Count == 0)
            {
                Console.WriteLine("\nНет данных.");
                return;
            }

            Console.WriteLine("\n=== ЖИВОТНЫЕ ПО ВИДАМ ===");
            
            var typeGroups = animals.GroupBy(a => a.AnimalType);
            
            foreach (var group in typeGroups)
            {
                int inShelter = group.Count(a => a.Status == "В приюте");
                int adopted = group.Count(a => a.Status == "Забрали домой");

                Console.WriteLine($"\n{group.Key}:");
                Console.WriteLine($"  Всего: {group.Count()}");
                Console.WriteLine($"  В приюте: {inShelter}");
                Console.WriteLine($"  Нашли дом: {adopted}");
            }
        }

        static void ShowOldestAnimals()
        {
            var inShelterAnimals = animals.Where(a => a.Status == "В приюте")
                                          .OrderBy(a => a.ArrivalDate)
                                          .Take(5)
                                          .ToList();

            if (inShelterAnimals.Count == 0)
            {
                Console.WriteLine("\nВ приюте нет животных.");
                return;
            }

            Console.WriteLine("\n=== САМЫЕ СТАРЫЕ ПОСТОЯЛЬЦЫ ПРИЮТА ===");
            
            for (int i = 0; i < inShelterAnimals.Count; i++)
            {
                Console.WriteLine($"\n#{i + 1}:");
                inShelterAnimals[i].DisplayInfo();
            }
        }
    }
}

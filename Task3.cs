using System;
using System.Collections.Generic;
using System.Linq;

namespace SportsStore
{
    /// <summary>
    /// Класс для хранения информации о покупателе спортивного магазина
    /// </summary>
    public class SportCustomer
    {
        public string FullName { get; set; }
        public int Age { get; set; }
        public string ProductType { get; set; } // кроссовки, футболка, шорты
        public string Size { get; set; } // размер одежды/обуви
        public decimal Price { get; set; }
        public string PaymentMethod { get; set; } // наличные, карта

        // Конструктор
        public SportCustomer(string fullName, int age, string productType, 
                            string size, decimal price, string paymentMethod)
        {
            FullName = fullName;
            Age = age;
            ProductType = productType;
            Size = size;
            Price = price;
            PaymentMethod = paymentMethod;
        }

        // Метод вывода информации о покупателе
        public void DisplayInfo()
        {
            Console.WriteLine($"ФИО: {FullName}");
            Console.WriteLine($"Возраст: {Age} лет");
            Console.WriteLine($"Товар: {ProductType}");
            Console.WriteLine($"Размер: {Size}");
            Console.WriteLine($"Цена: {Price:C}");
            Console.WriteLine($"Способ оплаты: {PaymentMethod}");
            Console.WriteLine(new string('-', 50));
        }
    }

    class Program
    {
        static List<SportCustomer> customers = new List<SportCustomer>();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            
            // Добавляем тестовые данные
            AddSampleData();
            
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n=== МАГАЗИН СПОРТИВНОЙ ОДЕЖДЫ ===");
                Console.WriteLine("1. Добавить покупателя");
                Console.WriteLine("2. Показать всех покупателей");
                Console.WriteLine("3. Поиск по возрасту");
                Console.WriteLine("4. Сортировка по стоимости покупки");
                Console.WriteLine("5. Статистика по способам оплаты");
                Console.WriteLine("6. Статистика по возрастным группам");
                Console.WriteLine("7. Топ-5 самых дорогих покупок");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();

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
                        ShowPaymentStatistics();
                        break;
                    case "6":
                        ShowAgeGroupStatistics();
                        break;
                    case "7":
                        ShowTop5Purchases();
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
            customers.Add(new SportCustomer("Алексеев Петр Иванович", 25, "Кроссовки Nike", "42", 3500, "Карта"));
            customers.Add(new SportCustomer("Смирнова Елена Сергеевна", 30, "Футболка Adidas", "M", 1200, "Наличные"));
            customers.Add(new SportCustomer("Козлов Дмитрий Андреевич", 18, "Шорты Puma", "L", 800, "Карта"));
            customers.Add(new SportCustomer("Новикова Ольга Викторовна", 35, "Спортивный костюм", "S", 4500, "Карта"));
            customers.Add(new SportCustomer("Морозов Игорь Петрович", 22, "Кроссовки Reebok", "44", 2800, "Наличные"));
        }

        static void AddCustomer()
        {
            Console.WriteLine("\n--- Добавление нового покупателя ---");
            
            Console.Write("Введите ФИО: ");
            string fullName = Console.ReadLine();

            Console.Write("Введите возраст: ");
            int age;
            while (!int.TryParse(Console.ReadLine(), out age) || age < 0 || age > 120)
            {
                Console.Write("Неверное значение! Введите возраст: ");
            }

            Console.Write("Введите товар (кроссовки/футболка/шорты/костюм): ");
            string productType = Console.ReadLine();

            Console.Write("Введите размер: ");
            string size = Console.ReadLine();

            Console.Write("Введите цену: ");
            decimal price;
            while (!decimal.TryParse(Console.ReadLine(), out price) || price <= 0)
            {
                Console.Write("Неверное значение! Введите цену: ");
            }

            Console.Write("Введите способ оплаты (наличные/карта): ");
            string paymentMethod = Console.ReadLine();

            SportCustomer customer = new SportCustomer(fullName, age, productType, 
                                                       size, price, paymentMethod);
            customers.Add(customer);

            Console.WriteLine("\n✓ Покупатель успешно добавлен!");
        }

        static void DisplayAllCustomers()
        {
            Console.WriteLine("\n--- Список всех покупателей ---");
            
            if (customers.Count == 0)
            {
                Console.WriteLine("Список пуст.");
                return;
            }

            for (int i = 0; i < customers.Count; i++)
            {
                Console.WriteLine($"\nПокупатель #{i + 1}:");
                customers[i].DisplayInfo();
            }

            Console.WriteLine($"\nВсего покупателей: {customers.Count}");
            Console.WriteLine($"Общая сумма продаж: {customers.Sum(c => c.Price):C}");
        }

        static void SearchByAge()
        {
            Console.Write("\nВведите возраст для поиска: ");
            int age;
            
            if (!int.TryParse(Console.ReadLine(), out age))
            {
                Console.WriteLine("Неверный формат возраста!");
                return;
            }

            var found = customers.Where(c => c.Age == age).ToList();

            if (found.Count == 0)
            {
                Console.WriteLine($"Покупателей с возрастом {age} лет не найдено.");
                return;
            }

            Console.WriteLine($"\nНайдено покупателей: {found.Count}");
            foreach (var customer in found)
            {
                customer.DisplayInfo();
            }
        }

        static void SortByPrice()
        {
            if (customers.Count == 0)
            {
                Console.WriteLine("\nСписок пуст.");
                return;
            }

            Console.WriteLine("\n1. По возрастанию цены");
            Console.WriteLine("2. По убыванию цены");
            Console.Write("Выберите тип сортировки: ");
            string choice = Console.ReadLine();

            List<SportCustomer> sorted;

            if (choice == "1")
            {
                sorted = customers.OrderBy(c => c.Price).ToList();
                Console.WriteLine("\n--- Сортировка по возрастанию цены ---");
            }
            else if (choice == "2")
            {
                sorted = customers.OrderByDescending(c => c.Price).ToList();
                Console.WriteLine("\n--- Сортировка по убыванию цены ---");
            }
            else
            {
                Console.WriteLine("Неверный выбор!");
                return;
            }

            for (int i = 0; i < sorted.Count; i++)
            {
                Console.WriteLine($"\n#{i + 1}:");
                sorted[i].DisplayInfo();
            }
        }

        static void ShowPaymentStatistics()
        {
            if (customers.Count == 0)
            {
                Console.WriteLine("\nНет данных для анализа.");
                return;
            }

            Console.WriteLine("\n=== СТАТИСТИКА ПО СПОСОБАМ ОПЛАТЫ ===");
            
            var paymentGroups = customers.GroupBy(c => c.PaymentMethod.ToLower());
            
            foreach (var group in paymentGroups)
            {
                int count = group.Count();
                decimal totalSales = group.Sum(c => c.Price);
                decimal percentage = (decimal)count / customers.Count * 100;

                Console.WriteLine($"\n{char.ToUpper(group.Key[0])}{group.Key.Substring(1)}:");
                Console.WriteLine($"  Количество покупок: {count} ({percentage:F1}%)");
                Console.WriteLine($"  Общая сумма: {totalSales:C}");
                Console.WriteLine($"  Средний чек: {totalSales / count:C}");
            }
        }

        static void ShowAgeGroupStatistics()
        {
            if (customers.Count == 0)
            {
                Console.WriteLine("\nНет данных для анализа.");
                return;
            }

            Console.WriteLine("\n=== СТАТИСТИКА ПО ВОЗРАСТНЫМ ГРУППАМ ===");
            
            var ageGroups = new Dictionary<string, List<SportCustomer>>
            {
                { "До 18 лет", customers.Where(c => c.Age < 18).ToList() },
                { "18-25 лет", customers.Where(c => c.Age >= 18 && c.Age <= 25).ToList() },
                { "26-35 лет", customers.Where(c => c.Age >= 26 && c.Age <= 35).ToList() },
                { "36-50 лет", customers.Where(c => c.Age >= 36 && c.Age <= 50).ToList() },
                { "Старше 50 лет", customers.Where(c => c.Age > 50).ToList() }
            };

            foreach (var group in ageGroups)
            {
                if (group.Value.Count > 0)
                {
                    decimal totalSales = group.Value.Sum(c => c.Price);
                    Console.WriteLine($"\n{group.Key}:");
                    Console.WriteLine($"  Количество покупателей: {group.Value.Count}");
                    Console.WriteLine($"  Общая сумма покупок: {totalSales:C}");
                    Console.WriteLine($"  Средняя покупка: {totalSales / group.Value.Count:C}");
                }
            }
        }

        static void ShowTop5Purchases()
        {
            if (customers.Count == 0)
            {
                Console.WriteLine("\nНет данных.");
                return;
            }

            Console.WriteLine("\n=== ТОП-5 САМЫХ ДОРОГИХ ПОКУПОК ===");
            
            var topCustomers = customers.OrderByDescending(c => c.Price).Take(5).ToList();
            
            for (int i = 0; i < topCustomers.Count; i++)
            {
                Console.WriteLine($"\n#{i + 1}:");
                topCustomers[i].DisplayInfo();
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;

namespace JewelryStore
{
    /// <summary>
    /// Класс для хранения данных о покупателе ювелирного магазина
    /// </summary>
    public class JewelryCustomer
    {
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string JewelryType { get; set; } // кольцо, браслет, серьги
        public string Material { get; set; } // золото, серебро, платина
        public decimal Price { get; set; }
        public int Discount { get; set; } // скидка в процентах

        // Конструктор
        public JewelryCustomer(string fullName, string phoneNumber, string jewelryType,
                              string material, decimal price, int discount = 0)
        {
            FullName = fullName;
            PhoneNumber = phoneNumber;
            JewelryType = jewelryType;
            Material = material;
            Price = price;
            Discount = discount;
        }

        // Метод расчета итоговой стоимости с учетом скидки
        public decimal CalculateFinalPrice()
        {
            return Price - (Price * Discount / 100);
        }

        // Метод вывода информации о покупателе
        public void DisplayInfo()
        {
            Console.WriteLine($"ФИО: {FullName}");
            Console.WriteLine($"Телефон: {PhoneNumber}");
            Console.WriteLine($"Тип украшения: {JewelryType}");
            Console.WriteLine($"Материал: {Material}");
            Console.WriteLine($"Цена: {Price:C}");
            Console.WriteLine($"Скидка: {Discount}%");
            Console.WriteLine($"Итоговая стоимость: {CalculateFinalPrice():C}");
            Console.WriteLine($"Экономия: {Price - CalculateFinalPrice():C}");
            Console.WriteLine(new string('-', 50));
        }
    }

    class Program
    {
        static List<JewelryCustomer> customers = new List<JewelryCustomer>();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            
            // Добавляем тестовые данные
            AddSampleData();
            
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n=== МАГАЗИН ЮВЕЛИРНЫХ УКРАШЕНИЙ ===");
                Console.WriteLine("1. Добавить покупателя");
                Console.WriteLine("2. Показать всех покупателей");
                Console.WriteLine("3. Поиск по номеру телефона");
                Console.WriteLine("4. Показать общую прибыль магазина");
                Console.WriteLine("5. Статистика по типам украшений");
                Console.WriteLine("6. Покупатели с максимальной скидкой");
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
                        SearchByPhone();
                        break;
                    case "4":
                        ShowTotalProfit();
                        break;
                    case "5":
                        ShowJewelryStatistics();
                        break;
                    case "6":
                        ShowCustomersWithMaxDiscount();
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
            customers.Add(new JewelryCustomer("Иванова Мария Петровна", "+373-69-123456", "Кольцо", "Золото", 15000, 10));
            customers.Add(new JewelryCustomer("Петров Иван Сергеевич", "+373-79-234567", "Серьги", "Серебро", 8000, 5));
            customers.Add(new JewelryCustomer("Сидорова Анна Ивановна", "+373-68-345678", "Браслет", "Платина", 25000, 15));
        }

        static void AddCustomer()
        {
            Console.WriteLine("\n--- Добавление нового покупателя ---");
            
            Console.Write("Введите ФИО: ");
            string fullName = Console.ReadLine();

            Console.Write("Введите номер телефона: ");
            string phoneNumber = Console.ReadLine();

            Console.Write("Введите тип украшения (кольцо/браслет/серьги/цепочка): ");
            string jewelryType = Console.ReadLine();

            Console.Write("Введите материал (золото/серебро/платина): ");
            string material = Console.ReadLine();

            Console.Write("Введите цену: ");
            decimal price;
            while (!decimal.TryParse(Console.ReadLine(), out price) || price <= 0)
            {
                Console.Write("Неверное значение! Введите цену: ");
            }

            Console.Write("Введите скидку (%): ");
            int discount;
            while (!int.TryParse(Console.ReadLine(), out discount) || discount < 0 || discount > 100)
            {
                Console.Write("Неверное значение! Введите скидку (0-100): ");
            }

            JewelryCustomer customer = new JewelryCustomer(fullName, phoneNumber, jewelryType, 
                                                          material, price, discount);
            customers.Add(customer);

            Console.WriteLine("\n✓ Покупатель успешно добавлен!");
            Console.WriteLine($"Итоговая стоимость: {customer.CalculateFinalPrice():C}");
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
        }

        static void SearchByPhone()
        {
            Console.Write("\nВведите номер телефона: ");
            string phone = Console.ReadLine();

            var found = customers.Where(c => c.PhoneNumber.Contains(phone)).ToList();

            if (found.Count == 0)
            {
                Console.WriteLine("Покупатели не найдены.");
                return;
            }

            Console.WriteLine($"\nНайдено покупателей: {found.Count}");
            foreach (var customer in found)
            {
                customer.DisplayInfo();
            }
        }

        static void ShowTotalProfit()
        {
            if (customers.Count == 0)
            {
                Console.WriteLine("\nНет данных для расчета.");
                return;
            }

            decimal totalProfit = customers.Sum(c => c.CalculateFinalPrice());
            decimal totalOriginalPrice = customers.Sum(c => c.Price);
            decimal totalDiscount = totalOriginalPrice - totalProfit;

            Console.WriteLine($"\n=== ПРИБЫЛЬ МАГАЗИНА ===");
            Console.WriteLine($"Всего покупателей: {customers.Count}");
            Console.WriteLine($"Общая стоимость без скидок: {totalOriginalPrice:C}");
            Console.WriteLine($"Общая сумма скидок: {totalDiscount:C}");
            Console.WriteLine($"Итоговая прибыль: {totalProfit:C}");
            Console.WriteLine($"Средний чек: {totalProfit / customers.Count:C}");
        }

        static void ShowJewelryStatistics()
        {
            if (customers.Count == 0)
            {
                Console.WriteLine("\nНет данных для анализа.");
                return;
            }

            Console.WriteLine("\n=== СТАТИСТИКА ПО ТИПАМ УКРАШЕНИЙ ===");
            
            var jewelryGroups = customers.GroupBy(c => c.JewelryType);
            
            foreach (var group in jewelryGroups)
            {
                int count = group.Count();
                decimal totalSales = group.Sum(c => c.CalculateFinalPrice());
                Console.WriteLine($"\n{group.Key}:");
                Console.WriteLine($"  Количество: {count}");
                Console.WriteLine($"  Общая сумма продаж: {totalSales:C}");
            }

            Console.WriteLine("\n=== СТАТИСТИКА ПО МАТЕРИАЛАМ ===");
            var materialGroups = customers.GroupBy(c => c.Material);
            
            foreach (var group in materialGroups)
            {
                int count = group.Count();
                decimal totalSales = group.Sum(c => c.CalculateFinalPrice());
                Console.WriteLine($"\n{group.Key}:");
                Console.WriteLine($"  Количество: {count}");
                Console.WriteLine($"  Общая сумма продаж: {totalSales:C}");
            }
        }

        static void ShowCustomersWithMaxDiscount()
        {
            if (customers.Count == 0)
            {
                Console.WriteLine("\nНет данных.");
                return;
            }

            int maxDiscount = customers.Max(c => c.Discount);
            var customersWithMaxDiscount = customers.Where(c => c.Discount == maxDiscount).ToList();

            Console.WriteLine($"\n=== ПОКУПАТЕЛИ С МАКСИМАЛЬНОЙ СКИДКОЙ ({maxDiscount}%) ===");
            
            foreach (var customer in customersWithMaxDiscount)
            {
                customer.DisplayInfo();
            }
        }
    }
}

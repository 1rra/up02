using System;
using System.Collections.Generic;
using System.Linq;

namespace BuildingStore
{
    /// <summary>
    /// Класс для описания товара строительного магазина
    /// </summary>
    public class BuildingItem
    {
        public string Name { get; set; }
        public string Category { get; set; } // инструмент, отделка, сантехника
        public decimal PricePerUnit { get; set; }
        public int Quantity { get; set; }
        public int MinimumStock { get; set; } // минимальный остаток для уведомления

        // Конструктор
        public BuildingItem(string name, string category, decimal pricePerUnit, 
                           int quantity, int minimumStock)
        {
            Name = name;
            Category = category;
            PricePerUnit = pricePerUnit;
            Quantity = quantity;
            MinimumStock = minimumStock;
        }

        // Метод вывода информации о товаре
        public void DisplayInfo()
        {
            Console.WriteLine($"Название: {Name}");
            Console.WriteLine($"Категория: {Category}");
            Console.WriteLine($"Цена за единицу: {PricePerUnit:C}");
            Console.WriteLine($"Количество на складе: {Quantity} шт.");
            Console.WriteLine($"Минимальный остаток: {MinimumStock} шт.");
            
            CheckStock();
            
            Console.WriteLine($"Общая стоимость на складе: {CalculateTotalValue():C}");
            Console.WriteLine(new string('-', 50));
        }

        // Метод уменьшения количества после покупки
        public bool Sell(int amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("❌ Неверное количество!");
                return false;
            }

            if (amount > Quantity)
            {
                Console.WriteLine($"❌ Недостаточно товара на складе! Доступно: {Quantity} шт.");
                return false;
            }

            Quantity -= amount;
            Console.WriteLine($"✓ Продано {amount} шт. товара \"{Name}\"");
            Console.WriteLine($"Сумма: {amount * PricePerUnit:C}");
            Console.WriteLine($"Остаток на складе: {Quantity} шт.");
            
            CheckStock();
            
            return true;
        }

        // Метод проверки остатков
        public void CheckStock()
        {
            if (Quantity < MinimumStock)
            {
                Console.WriteLine($"⚠️  ВНИМАНИЕ! Товар \"{Name}\" заканчивается!");
                Console.WriteLine($"   Текущий остаток: {Quantity} шт., минимум: {MinimumStock} шт.");
                Console.WriteLine($"   Необходимо заказать: {MinimumStock - Quantity + 10} шт.");
            }
        }

        // Метод добавления товара на склад
        public void AddStock(int amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("❌ Неверное количество!");
                return;
            }

            Quantity += amount;
            Console.WriteLine($"✓ Добавлено {amount} шт. товара \"{Name}\"");
            Console.WriteLine($"Новый остаток: {Quantity} шт.");
        }

        // Метод расчета общей стоимости товара на складе
        public decimal CalculateTotalValue()
        {
            return PricePerUnit * Quantity;
        }
    }

    class Program
    {
        static List<BuildingItem> items = new List<BuildingItem>();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            
            // Добавляем тестовые данные
            AddSampleData();
            
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n=== СТРОИТЕЛЬНЫЙ МАГАЗИН ===");
                Console.WriteLine("1. Добавить товар");
                Console.WriteLine("2. Показать все товары");
                Console.WriteLine("3. Продать товар");
                Console.WriteLine("4. Пополнить склад");
                Console.WriteLine("5. Поиск по названию");
                Console.WriteLine("6. Удалить товар");
                Console.WriteLine("7. Показать товары с низким остатком");
                Console.WriteLine("8. Статистика по категориям");
                Console.WriteLine("9. Общая стоимость товаров на складе");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddItem();
                        break;
                    case "2":
                        DisplayAllItems();
                        break;
                    case "3":
                        SellItem();
                        break;
                    case "4":
                        RestockItem();
                        break;
                    case "5":
                        SearchByName();
                        break;
                    case "6":
                        RemoveItem();
                        break;
                    case "7":
                        ShowLowStockItems();
                        break;
                    case "8":
                        ShowCategoryStatistics();
                        break;
                    case "9":
                        ShowTotalInventoryValue();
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
            items.Add(new BuildingItem("Дрель электрическая Bosch", "Инструмент", 2500, 15, 5));
            items.Add(new BuildingItem("Краска водоэмульсионная белая 10л", "Отделка", 450, 30, 10));
            items.Add(new BuildingItem("Смеситель для ванной", "Сантехника", 1200, 8, 3));
            items.Add(new BuildingItem("Ламинат дубовый 1уп", "Отделка", 850, 25, 8));
            items.Add(new BuildingItem("Унитаз керамический", "Сантехника", 3500, 6, 2));
            items.Add(new BuildingItem("Шуруповерт аккумуляторный", "Инструмент", 3200, 2, 3));
        }

        static void AddItem()
        {
            Console.WriteLine("\n--- Добавление нового товара ---");
            
            Console.Write("Введите название товара: ");
            string name = Console.ReadLine();

            Console.Write("Введите категорию (инструмент/отделка/сантехника): ");
            string category = Console.ReadLine();

            Console.Write("Введите цену за единицу: ");
            decimal pricePerUnit;
            while (!decimal.TryParse(Console.ReadLine(), out pricePerUnit) || pricePerUnit <= 0)
            {
                Console.Write("Неверное значение! Введите цену: ");
            }

            Console.Write("Введите количество на складе: ");
            int quantity;
            while (!int.TryParse(Console.ReadLine(), out quantity) || quantity < 0)
            {
                Console.Write("Неверное значение! Введите количество: ");
            }

            Console.Write("Введите минимальный остаток: ");
            int minimumStock;
            while (!int.TryParse(Console.ReadLine(), out minimumStock) || minimumStock < 0)
            {
                Console.Write("Неверное значение! Введите минимальный остаток: ");
            }

            BuildingItem item = new BuildingItem(name, category, pricePerUnit, quantity, minimumStock);
            items.Add(item);

            Console.WriteLine("\n✓ Товар успешно добавлен!");
            item.CheckStock();
        }

        static void DisplayAllItems()
        {
            Console.WriteLine("\n--- Каталог товаров ---");
            
            if (items.Count == 0)
            {
                Console.WriteLine("Каталог пуст.");
                return;
            }

            for (int i = 0; i < items.Count; i++)
            {
                Console.WriteLine($"\nТовар #{i + 1}:");
                items[i].DisplayInfo();
            }

            Console.WriteLine($"\nВсего товаров: {items.Count}");
        }

        static void SellItem()
        {
            if (items.Count == 0)
            {
                Console.WriteLine("\nКаталог пуст.");
                return;
            }

            Console.WriteLine("\n--- Продажа товара ---");
            DisplayItemsList();

            Console.Write("\nВведите номер товара: ");
            int index;
            if (!int.TryParse(Console.ReadLine(), out index) || index < 1 || index > items.Count)
            {
                Console.WriteLine("Неверный номер товара!");
                return;
            }

            Console.Write("Введите количество для продажи: ");
            int amount;
            if (!int.TryParse(Console.ReadLine(), out amount))
            {
                Console.WriteLine("Неверное количество!");
                return;
            }

            items[index - 1].Sell(amount);
        }

        static void RestockItem()
        {
            if (items.Count == 0)
            {
                Console.WriteLine("\nКаталог пуст.");
                return;
            }

            Console.WriteLine("\n--- Пополнение склада ---");
            DisplayItemsList();

            Console.Write("\nВведите номер товара: ");
            int index;
            if (!int.TryParse(Console.ReadLine(), out index) || index < 1 || index > items.Count)
            {
                Console.WriteLine("Неверный номер товара!");
                return;
            }

            Console.Write("Введите количество для добавления: ");
            int amount;
            if (!int.TryParse(Console.ReadLine(), out amount))
            {
                Console.WriteLine("Неверное количество!");
                return;
            }

            items[index - 1].AddStock(amount);
        }

        static void SearchByName()
        {
            Console.Write("\nВведите название товара для поиска: ");
            string searchName = Console.ReadLine().ToLower();

            var found = items.Where(i => i.Name.ToLower().Contains(searchName)).ToList();

            if (found.Count == 0)
            {
                Console.WriteLine("Товары не найдены.");
                return;
            }

            Console.WriteLine($"\nНайдено товаров: {found.Count}");
            foreach (var item in found)
            {
                item.DisplayInfo();
            }
        }

        static void RemoveItem()
        {
            if (items.Count == 0)
            {
                Console.WriteLine("\nКаталог пуст.");
                return;
            }

            Console.WriteLine("\n--- Удаление товара ---");
            DisplayItemsList();

            Console.Write("\nВведите номер товара для удаления: ");
            int index;
            if (!int.TryParse(Console.ReadLine(), out index) || index < 1 || index > items.Count)
            {
                Console.WriteLine("Неверный номер товара!");
                return;
            }

            string itemName = items[index - 1].Name;
            items.RemoveAt(index - 1);
            Console.WriteLine($"✓ Товар \"{itemName}\" удален из каталога.");
        }

        static void ShowLowStockItems()
        {
            var lowStockItems = items.Where(i => i.Quantity < i.MinimumStock).ToList();

            if (lowStockItems.Count == 0)
            {
                Console.WriteLine("\n✓ Все товары в достаточном количестве!");
                return;
            }

            Console.WriteLine($"\n⚠️  ТОВАРЫ С НИЗКИМ ОСТАТКОМ ({lowStockItems.Count}) ⚠️");
            foreach (var item in lowStockItems)
            {
                item.DisplayInfo();
            }
        }

        static void ShowCategoryStatistics()
        {
            if (items.Count == 0)
            {
                Console.WriteLine("\nНет данных для анализа.");
                return;
            }

            Console.WriteLine("\n=== СТАТИСТИКА ПО КАТЕГОРИЯМ ===");
            
            var categoryGroups = items.GroupBy(i => i.Category);
            
            foreach (var group in categoryGroups)
            {
                int count = group.Count();
                int totalQuantity = group.Sum(i => i.Quantity);
                decimal totalValue = group.Sum(i => i.CalculateTotalValue());

                Console.WriteLine($"\n{group.Key}:");
                Console.WriteLine($"  Количество позиций: {count}");
                Console.WriteLine($"  Общее количество товаров: {totalQuantity} шт.");
                Console.WriteLine($"  Общая стоимость: {totalValue:C}");
            }
        }

        static void ShowTotalInventoryValue()
        {
            if (items.Count == 0)
            {
                Console.WriteLine("\nНет данных.");
                return;
            }

            decimal totalValue = items.Sum(i => i.CalculateTotalValue());
            int totalQuantity = items.Sum(i => i.Quantity);

            Console.WriteLine("\n=== СТОИМОСТЬ ТОВАРОВ НА СКЛАДЕ ===");
            Console.WriteLine($"Всего позиций: {items.Count}");
            Console.WriteLine($"Общее количество товаров: {totalQuantity} шт.");
            Console.WriteLine($"Общая стоимость: {totalValue:C}");
        }

        static void DisplayItemsList()
        {
            for (int i = 0; i < items.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {items[i].Name} - {items[i].Quantity} шт. ({items[i].PricePerUnit:C})");
            }
        }
    }
}

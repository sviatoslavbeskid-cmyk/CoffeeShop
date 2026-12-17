using System;
using System.Text;

namespace CoffeeShop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            const int Capacity = 100;
            int[] ids = new int[Capacity];
            string[] names = new string[Capacity];
            double[] volumes = new double[Capacity];
            double[] prices = new double[Capacity];
            double[] costs = new double[Capacity];
            int[] dailySales = new int[Capacity];
            bool[] inMenu = new bool[Capacity];
            int[] categoryIds = new int[Capacity];

            int count = 0;
            int nextId = 1;
            bool running = true;

            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("Поки не зроблено.");
                        Pause();
                        break;
                    case "2":
                        AddDrink(ids, names, volumes, prices, costs, dailySales, inMenu, categoryIds, ref count, ref nextId, Capacity);
                        Pause();
                        break;
                    case "3": Console.WriteLine("Поки не зроблено."); Pause(); break;
                    case "4": Console.WriteLine("Поки не зроблено."); Pause(); break;
                    case "5": Console.WriteLine("Поки не зроблено."); Pause(); break;
                    case "6": Console.WriteLine("Поки не зроблено."); Pause(); break;
                    case "7": Console.WriteLine("Поки не зроблено."); Pause(); break;
                    case "8": Console.WriteLine("Поки не зроблено."); Pause(); break;
                    case "9": Console.WriteLine("Поки не зроблено."); Pause(); break;
                    case "0": running = false; break;
                    default: Console.WriteLine("Немає такого пункту."); Pause(); break;
                }
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("=== Кав'ярня ===");
            Console.WriteLine("1 - Показати всі записи");
            Console.WriteLine("2 - Додати запис");
            Console.WriteLine("3 - Знайти за умовою (поки не зроблено)");
            Console.WriteLine("4 - Змінити запис (поки не зроблено)");
            Console.WriteLine("5 - Видалити запис (поки не зроблено)");
            Console.WriteLine("6 - Зведена таблиця (поки не зроблено)");
            Console.WriteLine("7 - Зберегти у файл (поки не зроблено)");
            Console.WriteLine("8 - Завантажити з файлу (поки не зроблено)");
            Console.WriteLine("9 - Експорт у CSV (поки не зроблено)");
            Console.WriteLine("0 - Вихід");
            Console.Write("Ваш вибір: ");
        }

        static void AddDrink(int[] ids, string[] names, double[] volumes, double[] prices, double[] costs, int[] dailySales, bool[] inMenu, int[] categoryIds, ref int count, ref int nextId, int capacity)
        {
            if (count == capacity)
            {
                Console.WriteLine("Сховище заповнене.");
                return;
            }

            string name = ReadText("Назва напою: ", 2);
            double volume = ReadDouble("Об'єм (0.05 - 1.5 л): ", 0.05, 1.5);
            double price = ReadDouble("Ціна (10 - 1000 грн): ", 10, 1000);
            double cost = ReadDouble($"Собівартість (1 - {price} грн): ", 1, price);
            int sales = ReadInt("Кількість продажів за день (0 - 5000): ", 0, 5000);
            bool available = ReadBool("Чи є в меню (так/ні): ");
            int categoryId = ReadInt("Код категорії напою (1 - 10): ", 1, 10);

            ids[count] = nextId;
            names[count] = name;
            volumes[count] = volume;
            prices[count] = price;
            costs[count] = cost;
            dailySales[count] = sales;
            inMenu[count] = available;
            categoryIds[count] = categoryId;

            count++;
            nextId++;

            Console.WriteLine($"Додано напій №{ids[count - 1]}.");
        }

        static string ReadText(string prompt, int minLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input) && input.Trim().Length >= minLength)
                {
                    return input.Trim();
                }
                Console.WriteLine($"Помилка: текст має містити щонайменше {minLength} символи.");
            }
        }

        static bool ReadBool(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine()?.Trim().ToLower();
                if (input == "так") return true;
                if (input == "ні") return false;
                Console.WriteLine("Помилка: введіть «так» або «ні».");
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (double.TryParse(Console.ReadLine(), out double value) && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine($"Помилка: введіть число від {min} до {max}.");
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine($"Помилка: введіть ціле число від {min} до {max}.");
            }
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }
    }
}

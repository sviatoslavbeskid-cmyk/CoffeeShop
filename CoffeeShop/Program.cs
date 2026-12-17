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
                        PrintDrinks(ids, names, volumes, prices, costs, dailySales, inMenu, categoryIds, count);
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
                    case "10":
                        FillSampleData(ids, names, volumes, prices, costs, dailySales, inMenu, categoryIds, ref count, ref nextId, Capacity);
                        Pause();
                        break;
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
            Console.WriteLine("10 - Заповнити тестовими даними (6 записів)");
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

        static void FillSampleData(int[] ids, string[] names, double[] volumes, double[] prices, double[] costs, int[] dailySales, bool[] inMenu, int[] categoryIds, ref int count, ref int nextId, int capacity)
        {
            string[] sampleNames = { "Еспресо", "Капучино", "Лате", "Американо", "Флет Вайт", "Матча Лате" };
            double[] sampleVolumes = { 0.05, 0.25, 0.35, 0.20, 0.20, 0.30 };
            double[] samplePrices = { 35.0, 55.0, 65.0, 40.0, 60.0, 80.0 };
            double[] sampleCosts = { 12.0, 20.0, 24.0, 14.0, 22.0, 35.0 };
            int[] sampleSales = { 45, 72, 68, 50, 38, 25 };
            bool[] sampleInMenu = { true, true, true, true, true, false };
            int[] sampleCats = { 1, 2, 2, 1, 2, 3 };

            int added = 0;
            for (int i = 0; i < sampleNames.Length; i++)
            {
                if (count == capacity) break;

                ids[count] = nextId;
                names[count] = sampleNames[i];
                volumes[count] = sampleVolumes[i];
                prices[count] = samplePrices[i];
                costs[count] = sampleCosts[i];
                dailySales[count] = sampleSales[i];
                inMenu[count] = sampleInMenu[i];
                categoryIds[count] = sampleCats[i];

                count++;
                nextId++;
                added++;
            }

            Console.WriteLine($"Додано тестових записів: {added}.");
        }

        static double CalculateAverageMargin(double[] prices, double[] costs, int count)
        {
            if (count == 0) return 0;

            double sumMargin = 0;
            int validCount = 0;

            for (int i = 0; i < count; i++)
            {
                if (prices[i] > 0)
                {
                    sumMargin += (prices[i] - costs[i]) / prices[i] * 100.0;
                    validCount++;
                }
            }

            return validCount > 0 ? sumMargin / validCount : 0;
        }

        static int FindTopSalesIndex(int[] dailySales, int count)
        {
            if (count == 0) return -1;

            int topIdx = 0;
            for (int i = 1; i < count; i++)
            {
                if (dailySales[i] > dailySales[topIdx])
                {
                    topIdx = i;
                }
            }
            return topIdx;
        }

        static void PrintDrinks(int[] ids, string[] names, double[] volumes, double[] prices, double[] costs, int[] dailySales, bool[] inMenu, int[] categoryIds, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            Console.WriteLine($"{"№",4} {"Назва",-16} {"Об'єм",6} {"Ціна",7} {"Собів.",7} {"Маржа%",7} {"Прод.",6} {"В меню",7} {"Кат.",5}");
            for (int i = 0; i < count; i++)
            {
                string status = inMenu[i] ? "так" : "ні";
                double margin = prices[i] > 0 ? (prices[i] - costs[i]) / prices[i] * 100.0 : 0;
                Console.WriteLine($"{ids[i],4} {names[i],-16} {volumes[i],6:F2} {prices[i],7:F2} {costs[i],7:F2} {margin,7:F1} {dailySales[i],6} {status,7} {categoryIds[i],5}");
            }

            double avgMargin = CalculateAverageMargin(prices, costs, count);
            int topIdx = FindTopSalesIndex(dailySales, count);

            Console.WriteLine($"\nЗаписів: {count}. Середня маржинальність: {avgMargin:F1}%.");
            if (topIdx >= 0)
            {
                Console.WriteLine($"Топ продажів: {names[topIdx]} ({dailySales[topIdx]} порц./день).");
            }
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
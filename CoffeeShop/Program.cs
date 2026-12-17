using System;
using System.Text;

namespace CoffeeShop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            bool running = true;

            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": ShowAbout(); Pause(); break;
                    case "2": HandlePriceTabulation(); Pause(); break;
                    case "3": HandleSalesTable(); Pause(); break;
                    case "0": running = false; break;
                    default: Console.WriteLine("Немає такого пункту."); Pause(); break;
                }
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("=== Кав'ярня ===");
            Console.WriteLine("1 - Довідка про тему");
            Console.WriteLine("2 - Табулювання цін");
            Console.WriteLine("3 - Таблиця продажів");
            Console.WriteLine("0 - Вихід");
            Console.Write("Ваш вибір: ");
        }

        static void ShowAbout()
        {
            Console.WriteLine("Тема №30: Кав'ярня");
            Console.WriteLine("Головна сутність: Напій у меню (8 полів). Довідник: Категорія напою.");
            Console.WriteLine("Поля: int код, string назва, double об'єм, double ціна, double собівартість, int продажі, bool в меню, int код категорії.");
        }

        static double CalculateDrinkPrice(double volume)
        {
            return 15.0 + volume * 120.0;
        }

        static void PrintPriceTable(double from, double to, double step)
        {
            Console.WriteLine($"\n{"Об'єм (л)",10} {"Ціна (грн)",12}");
            for (double v = from; v <= to + 1e-9; v += step)
            {
                double price = CalculateDrinkPrice(v);
                Console.WriteLine($"{v,10:F2} {price,12:F2}");
            }
        }

        static void HandlePriceTabulation()
        {
            PrintPriceTable(0.10, 0.50, 0.05);
        }

        static void HandleSalesTable()
        {
            Console.Write("Рядків (категорій): ");
            if (!int.TryParse(Console.ReadLine(), out int rows) || rows <= 0)
            {
                Console.WriteLine("Помилка вводу.");
                return;
            }

            Console.Write("Стовпців (днів): ");
            if (!int.TryParse(Console.ReadLine(), out int cols) || cols <= 0)
            {
                Console.WriteLine("Помилка вводу.");
                return;
            }

            int[] colSums = new int[cols];
            int total = 0;

            Console.Write($"\n{"Кат.",-8}");
            for (int c = 1; c <= cols; c++)
                Console.Write($"{"День " + c,8}");
            Console.WriteLine($"{"Разом",8}");

            for (int r = 1; r <= rows; r++)
            {
                Console.Write($"{"Кат." + r,-8}");
                int rowSum = 0;
                for (int c = 1; c <= cols; c++)
                {
                    int val = (r * 5 + c * 3) % 20 + 5;
                    rowSum += val;
                    colSums[c - 1] += val;
                    Console.Write($"{val,8}");
                }
                total += rowSum;
                Console.WriteLine($"{rowSum,8}");
            }

            Console.Write($"{"Разом",-8}");
            for (int c = 0; c < cols; c++)
                Console.Write($"{colSums[c],8}");
            Console.WriteLine($"{total,8}");
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }
    }
}

using System;
using System.Text;

namespace CoffeeShop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            const int Capacity = 100;
            double[] prices = new double[Capacity];
            int count = 0;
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
                    case "4":
                        double price = ReadDouble("Введіть ціну напою (10 - 500 грн): ", 10, 500);
                        AddPrice(prices, ref count, price, Capacity);
                        Console.WriteLine($"Поточна кількість записів у Main: {count}");
                        Pause();
                        break;
                    case "5":
                        PrintPrices(prices, count);
                        Pause();
                        break;
                    case "6":
                        int number = ReadInt("Введіть номер запису для видалення: ", 0, Capacity);
                        RemoveAt(prices, ref count, number - 1);
                        Pause();
                        break;
                    case "7":
                        if (count == 0)
                            Console.WriteLine("Набір порожній, статистику порахувати неможливо.");
                        else
                        {
                            FindMaxPrice(prices, count, out double maxPrice, out int maxNumber);
                            Console.WriteLine($"Найдорожчий напій: №{maxNumber} — {maxPrice:F2} грн");
                        }
                        Pause();
                        break;
                    case "8":
                        RunTypeExperiment();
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
            Console.WriteLine("1 - Довідка про тему");
            Console.WriteLine("2 - Табулювання цін");
            Console.WriteLine("3 - Таблиця продажів");
            Console.WriteLine("4 - Додати ціну напою");
            Console.WriteLine("5 - Показати всі ціни");
            Console.WriteLine("6 - Видалити ціну за номером");
            Console.WriteLine("7 - Показати статистику (максимум)");
            Console.WriteLine("8 - Дослід: значимий та посилальний типи");
            Console.WriteLine("0 - Вихід");
            Console.Write("Ваш вибір: ");
        }

        static void ShowAbout()
        {
            Console.WriteLine("Тема №30: Кав'ярня");
            Console.WriteLine("Головна сутність: Напій у меню (8 полів). Довідник: Категорія напою.");
            Console.WriteLine("Поля: int код, string назва, double об'єм, double ціна, double собівартість, int продажі, bool в меню, int код категорії.");
        }

        static void AddPrice(double[] values, ref int count, double newValue, int capacity)
        {
            if (count == capacity)
            {
                Console.WriteLine("Сховище заповнене.");
                return;
            }
            values[count] = newValue;
            count++;
        }

        static void RemoveAt(double[] values, ref int count, int index)
        {
            if (index < 0 || index >= count)
            {
                Console.WriteLine("Помилка: запису з таким номером не існує.");
                return;
            }

            for (int i = index; i < count - 1; i++)
            {
                values[i] = values[i + 1];
            }
            count--;
            Console.WriteLine("Запис успішно видалено.");
        }

        static void PrintPrices(double[] values, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Список цін порожній.");
                return;
            }
            Console.WriteLine($"{"№",4} {"Ціна (грн)",12}");
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{i + 1,4} {values[i],12:F2}");
            }
        }

        static void FindMaxPrice(double[] values, int count, out double maxVal, out int maxNum)
        {
            maxVal = values[0];
            maxNum = 1;
            for (int i = 1; i < count; i++)
            {
                if (values[i] > maxVal)
                {
                    maxVal = values[i];
                    maxNum = i + 1;
                }
            }
        }

        static void TryModifyInt(int number)
        {
            number = 999;
        }

        static void ModifyArrayElement(int[] numbers)
        {
            numbers[0] = 999;
        }

        static void RunTypeExperiment()
        {
            int x = 50;
            int[] arr = { 50, 70, 90 };

            Console.WriteLine($"До виклику: x = {x}, arr[0] = {arr[0]}");
            TryModifyInt(x);
            ModifyArrayElement(arr);
            Console.WriteLine($"Після виклику: x = {x}, arr[0] = {arr[0]}");
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (!double.TryParse(Console.ReadLine(), out double value))
                {
                    Console.WriteLine("Помилка: введіть число.");
                    continue;
                }
                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: значення має бути від {min} до {max}.");
                    continue;
                }
                return value;
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (!int.TryParse(Console.ReadLine(), out int value))
                {
                    Console.WriteLine("Помилка: введіть ціле число.");
                    continue;
                }
                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: значення має бути від {min} до {max}.");
                    continue;
                }
                return value;
            }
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
            double from = ReadDouble("Початковий об'єм (0.05 - 1.0 л): ", 0.05, 1.0);
            double to = ReadDouble($"Кінцевий об'єм ({from} - 2.0 л): ", from, 2.0);
            double step = ReadDouble("Крок (0.01 - 0.5 л): ", 0.01, 0.5);
            PrintPriceTable(from, to, step);
        }

        static void PrintSalesTable(int rows, int cols)
        {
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

        static void HandleSalesTable()
        {
            int rows = ReadInt("Рядків (категорій, 1 - 20): ", 1, 20);
            int cols = ReadInt("Стовпців (днів, 1 - 14): ", 1, 14);
            PrintSalesTable(rows, cols);
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }
    }
}

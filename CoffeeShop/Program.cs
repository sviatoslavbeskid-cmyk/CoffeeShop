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

            int count = 0, nextId = 1;
            bool running = true;

            while (running)
            {
                Console.WriteLine("=== Кав'ярня ===\n1-Показати | 2-Додати | 3-Пошук | 4-Змінити | 5-Видалити | 6-Підсумки | 7-Тест-дані | 0-Вихід");
                Console.Write("Вибір: ");
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": PrintDrinks(ids, names, volumes, prices, costs, dailySales, inMenu, categoryIds, count); Pause(); break;
                    case "2": AddDrink(ids, names, volumes, prices, costs, dailySales, inMenu, categoryIds, ref count, ref nextId, Capacity); Pause(); break;
                    case "3": SearchDrinks(ids, names, volumes, prices, costs, dailySales, inMenu, categoryIds, count); Pause(); break;
                    case "4": EditDrink(ids, names, volumes, prices, costs, dailySales, inMenu, categoryIds, count); Pause(); break;
                    case "5": DeleteDrink(ids, names, volumes, prices, costs, dailySales, inMenu, categoryIds, ref count); Pause(); break;
                    case "6": ShowSummary(ids, names, prices, costs, dailySales, count); Pause(); break;
                    case "7": FillSampleData(ids, names, volumes, prices, costs, dailySales, inMenu, categoryIds, ref count, ref nextId, Capacity); Pause(); break;
                    case "0": running = false; break;
                    default: Console.WriteLine("Немає такого пункту."); Pause(); break;
                }
            }
        }

        static void CalculateSummary(int[] ids, double[] pr, double[] cost, int[] sales, int count,
            out double avgMargin, out int topIdx, out double maxPr, out int maxId, out double minPr, out int minId, out double avgPr)
        {
            double sumMargin = 0, sumPr = 0;
            maxPr = minPr = pr[0];
            maxId = minId = ids[0];
            topIdx = 0;

            for (int i = 0; i < count; i++)
            {
                if (pr[i] > 0) sumMargin += (pr[i] - cost[i]) / pr[i] * 100.0;
                sumPr += pr[i];
                if (pr[i] > maxPr) { maxPr = pr[i]; maxId = ids[i]; }
                if (pr[i] < minPr) { minPr = pr[i]; minId = ids[i]; }
                if (sales[i] > sales[topIdx]) topIdx = i;
            }
            avgMargin = sumMargin / count;
            avgPr = sumPr / count;
        }

        static void ShowSummary(int[] ids, string[] names, double[] pr, double[] cost, int[] sales, int count)
        {
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }

            CalculateSummary(ids, pr, cost, sales, count, out double avgM, out int topIdx, out double maxP, out int maxId, out double minP, out int minId, out double avgP);
            Console.WriteLine($"Записів: {count} | Середня маржа: {avgM:F1}% | Топ продажів: {names[topIdx]} ({sales[topIdx]} шт.)");
            Console.WriteLine($"Макс. ціна: {maxP:F2} грн (№{maxId}) | Мін. ціна: {minP:F2} грн (№{minId}) | Середня ціна: {avgP:F2} грн");
        }

        static int FindIndexById(int[] ids, int count, int id)
        {
            for (int i = 0; i < count; i++)
                if (ids[i] == id) return i;
            return -1;
        }

        static void EditDrink(int[] ids, string[] names, double[] vol, double[] pr, double[] cost, int[] sales, bool[] menu, int[] cat, int count)
        {
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            int id = ReadInt("Номер запису: ", 1, int.MaxValue);
            int idx = FindIndexById(ids, count, id);
            if (idx == -1) { Console.WriteLine("Запис не знайдено."); return; }

            Console.WriteLine("Порожній Enter — без змін:");
            Console.Write($"Назва [{names[idx]}]: ");
            string s = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(s) && s.Length >= 2) names[idx] = s;

            Console.Write($"Об'єм [{vol[idx]:F2}]: ");
            if (double.TryParse(Console.ReadLine(), out double nv) && nv >= 0.05 && nv <= 1.5) vol[idx] = nv;

            Console.Write($"Ціна [{pr[idx]:F2}]: ");
            if (double.TryParse(Console.ReadLine(), out double np) && np >= 10 && np <= 1000) pr[idx] = np;

            Console.Write($"Собівартість [{cost[idx]:F2}]: ");
            if (double.TryParse(Console.ReadLine(), out double nc) && nc >= 1 && nc <= pr[idx]) cost[idx] = nc;

            Console.Write($"Продажі [{sales[idx]}]: ");
            if (int.TryParse(Console.ReadLine(), out int ns) && ns >= 0 && ns <= 5000) sales[idx] = ns;

            Console.Write($"В меню [{(menu[idx] ? "так" : "ні")}]: ");
            string m = Console.ReadLine()?.Trim().ToLower();
            if (m == "так") menu[idx] = true; else if (m == "ні") menu[idx] = false;

            Console.Write($"Категорія [{cat[idx]}]: ");
            if (int.TryParse(Console.ReadLine(), out int ncat) && ncat >= 1 && ncat <= 10) cat[idx] = ncat;

            Console.WriteLine("Оновлено.");
        }

        static void DeleteDrink(int[] ids, string[] names, double[] vol, double[] pr, double[] cost, int[] sales, bool[] menu, int[] cat, ref int count)
        {
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            int id = ReadInt("Номер для видалення: ", 1, int.MaxValue);
            int idx = FindIndexById(ids, count, id);
            if (idx == -1) { Console.WriteLine("Запис не знайдено."); return; }

            Console.Write($"Видалити №{id} ({names[idx]})? (так/ні): ");
            if (Console.ReadLine()?.Trim().ToLower() != "так") { Console.WriteLine("Скасовано."); return; }

            for (int i = idx; i < count - 1; i++)
            {
                ids[i] = ids[i + 1]; names[i] = names[i + 1]; vol[i] = vol[i + 1];
                pr[i] = pr[i + 1]; cost[i] = cost[i + 1]; sales[i] = sales[i + 1];
                menu[i] = menu[i + 1]; cat[i] = cat[i + 1];
            }
            count--;
            Console.WriteLine($"Видалено. Залишилось: {count}.");
        }

        static void PrintRow(int i, int[] ids, string[] names, double[] vol, double[] pr, double[] cost, int[] sales, bool[] menu, int[] cat, bool header)
        {
            if (header) Console.WriteLine($"{"№",3} {"Назва",-15} {"Об'єм",6} {"Ціна",7} {"Собів.",7} {"Прод.",6} {"Меню",5} {"Кат",4}");
            Console.WriteLine($"{ids[i],3} {names[i],-15} {vol[i],6:F2} {pr[i],7:F2} {cost[i],7:F2} {sales[i],6} {(menu[i] ? "так" : "ні"),5} {cat[i],4}");
        }

        static void SearchDrinks(int[] ids, string[] names, double[] vol, double[] pr, double[] cost, int[] sales, bool[] menu, int[] cat, int count)
        {
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }

            Console.Write("Пошук: 1 - за назвою, 2 - за ціною: ");
            string mode = Console.ReadLine();
            int found = 0;

            if (mode == "1")
            {
                string q = ReadText("Частина назви: ", 1);
                for (int i = 0; i < count; i++)
                    if (names[i].Contains(q)) PrintRow(i, ids, names, vol, pr, cost, sales, menu, cat, found++ == 0);
            }
            else if (mode == "2")
            {
                double from = ReadDouble("Від: ", 0, 10000), to = ReadDouble("До: ", 0, 10000);
                if (from > to) { Console.WriteLine("Помилка: нижня межа більша за верхню."); return; }
                for (int i = 0; i < count; i++)
                    if (pr[i] >= from && pr[i] <= to) PrintRow(i, ids, names, vol, pr, cost, sales, menu, cat, found++ == 0);
            }
            else { Console.WriteLine("Невірний режим."); return; }

            Console.WriteLine(found == 0 ? "Нічого не знайдено." : $"\nЗнайдено: {found}.");
        }

        static void AddDrink(int[] ids, string[] names, double[] vol, double[] pr, double[] cost, int[] sales, bool[] menu, int[] cat, ref int count, ref int nextId, int cap)
        {
            if (count == cap) { Console.WriteLine("Сховище заповнене."); return; }

            names[count] = ReadText("Назва: ", 2);
            vol[count] = ReadDouble("Об'єм (0.05-1.5): ", 0.05, 1.5);
            pr[count] = ReadDouble("Ціна (10-1000): ", 10, 1000);
            cost[count] = ReadDouble($"Собівартість (1-{pr[count]}): ", 1, pr[count]);
            sales[count] = ReadInt("Продажі (0-5000): ", 0, 5000);
            menu[count] = ReadBool("В меню (так/ні): ");
            cat[count] = ReadInt("Категорія (1-10): ", 1, 10);
            ids[count] = nextId++;
            count++;

            Console.WriteLine($"Додано №{ids[count - 1]}.");
        }

        static void FillSampleData(int[] ids, string[] names, double[] vol, double[] pr, double[] cost, int[] sales, bool[] menu, int[] cat, ref int count, ref int nextId, int cap)
        {
            string[] n = { "Еспресо", "Капучино", "Лате", "Американо", "Флет Вайт", "Матча Лате" };
            double[] v = { 0.05, 0.25, 0.35, 0.20, 0.20, 0.30 };
            double[] p = { 35, 55, 65, 40, 60, 80 }; double[] c = { 12, 20, 24, 14, 22, 35 };
            int[] s = { 45, 72, 68, 50, 38, 25 };
            bool[] m = { true, true, true, true, true, false };
            int[] ct = { 1, 2, 2, 1, 2, 3 };
            for (int i = 0; i < n.Length && count < cap; i++, count++, nextId++)
            {
                ids[count] = nextId; names[count] = n[i]; vol[count] = v[i];
                pr[count] = p[i]; cost[count] = c[i]; sales[count] = s[i];
                menu[count] = m[i]; cat[count] = ct[i];
            }
            Console.WriteLine("Тестові дані додано.");
        }
        static void PrintDrinks(int[] ids, string[] names, double[] vol, double[] pr, double[] cost, int[] sales, bool[] menu, int[] cat, int count)
        {
            if (count == 0) { Console.WriteLine("Записів немає."); return; }
            for (int i = 0; i < count; i++) PrintRow(i, ids, names, vol, pr, cost, sales, menu, cat, i == 0);
            Console.WriteLine($"\nУсього записів: {count}.");
        }
        static string ReadText(string prompt, int min)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(s) && s.Length >= min) return s;
                Console.WriteLine($"Мінімум {min} симв.");
            }
        }
        static bool ReadBool(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Console.ReadLine()?.Trim().ToLower();
                if (s == "так") return true;
                if (s == "ні") return false;
                Console.WriteLine("Введіть так або ні.");
            }
        }
        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (double.TryParse(Console.ReadLine(), out double val) && val >= min && val <= max) return val;
                Console.WriteLine($"Число від {min} до {max}.");
            }
        }
        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int val) && val >= min && val <= max) return val;
                Console.WriteLine($"Ціле від {min} до {max}.");
            }
        }
        static void Pause() { Console.WriteLine("\nНатисніть клавішу..."); Console.ReadKey(true); Console.Clear(); }
    }
}
using System;
using System.Globalization;
using System.Text;

namespace CoffeeShop
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Console.InputEncoding = Encoding.UTF8;
            const int Cap = 100, CatCap = 20, UserCap = 30;
            int[] ids = new int[Cap], sales = new int[Cap], cat = new int[Cap], cIds = new int[CatCap], uIds = new int[UserCap], uHashes = new int[UserCap];
            string[] names = new string[Cap], cNames = new string[CatCap], uLogins = new string[UserCap], uFullNames = new string[UserCap], uRoles = new string[UserCap];
            double[] vol = new double[Cap], pr = new double[Cap], cost = new double[Cap];
            bool[] menu = new bool[Cap], cAct = new bool[CatCap], uAct = new bool[UserCap];
            int count = 0, nextId = 1, cCount = 0, nextCId = 1, uCount = 0, nextUId = 1;

            EnsureDefaultAdmin(uIds, uLogins, uHashes, uFullNames, uRoles, uAct, ref uCount, ref nextUId);

            while (true)
            {
                int cur = -1;
                while (cur == -1)
                {
                    Console.Write("\n=== Кав'ярня: Авторизація ===\n1-Увійти | 2-Реєстрація | 3-Дослід кодів | 0-Вихід\nВибір: ");
                    string auth = Console.ReadLine();
                    if (auth == "0") return;
                    if (auth == "1") cur = LoginUser(uLogins, uHashes, uAct, uCount);
                    else if (auth == "2") RegisterUser(uIds, uLogins, uHashes, uFullNames, uRoles, uAct, ref uCount, ref nextUId, UserCap);
                    else if (auth == "3") RunEncodingExperiment();
                }

                Console.WriteLine($"\nВітаємо, {uFullNames[cur]} ({uRoles[cur]})!");
                while (cur != -1)
                {
                    string role = uRoles[cur];
                    if (role == "адміністратор")
                        Console.Write("\n=== Меню (Адміністратор) ===\n1-Список | 2-Додати | 3-Пошук | 4-Змінити | 5-Видалити | 6-Зведена | 7-Довідник | 8-Тест | 9-Дослід кодів | 10-Змінити пароль | 0-Вихід з акаунта\nВибір: ");
                    else
                        Console.Write("\n=== Меню (Користувач) ===\n1-Список | 3-Пошук | 6-Зведена | 9-Дослід кодів | 10-Змінити пароль | 0-Вихід з акаунта\nВибір: ");

                    string ch = Console.ReadLine();
                    if (ch == "0") { cur = -1; break; }
                    switch (ch)
                    {
                        case "1": PrintDrinks(ids, names, vol, pr, cost, sales, menu, cat, count, cIds, cNames, cCount); break;
                        case "2": AddDrink(role, ids, names, vol, pr, cost, sales, menu, cat, ref count, ref nextId, Cap, cIds, cNames, cAct, cCount); break;
                        case "3": SearchDrinks(ids, names, vol, pr, cost, sales, menu, cat, count, cIds, cNames, cCount); break;
                        case "4": EditDrink(role, ids, names, pr, sales, menu, cat, count, cIds, cNames, cAct, cCount); break;
                        case "5": DeleteDrink(role, ids, names, vol, pr, cost, sales, menu, cat, ref count); break;
                        case "6": ShowPivot(cat, menu, sales, count, cIds, cNames, cCount); break;
                        case "7": ManageCats(role, cIds, cNames, cAct, ref cCount, ref nextCId, CatCap); break;
                        case "8": FillSample(role, ids, names, vol, pr, cost, sales, menu, cat, ref count, ref nextId, Cap, cIds, cNames, cAct, ref cCount, ref nextCId, CatCap); break;
                        case "9": RunEncodingExperiment(); break;
                        case "10": ChangePassword(cur, uHashes); break;
                        default: Console.WriteLine("Немає такого пункту."); break;
                    }
                }
            }
        }

        static bool RequireAdmin(string role)
        {
            if (role == "адміністратор") return true;
            Console.WriteLine("Доступ заборонено: потрібні права адміністратора.");
            return false;
        }

        static void EnsureDefaultAdmin(int[] uIds, string[] logins, int[] hashes, string[] fullNames, string[] roles, bool[] act, ref int uCount, ref int nextUId)
        {
            if (uCount > 0) return;
            uIds[0] = nextUId++; logins[0] = "admin"; hashes[0] = PasswordHash("admin");
            fullNames[0] = "Адміністратор Системи"; roles[0] = "адміністратор"; act[0] = true;
            uCount = 1;
        }

        static bool RegisterUser(int[] uIds, string[] logins, int[] hashes, string[] fullNames, string[] roles, bool[] act, ref int uCount, ref int nextUId, int cap)
        {
            if (uCount == cap) { Console.WriteLine("Ліміт користувачів вичерпано."); return false; }
            string login = ReadLogin("Логін (3-20 латинських літер/цифр): ", 3, 20);
            for (int i = 0; i < uCount; i++)
                if (string.Equals(logins[i], login, StringComparison.OrdinalIgnoreCase)) { Console.WriteLine("Такий логін уже зайнятий."); return false; }

            string pass = ReadPassword("Пароль (мін. 4 символи): ");
            if (pass.Length < 4) { Console.WriteLine("Пароль закороткий."); return false; }

            string fullName = ReadName("Прізвище та ім'я: ", 40);
            uIds[uCount] = nextUId++; logins[uCount] = login; hashes[uCount] = PasswordHash(pass);
            fullNames[uCount] = fullName; roles[uCount] = "користувач"; act[uCount] = true;
            uCount++;
            Console.WriteLine($"Користувача {login} зареєстровано.");
            return true;
        }

        static int LoginUser(string[] logins, int[] hashes, bool[] act, int uCount)
        {
            string login = Normalize(ReadRaw("Логін: "));
            string pass = ReadPassword("Пароль: ");
            int hash = PasswordHash(pass);

            for (int i = 0; i < uCount; i++)
                if (string.Equals(logins[i], login, StringComparison.OrdinalIgnoreCase) && hashes[i] == hash && act[i])
                    return i;

            Console.WriteLine("Неправильний логін або пароль.");
            return -1;
        }

        static void ChangePassword(int cur, int[] hashes)
        {
            string oldPass = ReadPassword("Поточний пароль: ");
            if (PasswordHash(oldPass) != hashes[cur]) { Console.WriteLine("Неправильний поточний пароль."); return; }

            string newPass1 = ReadPassword("Новий пароль (мін. 4 символи): ");
            if (newPass1.Length < 4) { Console.WriteLine("Пароль закороткий."); return; }

            string newPass2 = ReadPassword("Повторіть новий пароль: ");
            if (newPass1 != newPass2) { Console.WriteLine("Нові паролі не збігаються."); return; }

            hashes[cur] = PasswordHash(newPass1);
            Console.WriteLine("Пароль успішно змінено.");
        }

        static string ReadLogin(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Normalize(Console.ReadLine());
                bool ok = s.Length >= min && s.Length <= max;
                for (int i = 0; ok && i < s.Length; i++)
                    if (!((s[i] >= 'a' && s[i] <= 'z') || (s[i] >= 'A' && s[i] <= 'Z') || char.IsDigit(s[i]) || s[i] == '_')) ok = false;
                if (ok) return s;
                Console.WriteLine($"Від {min} до {max} символів (латиниця, цифри, _).");
            }
        }

        static string ReadRaw(string p) { Console.Write(p); return Console.ReadLine() ?? ""; }

        static void RunEncodingExperiment()
        {
            string text = ReadRaw("Введіть рядок для аналізу: ");
            Console.WriteLine($"{"Символ",-10} {"Код (Unicode)",15} {"Байт у UTF-8",14}");
            TextElementEnumerator e = StringInfo.GetTextElementEnumerator(text);
            while (e.MoveNext())
            {
                string elem = e.GetTextElement();
                Console.WriteLine($"{elem,-10} {char.ConvertToUtf32(elem, 0),15} {Encoding.UTF8.GetByteCount(elem),14}");
            }
            Console.WriteLine($"Усього: символів (char) = {text.Length}, байтів у UTF-8 = {Encoding.UTF8.GetByteCount(text)}.");
        }

        static int PasswordHash(string password)
        {
            int hash = 7;
            for (int i = 0; i < password.Length; i++) hash = hash * 31 + (int)password[i];
            return hash;
        }

        static string ReadPassword(string prompt)
        {
            Console.Write(prompt);
            string password = "";
            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter) { Console.WriteLine(); return password; }
                if (key.Key == ConsoleKey.Backspace)
                {
                    if (password.Length > 0) { password = password.Substring(0, password.Length - 1); Console.Write("\b \b"); }
                    continue;
                }
                if (!char.IsControl(key.KeyChar)) { password += key.KeyChar; Console.Write("*"); }
            }
        }

        static string Normalize(string s)
        {
            if (s == null) return "";
            s = s.Trim();
            while (s.Contains("  ")) s = s.Replace("  ", " ");
            return s;
        }

        static string Fit(string val, int width) => (val ?? "").Length <= width ? (val ?? "").PadRight(width) : val.Substring(0, width - 1) + "…";

        static bool LooksLikeName(string s)
        {
            int letters = 0;
            for (int i = 0; i < s.Length; i++)
            {
                if (char.IsLetter(s[i])) letters++;
                else if (s[i] != ' ' && s[i] != '-' && s[i] != '\'') return false;
            }
            return letters >= 2;
        }

        static string ReadName(string p, int max)
        {
            while (true)
            {
                Console.Write(p);
                string s = Normalize(Console.ReadLine());
                if (s.Length <= max && LooksLikeName(s)) return s;
                Console.WriteLine($"Лише літери, пробіл, дефіс, апостроф (мін. 2 літери, макс. {max}).");
            }
        }
        static bool MatchText(string text, string query, bool startsOnly) =>
        startsOnly ? text.StartsWith(query, StringComparison.OrdinalIgnoreCase) : text.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        static int[,] BuildGrid(int[] cat, bool[] menu, int[] sales, int count, int[] cIds, int cCount, bool sumSales)
        {
            int[,] grid = new int[cCount, 2];
            for (int k = 0; k < count; k++)
            {
                int r = CatIdx(cat[k], cIds, cCount), c = menu[k] ? 0 : 1;
                if (r >= 0) grid[r, c] += sumSales ? sales[k] : 1;
            }
            return grid;
        }
        static void ShowPivot(int[] cat, bool[] menu, int[] sales, int count, int[] cIds, string[] cNames, int cCount)
        {
            if (cCount == 0 || count == 0) { Console.WriteLine("Недостатньо даних."); return; }
            Console.Write("Режим (1-кількість, 2-сума продажів): ");
            int[,] grid = BuildGrid(cat, menu, sales, count, cIds, cCount, Normalize(Console.ReadLine()) == "2");
            int rows = grid.GetLength(0), cols = grid.GetLength(1), rowGrand = 0, colGrand = 0;
            int[] colSums = new int[cols];
            Console.WriteLine($"\n{Fit("Категорія", 16)} {"В меню",8} {"Не в меню",10} {"Разом",8}");
            for (int i = 0; i < rows; i++)
            {
                Console.Write(Fit(cNames[i], 16));
                int rSum = 0;
                for (int j = 0; j < cols; j++) { Console.Write($"{grid[i, j],9}"); rSum += grid[i, j]; colSums[j] += grid[i, j]; }
                rowGrand += rSum; Console.WriteLine($"{rSum,8}");
            }
            Console.Write(Fit("Разом", 16));
            for (int j = 0; j < cols; j++) { Console.Write($"{colSums[j],9}"); colGrand += colSums[j]; }
            Console.WriteLine($"{rowGrand,8}\nПеревірка: рядки={rowGrand}, стовпці={colGrand} ({(rowGrand == colGrand ? "ОК" : "Помилка")}).");
        }
        static string CatName(int id, int[] cIds, string[] cNames, int cCount)
        {
            for (int i = 0; i < cCount; i++) if (cIds[i] == id) return cNames[i];
            return "(невідома)";
        }
        static int CatIdx(int id, int[] cIds, int cCount)
        {
            for (int i = 0; i < cCount; i++) if (cIds[i] == id) return i;
            return -1;
        }
        static void ManageCats(string role, int[] cIds, string[] cNames, bool[] cAct, ref int cCount, ref int nextId, int cap)
        {
            if (!RequireAdmin(role)) return;
            Console.Write("1-Список | 2-Додати | 3-Вимкнути: ");
            string a = Console.ReadLine();
            if (a == "1")
            {
                if (cCount == 0) { Console.WriteLine("Довідник порожній."); return; }
                for (int i = 0; i < cCount; i++) Console.WriteLine($"{cIds[i],2} {Fit(cNames[i], 16)} {(cAct[i] ? "активна" : "вимкнена")}");
            }
            else if (a == "2")
            {
                if (cCount == cap) { Console.WriteLine("Довідник повний."); return; }
                string name = ReadName("Назва: ", 30);
                for (int i = 0; i < cCount; i++) if (string.Equals(cNames[i], name, StringComparison.OrdinalIgnoreCase)) { Console.WriteLine("Вже існує."); return; }
                cIds[cCount] = nextId++; cNames[cCount] = name; cAct[cCount++] = true; Console.WriteLine("Додано.");
            }
            else if (a == "3")
            {
                int idx = CatIdx(ReadInt("Код: ", 1, 999), cIds, cCount);
                if (idx == -1) { Console.WriteLine("Не знайдено."); return; }
                cAct[idx] = false; Console.WriteLine("Вимкнено.");
            }
        }
        static int PickCat(int[] cIds, string[] cNames, bool[] cAct, int cCount)
        {
            bool any = false;
            for (int i = 0; i < cCount; i++) if (cAct[i]) { Console.WriteLine($" {cIds[i]} - {cNames[i]}"); any = true; }
            if (!any) return -1;
            while (true)
            {
                int code = ReadInt("Код категорії: ", 1, 999), idx = CatIdx(code, cIds, cCount);
                if (idx != -1 && cAct[idx]) return code;
                Console.WriteLine("Не існує або вимкнена.");
            }
        }
        static void AddDrink(string role, int[] ids, string[] names, double[] vol, double[] pr, double[] cost, int[] sales, bool[] menu, int[] cat, ref int count, ref int nextId, int cap, int[] cIds, string[] cNames, bool[] cAct, int cCount)
        {
            if (!RequireAdmin(role)) return;
            if (count == cap) { Console.WriteLine("Заповнено."); return; }
            int cCode = PickCat(cIds, cNames, cAct, cCount);
            if (cCode == -1) { Console.WriteLine("Немає активних категорій."); return; }
            names[count] = ReadName("Назва: ", 60); vol[count] = ReadDouble("Об'єм: ", 0.05, 1.5);
            pr[count] = ReadDouble("Ціна: ", 10, 1000); cost[count] = ReadDouble("Собівартість: ", 1, pr[count]);
            sales[count] = ReadInt("Продажі: ", 0, 5000); menu[count] = ReadBool("В меню (так/ні): ");
            cat[count] = cCode; ids[count++] = nextId++; Console.WriteLine("Додано.");
        }
        static void PrintRow(int i, int[] ids, string[] names, double[] vol, double[] pr, double[] cost, int[] sales, bool[] menu, int[] cat, bool head, int[] cIds, string[] cNames, int cCount, string note = "")
        {
            if (head) Console.WriteLine($"{"№",3} {Fit("Назва", 18)} {"Об'єм",5} {"Ціна",6} {"Собів",6} {"Прод",5} {"Меню",5} {Fit("Категорія", 14)}{(note == "" ? "" : " Поле збігу")}");
            Console.WriteLine($"{ids[i],3} {Fit(names[i], 18)} {vol[i],5:F2} {pr[i],6:F1} {cost[i],6:F1} {sales[i],5} {(menu[i] ? "так" : "ні"),5} {Fit(CatName(cat[i], cIds, cNames, cCount), 14)}{(note == "" ? "" : $" [{note}]")}");
        }
        static void PrintDrinks(int[] ids, string[] names, double[] vol, double[] pr, double[] cost, int[] sales, bool[] menu, int[] cat, int count, int[] cIds, string[] cNames, int cCount)
        {
            if (count == 0) { Console.WriteLine("Порожньо."); return; }
            for (int i = 0; i < count; i++) PrintRow(i, ids, names, vol, pr, cost, sales, menu, cat, i == 0, cIds, cNames, cCount);
            Console.WriteLine($"Усього: {count}.");
        }
        static void SearchDrinks(int[] ids, string[] names, double[] vol, double[] pr, double[] cost, int[] sales, bool[] menu, int[] cat, int count, int[] cIds, string[] cNames, int cCount)
        {
            if (count == 0) { Console.WriteLine("Порожньо."); return; }
            Console.Write("1-Текст (назва/категорія) | 2-Ціна: ");
            string m = Console.ReadLine();
            int f = 0;
            if (m == "1")
            {
                Console.Write("Режим (1-будь-де, 2-з початку): ");
                bool starts = Normalize(Console.ReadLine()) == "2";
                string q = Normalize(ReadRaw("Запит: "));
                if (q.Length == 0) { Console.WriteLine("Порожній запит."); return; }
                for (int i = 0; i < count; i++)
                {
                    string cName = CatName(cat[i], cIds, cNames, cCount);
                    bool inN = MatchText(names[i], q, starts), inC = MatchText(cName, q, starts);
                    if (inN || inC) PrintRow(i, ids, names, vol, pr, cost, sales, menu, cat, f++ == 0, cIds, cNames, cCount, (inN && inC) ? "Назва, Категорія" : (inN ? "Назва" : "Категорія"));
                }
            }
            else if (m == "2")
            {
                double a = ReadDouble("Від: ", 0, 10000), b = ReadDouble("До: ", a, 10000);
                for (int i = 0; i < count; i++) if (pr[i] >= a && pr[i] <= b) PrintRow(i, ids, names, vol, pr, cost, sales, menu, cat, f++ == 0, cIds, cNames, cCount);
            }
            Console.WriteLine(f == 0 ? "Нічого не знайдено." : $"Знайдено: {f}.");
        }
        static int FindById(int[] ids, int count, int id) { for (int i = 0; i < count; i++) if (ids[i] == id) return i; return -1; }
        static void EditDrink(string role, int[] ids, string[] names, double[] pr, int[] sales, bool[] menu, int[] cat, int count, int[] cIds, string[] cNames, bool[] cAct, int cCount)
        {
            if (!RequireAdmin(role)) return;
            int idx = FindById(ids, count, ReadInt("№ запису: ", 1, 9999));
            if (idx == -1) { Console.WriteLine("Не знайдено."); return; }
            Console.Write($"Назва [{names[idx]}]: ");
            string s = Normalize(Console.ReadLine());
            if (s.Length > 0 && s.Length <= 60 && LooksLikeName(s)) names[idx] = s;
            Console.Write($"Ціна [{pr[idx]}]: "); if (double.TryParse(Console.ReadLine(), out double p) && p > 0) pr[idx] = p;
            Console.Write($"Продажі [{sales[idx]}]: "); if (int.TryParse(Console.ReadLine(), out int sl) && sl >= 0) sales[idx] = sl;
            Console.Write("Змінити категорію? (так/ні): ");
            if (Normalize(Console.ReadLine()).ToLower() == "так") { int nc = PickCat(cIds, cNames, cAct, cCount); if (nc != -1) cat[idx] = nc; }
        }
        static void DeleteDrink(string role, int[] ids, string[] names, double[] vol, double[] pr, double[] cost, int[] sales, bool[] menu, int[] cat, ref int count)
        {
            if (!RequireAdmin(role)) return;
            int idx = FindById(ids, count, ReadInt("№ для видалення: ", 1, 9999));
            if (idx == -1) { Console.WriteLine("Не знайдено."); return; }
            for (int i = idx; i < count - 1; i++) { ids[i] = ids[i + 1]; names[i] = names[i + 1]; vol[i] = vol[i + 1]; pr[i] = pr[i + 1]; cost[i] = cost[i + 1]; sales[i] = sales[i + 1]; menu[i] = menu[i + 1]; cat[i] = cat[i + 1]; }
            count--; Console.WriteLine("Видалено.");
        }
        static void FillSample(string role, int[] ids, string[] names, double[] vol, double[] pr, double[] cost, int[] sales, bool[] menu, int[] cat, ref int count, ref int nextId, int cap, int[] cIds, string[] cNames, bool[] cAct, ref int cCount, ref int nextCId, int cCap)
        {
            if (!RequireAdmin(role)) return;
            if (cCount == 0)
            {
                string[] cn = { "Класична кава", "Молочні напої", "Чай та матча" };
                for (int i = 0; i < cn.Length; i++) { cIds[cCount] = nextCId++; cNames[cCount] = cn[i]; cAct[cCount++] = true; }
            }
            string[] n = { "Еспресо", "Капучино", "Лате", "Американо", "Матча Лате" };
            double[] v = { 0.05, 0.25, 0.35, 0.20, 0.30 }, p = { 35, 55, 65, 40, 80 }, c = { 12, 20, 24, 14, 35 };
            int[] s = { 45, 72, 68, 50, 25 }, ct = { 1, 2, 2, 1, 3 };
            bool[] m = { true, true, true, true, false };
            for (int i = 0; i < n.Length && count < cap; i++, count++, nextId++)
            { ids[count] = nextId; names[count] = n[i]; vol[count] = v[i]; pr[count] = p[i]; cost[count] = c[i]; sales[count] = s[i]; menu[count] = m[i]; cat[count] = ct[i]; }
            Console.WriteLine("Тестові дані додано.");
        }
        static bool ReadBool(string p) { while (true) { Console.Write(p); string s = Normalize(Console.ReadLine()).ToLower(); if (s == "так") return true; if (s == "ні") return false; } }
        static double ReadDouble(string p, double min, double max) { while (true) { Console.Write(p); if (double.TryParse(Console.ReadLine(), out double v) && v >= min && v <= max) return v; } }
        static int ReadInt(string p, int min, int max) { while (true) { Console.Write(p); if (int.TryParse(Console.ReadLine(), out int v) && v >= min && v <= max) return v; } }
    }
}
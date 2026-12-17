using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace CoffeeShop
{
    internal class Program
    {
        const string Sep = ";";

        static void Main()
        {
            Console.OutputEncoding = Console.InputEncoding = Encoding.UTF8;
            const int Cap = 100, CatCap = 20, UCap = 30;
            int[] ids = new int[Cap], sales = new int[Cap], cat = new int[Cap];
            int[] cIds = new int[CatCap], uIds = new int[UCap], uHashes = new int[UCap];
            string[] names = new string[Cap], cNames = new string[CatCap];
            string[] uLogins = new string[UCap], uNames = new string[UCap], uRoles = new string[UCap];
            double[] vol = new double[Cap], pr = new double[Cap], cost = new double[Cap];
            bool[] menu = new bool[Cap], cAct = new bool[CatCap], uAct = new bool[UCap];
            int count = 0, nextId = 1, cCount = 0, nextCId = 1, uCount = 0, nextUId = 1;
            bool dirty = false;

            LoadAll(ids, names, vol, pr, cost, sales, menu, cat, ref count, ref nextId, Cap,
                cIds, cNames, cAct, ref cCount, ref nextCId, CatCap,
                uIds, uLogins, uHashes, uNames, uRoles, uAct, ref uCount, ref nextUId, UCap);

            if (uCount == 0)
            {
                uIds[0] = nextUId++;
                uLogins[0] = "admin";
                uHashes[0] = Hash("admin");
                uNames[0] = "Адміністратор";
                uRoles[0] = "адміністратор";
                uAct[0] = true;
                uCount = 1;
                dirty = true;
            }

            while (true)
            {
                int cur = -1;
                while (cur == -1)
                {
                    Console.Write("\n=== Кав'ярня: Вхід ===\n1-Увійти | 2-Реєстрація | 0-Вихід\nВибір: ");
                    string a = Console.ReadLine() ?? "";
                    if (a == "0")
                    {
                        if (dirty && ReadBool("Зберегти зміни? (так/ні): "))
                            SaveAll(ids, names, vol, pr, cost, sales, menu, cat, count, cIds, cNames, cAct, cCount, uIds, uLogins, uHashes, uNames, uRoles, uAct, uCount, ref dirty);
                        return;
                    }
                    if (a == "1") cur = Login(uLogins, uHashes, uAct, uCount);
                    else if (a == "2") Register(uIds, uLogins, uHashes, uNames, uRoles, uAct, ref uCount, ref nextUId, UCap, ref dirty);
                }

                while (cur != -1)
                {
                    string r = uRoles[cur];
                    Console.Write(r == "адміністратор"
                        ? "\n1-Список | 2-Додати | 3-Пошук | 4-Змінити | 5-Видалити | 6-Зведена | 7-Довідник | 8-Тест | 9-Експорт CSV | 10-Імпорт CSV | 11-Зберегти | 12-Завантажити | 0-Вихід\nВибір: "
                        : "\n1-Список | 3-Пошук | 6-Зведена | 0-Вихід\nВибір: ");
                    string ch = Console.ReadLine() ?? "";
                    if (ch == "0") { cur = -1; break; }
                    switch (ch)
                    {
                        case "1": PrintAll(ids, names, vol, pr, cost, sales, menu, cat, count, cIds, cNames, cCount); break;
                        case "2": AddDrink(r, ids, names, vol, pr, cost, sales, menu, cat, ref count, ref nextId, Cap, cIds, cNames, cAct, cCount, ref dirty); break;
                        case "3": Search(ids, names, vol, pr, cost, sales, menu, cat, count, cIds, cNames, cCount); break;
                        case "4": EditDrink(r, ids, names, pr, sales, count, ref dirty); break;
                        case "5": DelDrink(r, ids, names, vol, pr, cost, sales, menu, cat, ref count, ref dirty); break;
                        case "6": Pivot(cat, menu, sales, count, cIds, cNames, cCount); break;
                        case "7": Cats(r, cIds, cNames, cAct, ref cCount, ref nextCId, CatCap, ref dirty); break;
                        case "8": Sample(r, ids, names, vol, pr, cost, sales, menu, cat, ref count, ref nextId, Cap, cIds, cNames, cAct, ref cCount, ref nextCId, CatCap, ref dirty); break;
                        case "9": if (IsAdmin(r)) ExportCsv(ids, names, vol, pr, cost, sales, menu, cat, count, cIds, cNames, cCount); break;
                        case "10": if (IsAdmin(r)) ImportCsv(ids, names, vol, pr, cost, sales, menu, cat, ref count, ref nextId, Cap, cIds, cNames, cAct, ref cCount, ref nextCId, CatCap, ref dirty); break;
                        case "11": if (IsAdmin(r)) SaveAll(ids, names, vol, pr, cost, sales, menu, cat, count, cIds, cNames, cAct, cCount, uIds, uLogins, uHashes, uNames, uRoles, uAct, uCount, ref dirty); break;
                        case "12": if (IsAdmin(r)) { LoadAll(ids, names, vol, pr, cost, sales, menu, cat, ref count, ref nextId, Cap, cIds, cNames, cAct, ref cCount, ref nextCId, CatCap, uIds, uLogins, uHashes, uNames, uRoles, uAct, ref uCount, ref nextUId, UCap); dirty = false; } break;
                    }
                }
            }
        }

        static string PathTo(string f) => Path.Combine(AppContext.BaseDirectory, f);

        static string Escape(string val)
        {
            if (val == null) return "";
            if (!val.Contains(Sep) && !val.Contains("\"") && !val.Contains("\n")) return val;
            return "\"" + val.Replace("\"", "\"\"") + "\"";
        }
        static void ExportCsv(int[] ids, string[] names, double[] vol, double[] pr, double[] cost, int[] sales, bool[] menu, int[] cat, int count, int[] cIds, string[] cNames, int cCount)
        {
            string path = PathTo("records.csv");
            string[] lines = new string[count + 1];
            lines[0] = string.Join(Sep, "Код", "Назва", "Об'єм", "Ціна", "Собівартість", "Продажі", "В меню", "Категорія");
            for (int i = 0; i < count; i++)
            {
                lines[i + 1] = string.Join(Sep,
                    ids[i],
                    Escape(names[i]),
                    vol[i].ToString("F2", CultureInfo.InvariantCulture),
                    pr[i].ToString("F2", CultureInfo.InvariantCulture),
                    cost[i].ToString("F2", CultureInfo.InvariantCulture),
                    sales[i],
                    menu[i] ? "так" : "ні",
                    Escape(CatName(cat[i], cIds, cNames, cCount)));
            }
            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Вивантажено записів: {count}\nФайл: {path}");
            }
            catch (UnauthorizedAccessException) { Console.WriteLine("Немає прав на запис у файл."); }
            catch (DirectoryNotFoundException) { Console.WriteLine("Папку призначення не знайдено."); }
            catch (IOException e) { Console.WriteLine($"Не вдалося записати (можливо, відкритий в Excel): {e.Message}"); }
        }

        static int FindOrAddCategory(string catName, int[] cIds, string[] cNames, bool[] cAct, ref int cCount, ref int nextCId, int cCap)
        {
            string clean = Norm(catName);
            for (int i = 0; i < cCount; i++)
                if (string.Equals(cNames[i], clean, StringComparison.OrdinalIgnoreCase)) return cIds[i];
            if (cCount == cCap) return -1;
            int id = nextCId++;
            cIds[cCount] = id; cNames[cCount] = clean; cAct[cCount++] = true;
            return id;
        }

        static void ImportCsv(int[] ids, string[] names, double[] vol, double[] pr, double[] cost, int[] sales, bool[] menu, int[] cat,
            ref int count, ref int nextId, int cap, int[] cIds, string[] cNames, bool[] cAct, ref int cCount, ref int nextCId, int cCap, ref bool dirty)
        {
            Console.Write("Режим імпорту (1 - замінити наявні, 2 - додати до наявних): ");
            bool appendMode = Norm(Console.ReadLine() ?? "") == "2";

            string path = PathTo("records.csv");
            string[] lines;
            try
            {
                lines = File.ReadAllLines(path, Encoding.UTF8);
            }
            catch (FileNotFoundException) { Console.WriteLine("Файл records.csv не знайдено."); return; }
            catch (DirectoryNotFoundException) { Console.WriteLine("Папку з файлом не знайдено."); return; }
            catch (UnauthorizedAccessException) { Console.WriteLine("Немає прав на читання файлу."); return; }
            catch (IOException e) { Console.WriteLine($"Файл недоступний (можливо, відкритий в Excel): {e.Message}"); return; }

            if (!appendMode) { count = 0; nextId = 1; }

            int readTotal = 0, accepted = 0, rejected = 0, overflowSkipped = 0;
            string report = "";

            for (int i = 0; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;
                string[] p = lines[i].Split(Sep[0]);
                if (i == 0 && !int.TryParse(p[0], out _)) continue;

                readTotal++;
                int lineNum = i + 1;

                if (p.Length != 8)
                {
                    rejected++;
                    report += $"  рядок {lineNum}: полів {p.Length} замість 8\n";
                    continue;
                }
                if (!int.TryParse(p[0], out int id) || id <= 0)
                {
                    rejected++;
                    report += $"  рядок {lineNum}: «{p[0]}» не є додатним кодом\n";
                    continue;
                }
                string title = Norm(p[1].Trim('"'));
                if (title.Length < 2)
                {
                    rejected++;
                    report += $"  рядок {lineNum}: занадто коротка назва\n";
                    continue;
                }
                if (!double.TryParse(p[2], NumberStyles.Float, CultureInfo.InvariantCulture, out double v) || v <= 0 ||
                    !double.TryParse(p[3], NumberStyles.Float, CultureInfo.InvariantCulture, out double price) || price <= 0 ||
                    !double.TryParse(p[4], NumberStyles.Float, CultureInfo.InvariantCulture, out double c) || c < 0)
                {
                    rejected++;
                    report += $"  рядок {lineNum}: помилка у числових полях (об'єм/ціна/собівартість)\n";
                    continue;
                }
                if (!int.TryParse(p[5], out int sl) || sl < 0)
                {
                    rejected++;
                    report += $"  рядок {lineNum}: «{p[5]}» не є кількістю продажів\n";
                    continue;
                }
                string mStr = Norm(p[6]).ToLower();
                if (mStr != "так" && mStr != "ні" && mStr != "true" && mStr != "false")
                {
                    rejected++;
                    report += $"  рядок {lineNum}: невідома ознака меню «{p[6]}»\n";
                    continue;
                }
                bool inM = (mStr == "так" || mStr == "true");
                int catId = FindOrAddCategory(p[7].Trim('"'), cIds, cNames, cAct, ref cCount, ref nextCId, cCap);
                if (catId == -1)
                {
                    rejected++;
                    report += $"  рядок {lineNum}: переповнений довідник категорій\n";
                    continue;
                }
                if (count == cap)
                {
                    overflowSkipped++;
                    continue;
                }

                int assignedId = appendMode ? nextId++ : id;
                ids[count] = assignedId; names[count] = title; vol[count] = v; pr[count] = price; cost[count] = c; sales[count] = sl; menu[count] = inM; cat[count++] = catId;
                if (assignedId >= nextId) nextId = assignedId + 1;
                accepted++;
            }

            if (accepted > 0) dirty = true;
            Console.WriteLine($"\nПрочитано рядків: {readTotal}");
            Console.WriteLine($"Прийнято: {accepted}");
            Console.WriteLine($"Відкинуто: {rejected}");
            if (rejected > 0) Console.Write(report);
            if (overflowSkipped > 0) Console.WriteLine($"Поза межами сховища (переповнення): {overflowSkipped}");
        }
        static void SaveAll(int[] ids, string[] names, double[] vol, double[] pr, double[] cost, int[] sales, bool[] menu, int[] cat, int count,
            int[] cIds, string[] cNames, bool[] cAct, int cCount, int[] uIds, string[] uLogins, int[] uHashes, string[] uNames, string[] uRoles, bool[] uAct, int uCount, ref bool dirty)
        {
            try
            {
                string[] cl = new string[cCount], ul = new string[uCount], rl = new string[count];
                for (int i = 0; i < cCount; i++) cl[i] = $"{cIds[i]};{cNames[i]};{cAct[i]}";
                for (int i = 0; i < uCount; i++) ul[i] = $"{uIds[i]};{uLogins[i]};{uHashes[i]};{uNames[i]};{uRoles[i]};{uAct[i]}";
                for (int i = 0; i < count; i++) rl[i] = $"{ids[i]};{names[i]};{vol[i].ToString(CultureInfo.InvariantCulture)};{pr[i].ToString(CultureInfo.InvariantCulture)};{cost[i].ToString(CultureInfo.InvariantCulture)};{sales[i]};{menu[i]};{cat[i]}";
                File.WriteAllLines(PathTo("categories.txt"), cl, Encoding.UTF8);
                File.WriteAllLines(PathTo("users.txt"), ul, Encoding.UTF8);
                File.WriteAllLines(PathTo("records.txt"), rl, Encoding.UTF8);
                dirty = false;
                Console.WriteLine("Збережено.");
            }
            catch (IOException e) { Console.WriteLine($"Помилка: {e.Message}"); }
        }

        static void LoadAll(int[] ids, string[] names, double[] vol, double[] pr, double[] cost, int[] sales, bool[] menu, int[] cat, ref int count, ref int nextId, int cap,
            int[] cIds, string[] cNames, bool[] cAct, ref int cCount, ref int nextCId, int cCap, int[] uIds, string[] uLogins, int[] uHashes, string[] uNames, string[] uRoles, bool[] uAct, ref int uCount, ref int nextUId, int uCap)
        {
            cCount = 0; nextCId = 1;
            if (File.Exists(PathTo("categories.txt")))
                foreach (string s in File.ReadAllLines(PathTo("categories.txt"), Encoding.UTF8))
                {
                    string[] p = s.Split(';');
                    if (s.Trim().Length > 0 && cCount < cCap && p.Length == 3 && int.TryParse(p[0], out int id) && bool.TryParse(p[2], out bool a))
                    { cIds[cCount] = id; cNames[cCount] = p[1]; cAct[cCount++] = a; if (id >= nextCId) nextCId = id + 1; }
                }

            uCount = 0; nextUId = 1;
            if (File.Exists(PathTo("users.txt")))
                foreach (string s in File.ReadAllLines(PathTo("users.txt"), Encoding.UTF8))
                {
                    string[] p = s.Split(';');
                    if (s.Trim().Length > 0 && uCount < uCap && p.Length == 6 && int.TryParse(p[0], out int id) && int.TryParse(p[2], out int h) && bool.TryParse(p[5], out bool a))
                    { uIds[uCount] = id; uLogins[uCount] = p[1]; uHashes[uCount] = h; uNames[uCount] = p[3]; uRoles[uCount] = p[4]; uAct[uCount++] = a; if (id >= nextUId) nextUId = id + 1; }
                }

            count = 0; nextId = 1;
            if (!File.Exists(PathTo("records.txt"))) return;
            foreach (string s in File.ReadAllLines(PathTo("records.txt"), Encoding.UTF8))
            {
                string[] p = s.Split(';');
                if (s.Trim().Length > 0 && count < cap && p.Length == 8 && int.TryParse(p[0], out int id) && double.TryParse(p[2], NumberStyles.Float, CultureInfo.InvariantCulture, out double v) &&
                    double.TryParse(p[3], NumberStyles.Float, CultureInfo.InvariantCulture, out double price) && double.TryParse(p[4], NumberStyles.Float, CultureInfo.InvariantCulture, out double c) &&
                    int.TryParse(p[5], out int sl) && bool.TryParse(p[6], out bool m) && int.TryParse(p[7], out int cid))
                { ids[count] = id; names[count] = p[1]; vol[count] = v; pr[count] = price; cost[count] = c; sales[count] = sl; menu[count] = m; cat[count++] = cid; if (id >= nextId) nextId = id + 1; }
            }
        }

        static bool IsAdmin(string r) { if (r == "адміністратор") return true; Console.WriteLine("Доступ заборонено."); return false; }
        static int Hash(string p) { int h = 7; for (int i = 0; i < p.Length; i++) h = h * 31 + p[i]; return h; }
        static string Norm(string s) { s = s.Trim(); while (s.Contains("  ")) s = s.Replace("  ", " "); return s; }
        static string Fit(string v, int w) => v.Length <= w ? v.PadRight(w) : v.Substring(0, w - 1) + "…";
        static bool ValidName(string s) { int l = 0; for (int i = 0; i < s.Length; i++) { if (char.IsLetter(s[i])) l++; else if (s[i] != ' ' && s[i] != '-' && s[i] != '\'' && s[i] != ';') return false; } return l >= 2; }
        static string ReadName(string p, int max) { while (true) { Console.Write(p); string s = Norm(Console.ReadLine() ?? ""); if (s.Length <= max && ValidName(s)) return s; Console.WriteLine("Помилка тексту."); } }
        static bool ReadBool(string p) { while (true) { Console.Write(p); string s = Norm(Console.ReadLine() ?? "").ToLower(); if (s == "так") return true; if (s == "ні") return false; } }
        static double ReadDbl(string p, double a, double b) { while (true) { Console.Write(p); if (double.TryParse(Console.ReadLine(), out double v) && v >= a && v <= b) return v; } }
        static int ReadInt(string p, int a, int b) { while (true) { Console.Write(p); if (int.TryParse(Console.ReadLine(), out int v) && v >= a && v <= b) return v; } }

        static string ReadPass(string p)
        {
            Console.Write(p); string s = "";
            while (true)
            {
                var k = Console.ReadKey(true);
                if (k.Key == ConsoleKey.Enter) { Console.WriteLine(); return s; }
                if (k.Key == ConsoleKey.Backspace && s.Length > 0) { s = s.Substring(0, s.Length - 1); Console.Write("\b \b"); }
                else if (!char.IsControl(k.KeyChar)) { s += k.KeyChar; Console.Write("*"); }
            }
        }

        static void Register(int[] uIds, string[] uLogins, int[] uHashes, string[] uNames, string[] uRoles, bool[] uAct, ref int uCount, ref int nextUId, int cap, ref bool dirty)
        {
            if (uCount == cap) return;
            Console.Write("Логін (3-20): "); string l = Norm(Console.ReadLine() ?? "");
            if (l.Length < 3 || l.Length > 20) return;
            for (int i = 0; i < uCount; i++) if (string.Equals(uLogins[i], l, StringComparison.OrdinalIgnoreCase)) return;
            string pw = ReadPass("Пароль (мін. 4): "); if (pw.Length < 4) return;
            uIds[uCount] = nextUId++; uLogins[uCount] = l; uHashes[uCount] = Hash(pw); uNames[uCount] = ReadName("ПІБ: ", 40); uRoles[uCount] = "користувач"; uAct[uCount++] = true;
            dirty = true; Console.WriteLine("Зареєстровано.");
        }

        static int Login(string[] uLogins, int[] uHashes, bool[] uAct, int uCount)
        {
            Console.Write("Логін: "); string l = Norm(Console.ReadLine() ?? ""); int h = Hash(ReadPass("Пароль: "));
            for (int i = 0; i < uCount; i++) if (string.Equals(uLogins[i], l, StringComparison.OrdinalIgnoreCase) && uHashes[i] == h && uAct[i]) return i;
            Console.WriteLine("Невірно."); return -1;
        }

        static string CatName(int id, int[] cIds, string[] cNames, int cCount) { for (int i = 0; i < cCount; i++) if (cIds[i] == id) return cNames[i]; return "(невідома)"; }
        static int CatIdx(int id, int[] cIds, int cCount) { for (int i = 0; i < cCount; i++) if (cIds[i] == id) return i; return -1; }

        static void Cats(string r, int[] cIds, string[] cNames, bool[] cAct, ref int cCount, ref int nextId, int cap, ref bool dirty)
        {
            if (!IsAdmin(r)) return;
            Console.Write("1-Список | 2-Додати | 3-Вимкнути: "); string a = Console.ReadLine() ?? "";
            if (a == "1") for (int i = 0; i < cCount; i++) Console.WriteLine($"{cIds[i],2} {Fit(cNames[i], 16)} {(cAct[i] ? "активна" : "вимкнена")}");
            else if (a == "2" && cCount < cap) { string n = ReadName("Назва: ", 30); cIds[cCount] = nextId++; cNames[cCount] = n; cAct[cCount++] = true; dirty = true; }
            else if (a == "3") { int idx = CatIdx(ReadInt("Код: ", 1, 999), cIds, cCount); if (idx >= 0) { cAct[idx] = false; dirty = true; } }
        }

        static int PickCat(int[] cIds, string[] cNames, bool[] cAct, int cCount)
        {
            bool any = false;
            for (int i = 0; i < cCount; i++) if (cAct[i]) { Console.WriteLine($" {cIds[i]} - {cNames[i]}"); any = true; }
            if (!any) return -1;
            while (true) { int c = ReadInt("Код категорії: ", 1, 999), idx = CatIdx(c, cIds, cCount); if (idx >= 0 && cAct[idx]) return c; }
        }

        static void AddDrink(string r, int[] ids, string[] names, double[] vol, double[] pr, double[] cost, int[] sales, bool[] menu, int[] cat, ref int count, ref int nextId, int cap, int[] cIds, string[] cNames, bool[] cAct, int cCount, ref bool dirty)
        {
            if (!IsAdmin(r) || count == cap) return;
            int cc = PickCat(cIds, cNames, cAct, cCount); if (cc == -1) return;
            names[count] = ReadName("Назва: ", 60); vol[count] = ReadDbl("Об'єм: ", 0.05, 1.5); pr[count] = ReadDbl("Ціна: ", 10, 1000);
            cost[count] = ReadDbl("Собівартість: ", 1, pr[count]); sales[count] = ReadInt("Продажі: ", 0, 5000); menu[count] = ReadBool("В меню (так/ні): ");
            cat[count] = cc; ids[count++] = nextId++; dirty = true;
        }

        static void PrintRow(int i, int[] ids, string[] names, double[] vol, double[] pr, double[] cost, int[] sales, bool[] menu, int[] cat, bool head, int[] cIds, string[] cNames, int cCount)
        {
            if (head) Console.WriteLine($"{"№",3} {Fit("Назва", 18)} {"Об'єм",5} {"Ціна",6} {"Собів",6} {"Прод",5} {"Меню",5} {Fit("Категорія", 14)}");
            Console.WriteLine($"{ids[i],3} {Fit(names[i], 18)} {vol[i],5:F2} {pr[i],6:F1} {cost[i],6:F1} {sales[i],5} {(menu[i] ? "так" : "ні"),5} {Fit(CatName(cat[i], cIds, cNames, cCount), 14)}");
        }
        static void PrintAll(int[] ids, string[] names, double[] vol, double[] pr, double[] cost, int[] sales, bool[] menu, int[] cat, int count, int[] cIds, string[] cNames, int cCount)
        {
            if (count == 0) { Console.WriteLine("Порожньо."); return; }
            for (int i = 0; i < count; i++) PrintRow(i, ids, names, vol, pr, cost, sales, menu, cat, i == 0, cIds, cNames, cCount);
        }
        static void Search(int[] ids, string[] names, double[] vol, double[] pr, double[] cost, int[] sales, bool[] menu, int[] cat, int count, int[] cIds, string[] cNames, int cCount)
        {
            Console.Write("Запит: "); string q = Norm(Console.ReadLine() ?? ""); if (q.Length == 0) return;
            int f = 0;
            for (int i = 0; i < count; i++)
                if (names[i].IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 || CatName(cat[i], cIds, cNames, cCount).IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0)
                    PrintRow(i, ids, names, vol, pr, cost, sales, menu, cat, f++ == 0, cIds, cNames, cCount);
        }
        static int FindId(int[] ids, int count, int id) { for (int i = 0; i < count; i++) if (ids[i] == id) return i; return -1; }
        static void EditDrink(string r, int[] ids, string[] names, double[] pr, int[] sales, int count, ref bool dirty)
        {
            if (!IsAdmin(r)) return;
            int idx = FindId(ids, count, ReadInt("№ запису: ", 1, 9999)); if (idx == -1) return;
            Console.Write($"Назва [{names[idx]}]: "); string s = Norm(Console.ReadLine() ?? ""); if (s.Length > 0 && ValidName(s)) { names[idx] = s; dirty = true; }
            Console.Write($"Ціна [{pr[idx]}]: "); if (double.TryParse(Console.ReadLine(), out double p) && p > 0) { pr[idx] = p; dirty = true; }
        }
        static void DelDrink(string r, int[] ids, string[] names, double[] vol, double[] pr, double[] cost, int[] sales, bool[] menu, int[] cat, ref int count, ref bool dirty)
        {
            if (!IsAdmin(r)) return;
            int idx = FindId(ids, count, ReadInt("№ для видалення: ", 1, 9999)); if (idx == -1) return;
            for (int i = idx; i < count - 1; i++) { ids[i] = ids[i + 1]; names[i] = names[i + 1]; vol[i] = vol[i + 1]; pr[i] = pr[i + 1]; cost[i] = cost[i + 1]; sales[i] = sales[i + 1]; menu[i] = menu[i + 1]; cat[i] = cat[i + 1]; }
            count--; dirty = true;
        }
        static void Pivot(int[] cat, bool[] menu, int[] sales, int count, int[] cIds, string[] cNames, int cCount)
        {
            if (cCount == 0 || count == 0) return;
            int[,] g = new int[cCount, 2];
            for (int k = 0; k < count; k++) { int r = CatIdx(cat[k], cIds, cCount); if (r >= 0) g[r, menu[k] ? 0 : 1]++; }
            Console.WriteLine($"{"Категорія",-16} {"В меню",8} {"Не в меню",10}");
            for (int i = 0; i < cCount; i++) Console.WriteLine($"{Fit(cNames[i], 16)} {g[i, 0],8} {g[i, 1],10}");
        }
        static void Sample(string r, int[] ids, string[] names, double[] vol, double[] pr, double[] cost, int[] sales, bool[] menu, int[] cat, ref int count, ref int nextId, int cap, int[] cIds, string[] cNames, bool[] cAct, ref int cCount, ref int nextCId, int cCap, ref bool dirty)
        {
            if (!IsAdmin(r)) return;
            if (cCount == 0) { string[] cn = { "Класична кава", "Молочні напої", "Чай та матча" }; for (int i = 0; i < cn.Length; i++) { cIds[cCount] = nextCId++; cNames[cCount] = cn[i]; cAct[cCount++] = true; } }
            string[] n = { "Еспресо", "Капучино", "Лате", "Американо", "Матча Лате" }; double[] v = { 0.05, 0.25, 0.35, 0.20, 0.30 }, p = { 35, 55, 65, 40, 80 }, c = { 12, 20, 24, 14, 35 }; int[] s = { 45, 72, 68, 50, 25 }, ct = { 1, 2, 2, 1, 3 }; bool[] m = { true, true, true, true, false };
            for (int i = 0; i < n.Length && count < cap; i++, count++, nextId++) { ids[count] = nextId; names[count] = n[i]; vol[count] = v[i]; pr[count] = p[i]; cost[count] = c[i]; sales[count] = s[i]; menu[count] = m[i]; cat[count] = ct[i]; }
            dirty = true; Console.WriteLine("Тестові дані додано.");
        }
    }
}
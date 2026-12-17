using System.IO;
using System.Globalization;
using System.Text;

namespace languagecourses;

internal class Program
{
    static void Main(string[] args)
    {
            Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        // сховище слухачів: по масиву на кожне поле, Capacity - місткість
        const int Capacity = 100;
        string[] contracts = new string[Capacity];   // номер договору
        string[] surnames = new string[Capacity];    // прізвище
        string[] languages = new string[Capacity];   // мова
        int[] levelIds = new int[Capacity];          // код рівня з довідника
        string[] groups = new string[Capacity];      // група
        DateTime[] startDates = new DateTime[Capacity]; // дата початку
        int[] paidMonths = new int[Capacity];        // оплачено місяців
        double[] scores = new double[Capacity];      // поточний бал
        int count = 0;
        int nextId = 1;
        
        // довідник рівнів: другий набір паралельних масивів
        const int LvlCapacity = 20;
        int[] lvlIds = new int[LvlCapacity];         // код рівня
        string[] lvlNames = new string[LvlCapacity]; // назва рівня
        bool[] lvlActive = new bool[LvlCapacity];    // чи активний
        int lvlCount = 0;
        int nextLvlId = 1;
        
        const int UserCapacity = 100;
        int[] userIds = new int[UserCapacity];
        string[] logins = new string[UserCapacity];
        int[] hashes = new int[UserCapacity];
        string[] fullNames = new string[UserCapacity];
        string[] roles = new string[UserCapacity];
        bool[] userActive = new bool[UserCapacity];
        int userCount = 0;
        int nextUserId = 1;
        int currentUser = -1;

        bool dirty = false;
        ShowPaths();
        if (!LoadAll(contracts, surnames, languages, levelIds, groups,
            startDates, paidMonths, scores, ref count, ref nextId, lvlIds, lvlNames, lvlActive, ref lvlCount, ref nextLvlId,
            userIds, logins, hashes, fullNames, roles, userActive, ref userCount, ref nextUserId)) return;
        CreateFirstAdmin(ref dirty, userIds, logins, hashes, fullNames, roles, userActive, ref userCount, ref nextUserId);
        bool running = true;
        while (running)
        {
            if (currentUser == -1)
            {
                Console.WriteLine("1 - увійти");
                Console.WriteLine("2 - зареєструватися");
                Console.WriteLine("0 - вихід");
                Console.Write("Ваш вибір: ");
                string action = Console.ReadLine() ?? "0";
                if (action == "0")
                {
                    running = false;
                }
                else if (action == "1")
                    currentUser = Login(logins, hashes, userActive, userCount);
                else if (action == "2")
                    Register(ref dirty, userIds, logins, hashes, fullNames, roles, userActive, ref userCount, ref nextUserId);
                else
                    Console.WriteLine("Немає такого пункту.");
                if (running) continue;
            }

            if (running)
            {
                Console.WriteLine($"Ви увійшли як {logins[currentUser]} ({roles[currentUser]}).");
                bool isAdmin = IsAdmin(currentUser, roles, userActive, userCount);
                ShowMenu(isAdmin);
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        PrintStudents(contracts, surnames, languages, levelIds, groups,
                            startDates, paidMonths, scores, lvlIds, lvlNames, lvlCount, count);
                        PrintGroupAverages(groups, scores, count);
                        Pause();
                        break;
                    case "2":
                        AddStudent(ref dirty, isAdmin, contracts, surnames, languages, levelIds, groups,
                            startDates, paidMonths, scores, lvlIds, lvlNames, lvlActive, lvlCount,
                            ref count, ref nextId);
                        Pause();
                        break;
                    case "3":
                        SearchStudents(contracts, surnames, languages, levelIds, groups,
                            startDates, paidMonths, scores, lvlIds, lvlNames, lvlCount, count);
                        Pause();
                        break;
                    case "4":
                        ChangeStudent(ref dirty, isAdmin, contracts, surnames, languages, levelIds, groups,
                            startDates, paidMonths, scores, lvlIds, lvlNames, lvlActive, lvlCount,
                            count);
                        Pause();
                        break;
                    case "5":
                        DeleteStudent(ref dirty, isAdmin, contracts, surnames, languages, levelIds, groups,
                            startDates, paidMonths, scores, ref count);
                        Pause();
                        break;
                    case "6":
                        ShowPivot(levelIds, startDates, paidMonths, count, lvlIds, lvlNames, lvlCount);
                        Pause();
                        break;
                    case "7":
                        if (RequireAdmin(isAdmin))
                            if (SaveAll(contracts, surnames, languages, levelIds, groups,
                                startDates, paidMonths, scores, count, lvlIds, lvlNames, lvlActive, lvlCount,
                                userIds, logins, hashes, fullNames, roles, userActive, userCount)) dirty = false;
                        Pause();
                        break;
                    case "8":
                        if (RequireAdmin(isAdmin))
                        {
                            if (!File.Exists(PathTo("users.txt")) || !File.Exists(PathTo("records.txt"))
                                || !File.Exists(PathTo("categories.txt")))
                                Console.WriteLine("Потрібні всі три файли. Дані в пам’яті не змінено.");
                            else if (dirty && ReadInt("Відкинути незбережені зміни? 1 - так, 0 - ні: ", 0, 1) == 0)
                                Console.WriteLine("Завантаження скасовано.");
                            else if (LoadAll(contracts, surnames, languages, levelIds, groups,
                                startDates, paidMonths, scores, ref count, ref nextId, lvlIds, lvlNames, lvlActive, ref lvlCount, ref nextLvlId,
                                userIds, logins, hashes, fullNames, roles, userActive, ref userCount, ref nextUserId))
                            {
                                dirty = false;
                                currentUser = -1;
                                CreateFirstAdmin(ref dirty, userIds, logins, hashes, fullNames, roles,
                                    userActive, ref userCount, ref nextUserId);
                                Console.WriteLine("Увійдіть повторно.");
                            }
                        }
                        Pause();
                        break;
                    case "9":
                        if (RequireAdmin(isAdmin))
                        {
                            int csv = ReadInt("CSV: 1 - експорт, 2 - імпорт, 0 - назад: ", 0, 2);
                            if (csv == 1)
                                ExportCsv(isAdmin, contracts, surnames, languages, levelIds, groups,
                                    startDates, paidMonths, scores, count);
                            else if (csv == 2)
                                ImportCsv(isAdmin, contracts, surnames, languages, levelIds, groups,
                                    startDates, paidMonths, scores, lvlIds, lvlCount, ref count, ref nextId, ref dirty);
                        }
                        Pause();
                        break;
                    case "10":
                        if (!RequireAdmin(isAdmin))
                        {
                            Pause();
                            break;
                        }
                        FillSampleLevels(ref dirty, isAdmin, lvlIds, lvlNames, lvlActive, ref lvlCount, ref nextLvlId);
                        FillSampleData(ref dirty, isAdmin, contracts, surnames, languages, levelIds, groups,
                            startDates, paidMonths, scores, ref count, ref nextId);
                        Pause();
                        break;
                    case "11":
                        ShowSummary(isAdmin, contracts, surnames, groups, scores, count);
                        Pause();
                        break;
                    case "12":
                        LevelsMenu(ref dirty, isAdmin, lvlIds, lvlNames, lvlActive, ref lvlCount, ref nextLvlId);
                        Pause();
                        break;
                    case "13":
                        ShowCodes(isAdmin);
                        Pause();
                        break;
                    case "14":
                        ChangePassword(ref dirty, currentUser, hashes, userActive, userCount);
                        Pause();
                        break;
                    case "15":
                        currentUser = -1;
                        Console.Clear();
                        break;
                    case "0":
                        running = false;

                        break;
                    default:
                        Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }

            // Спільний вихід із меню входу та з основного меню.
            if (!running && dirty)
            {
                int answer = ReadInt("Є незбережені зміни. 1 - зберегти, 2 - вийти без збереження, 0 - назад: ", 0, 2);
                if (answer == 0) running = true;
                if (answer == 1)
                {
                    if (SaveAll(contracts, surnames, languages, levelIds, groups,
                        startDates, paidMonths, scores, count, lvlIds, lvlNames, lvlActive, lvlCount,
                        userIds, logins, hashes, fullNames, roles, userActive, userCount)) dirty = false;
                    else running = true;
                }
            }
            if (!running) Console.WriteLine("До побачення.");
        }
    }

    static void ShowMenu(bool isAdmin)
    {
        Console.WriteLine("Курси іноземних мов");
        Console.WriteLine("1 - показати всі записи");
        Console.WriteLine("3 - знайти за умовою");
        Console.WriteLine("6 - зведена таблиця");
        if (isAdmin)
        {
            Console.WriteLine("2 - додати запис");
            Console.WriteLine("4 - змінити запис");
            Console.WriteLine("5 - видалити запис");
            Console.WriteLine("7 - зберегти у файл");
            Console.WriteLine("8 - завантажити з файлу");
            Console.WriteLine("9 - експорт та імпорт CSV");
            Console.WriteLine("10 - заповнити тестовими даними");
            Console.WriteLine("11 - підсумки");
            Console.WriteLine("12 - довідник рівнів");
            Console.WriteLine("13 - коди символів і розмір UTF-8");
        }
        Console.WriteLine("14 - змінити пароль");
        Console.WriteLine("15 - вийти з акаунта");
        Console.WriteLine("0 - вихід");
        Console.Write("Ваш вибір: ");
    }

    static void Pause()
    {
        Console.WriteLine("\nНатисніть будь-яку клавішу...");
        Console.ReadKey(true);
        Console.Clear();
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
                Console.WriteLine($"Помилка: число має бути від {min} до {max}.");
                continue;
            }
            return value;
        }
    }
    
    // Виводить усі записи таблицею. Перебір до count, а не до Length
    static void PrintStudents(string[] contracts, string[] surnames, string[] languages,
        int[] levelIds, string[] groups, DateTime[] startDates, int[] paidMonths,
        double[] scores, int[] lvlIds, string[] lvlNames, int lvlCount, int count)
    {
        if (count == 0)
        {
            Console.WriteLine("Записів поки немає.");
            return;
        }
        PrintHeader();
        for (int i = 0; i < count; i++)
        {
            PrintRow(contracts, surnames, languages, groups, startDates, paidMonths, scores, i,
                LevelName(lvlIds, lvlNames, lvlCount, levelIds[i]));
        }
        Console.WriteLine($"\nЗаписів: {count}.");
    }

    static double ReadDouble(string prompt, double min, double max)
    {
        while (true)
        {
            Console.Write(prompt);
            string text = Console.ReadLine();
            // кома й крапка обидві приймаються
            if (text == null || !double.TryParse(text.Trim().Replace(',', '.'),
                    NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
            {
                Console.WriteLine("Помилка: введіть число.");
                continue;
            }
            if (value < min || value > max)
            {
                Console.WriteLine($"Помилка: число має бути від {min} до {max}.");
                continue;
            }
            return value;
        }
    }
    
    static string ReadText(string prompt, int minLength, int maxLength, int kind)
    {
        while (true)
        {
            Console.Write(prompt);
            string value = Normalize(Console.ReadLine());
            string error = CheckText(value, minLength, maxLength, kind);
            if (error == "")
            {
                return value;
            }
            Console.WriteLine(error);
        }
    }

// Читає дату у форматі дд.мм.рррр: існуючу й не з майбутнього
static DateTime ReadDate(string prompt)
 {
    while (true)
    {
        Console.Write(prompt);
        string text = Console.ReadLine();
        if (!DateTime.TryParseExact(text, "dd.MM.yyyy", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime date))
        {
            Console.WriteLine("Помилка: дата має бути у форматі дд.мм.рррр, наприклад 01.09.2026.");
            continue;
        }
        if (date > DateTime.Today)
        {
            Console.WriteLine("Помилка: дата початку не може бути в майбутньому.");
            continue;
        }
        return date;
    }
 }

// Додає слухача: спершу збирає всі поля в локальні змінні, потім пише у масиви.
// count і nextId передаються через ref, бо метод їх змінює
    static void AddStudent(ref bool dirty, bool isAdmin, string[] contracts, string[] surnames, string[] languages,
        int[] levelIds, string[] groups, DateTime[] startDates, int[] paidMonths,
        double[] scores, int[] lvlIds, string[] lvlNames, bool[] lvlActive, int lvlCount,
        ref int count, ref int nextId)
 {
        if (!RequireAdmin(isAdmin))
            return;

        // contracts.Length - це і є Capacity
        if (count == contracts.Length)
        {
            Console.WriteLine("Сховище заповнене, видаліть щось зайве.");
            return;
        }
        if (CountActive(lvlActive, lvlCount) == 0)
        {
            Console.WriteLine("У довіднику немає активних рівнів. Спершу додайте їх (пункт 12).");
            return;
        }

        string surname = ReadText("Прізвище: ", 2, 40, 1);
        string language = ReadText("Мова (можна дві через ;): ", 2, 40, 3);
        int levelId = ChooseLevel(lvlIds, lvlNames, lvlActive, lvlCount);
        string group = ReadText("Група: ", 1, 10, 2).ToUpper(); // щоб «en-1» і «EN-1» були однією групою
        DateTime start = ReadDate("Дата початку (дд.мм.рррр): ");
        int months = ReadInt("Оплачено місяців (0-24): ", 0, 24);
        double score = ReadDouble("Поточний бал (0-100): ", 0, 100);

        // усі масиви заповнюються тут, під одним індексом
        contracts[count] = "Д-" + nextId.ToString("D3"); // номер призначає програма
        surnames[count] = surname;
        languages[count] = language;
        levelIds[count] = levelId;
        groups[count] = group;
        startDates[count] = start;
        paidMonths[count] = months;
        scores[count] = score;
        count++;
        dirty = true;
        nextId++;

        Console.WriteLine($"Додано слухача, договір {contracts[count - 1]}.");
 }

// Заповнює сховище 6 готовими записами без запитань
static void FillSampleData(ref bool dirty, bool isAdmin, string[] contracts, string[] surnames, string[] languages,
    int[] levelIds, string[] groups, DateTime[] startDates, int[] paidMonths,
    double[] scores, ref int count, ref int nextId)
 {
        if (!RequireAdmin(isAdmin))
            return;

        string[] sSurnames = { "Коваленко", "Шевченко", "Бондаренко", "Мельник", "Ткаченко", "Кравчук" };
        string[] sLanguages = { "англійська", "англійська", "німецька", "німецька", "польська", "англійська" };
        int[] sLevels = { 2, 2, 3, 3, 1, 4 };
        string[] sGroups = { "EN-1", "EN-1", "DE-1", "DE-1", "PL-1", "EN-2" };
        DateTime[] sDates =
        [
            new DateTime(2026, 9, 1), new DateTime(2026, 9, 1), new DateTime(2026, 9, 15),
            new DateTime(2026, 9, 15), new DateTime(2026, 10, 1), new DateTime(2026, 10, 10)
        ];
        int[] sMonths = { 3, 3, 6, 4, 2, 5 };
        double[] sScores = { 85.5, 72, 90, 64.5, 78, 55 };

        int added = 0;
        for (int i = 0; i < sSurnames.Length; i++)
        {
            if (count == contracts.Length)
            {
                Console.WriteLine("Сховище заповнене, решту не додано.");
                break;
            }
            contracts[count] = "Д-" + nextId.ToString("D3");
            surnames[count] = sSurnames[i];
            languages[count] = sLanguages[i];
            levelIds[count] = sLevels[i];
            groups[count] = sGroups[i];
            startDates[count] = sDates[i];
            paidMonths[count] = sMonths[i];
            scores[count] = sScores[i];
            count++;
            dirty = true;
            nextId++;
            added++;
        }
        Console.WriteLine($"Додано тестових записів: {added}."); 
 }
// Середній бал однієї групи. Повертає число, нічого не виводить.
// Порожня група або порожнє сховище: 0, ділення на нуль немає
static double AverageScore(string[] groups, double[] scores, int count, string group)
 {
    double sum = 0;
    int n = 0;
    for (int i = 0; i < count; i++)
    {
        if (groups[i] == group)
        {
            sum += scores[i];
            n++;
        }
    }
    return n > 0 ? sum / n : 0;
 }

// Виводить середній бал по кожній групі. Унікальні групи шукаємо вручну циклом
static void PrintGroupAverages(string[] groups, double[] scores, int count)
 {
    if (count == 0)
    {
        return;
    }
    string[] seen = new string[groups.Length];
    int seenCount = 0;

    Console.WriteLine("\nСередній бал по групах:");
    for (int i = 0; i < count; i++)
    {
        bool known = false;
        for (int j = 0; j < seenCount; j++)
        {
            if (seen[j] == groups[i])
            {
                known = true;
                break;
            }
        }
        if (known)
        {
            continue;
        }
        seen[seenCount] = groups[i];
        seenCount++;
        Console.WriteLine($"  {groups[i],-8}{AverageScore(groups, scores, count, groups[i]),8:F2}");
    }
 }

// Шапка таблиці слухачів
static void PrintHeader()
 {
    Console.WriteLine($"{"Договір",-9}{"Прізвище",-16}{"Мова",-13}{"Рівень",-10}" +
                      $"{"Група",-8}{"Початок",11}{"Міс.",6}{"Бал",8}");
    Console.WriteLine(new string('-', 81));
 }

// Один рядок таблиці: запис з індексом i, довгі значення обрізаються через Fit.
 static void PrintRow(string[] contracts, string[] surnames, string[] languages,
     string[] groups, DateTime[] startDates, int[] paidMonths,
     double[] scores, int i, string levelName, string note = "")
 {
     string line = $"{contracts[i],-9}{Fit(surnames[i], 15)} {Fit(languages[i], 12)} " +
                   $"{Fit(levelName, 9)} {Fit(groups[i], 7)} {startDates[i],11:dd.MM.yyyy}" +
                   $"{paidMonths[i],6}{scores[i],8:F1}";
     if (note.Length > 0)
     {
         line += "  <- збіг: " ;
     }
     Console.WriteLine(line);
 }
static void SearchBySurname(string[] contracts, string[] surnames, string[] languages,
    int[] levelIds, string[] groups, DateTime[] startDates, int[] paidMonths,
    double[] scores, int[] lvlIds, string[] lvlNames, int lvlCount, int count)
 {
    if (count == 0)
    {
        Console.WriteLine("Сховище порожнє.");
        return;
    }
    string query = ReadText("Частина прізвища: ", 1, 40, 0);
    int found = 0;
    for (int i = 0; i < count; i++)
    {
        if (surnames[i].IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
        {
            if (found == 0)
            {
                PrintHeader(); // шапку друкуємо лише при першому збігу
            }
            PrintRow(contracts, surnames, languages, groups, startDates, paidMonths, scores, i,
                LevelName(lvlIds, lvlNames, lvlCount, levelIds[i]));
            found++;
        }
    }
    if (found == 0)
    {
        Console.WriteLine($"За запитом «{query}» нічого не знайдено.");
    }
    else
    {
        Console.WriteLine($"\nЗнайдено: {found}.");
    }
 }
 
 // Пошук за діапазоном балу: від і до включно. Нижня межа не більша за верхню
 static void SearchByScore(string[] contracts, string[] surnames, string[] languages,
     int[] levelIds, string[] groups, DateTime[] startDates, int[] paidMonths,
     double[] scores, int[] lvlIds, string[] lvlNames, int lvlCount, int count)
 {
     if (count == 0)
     {
         Console.WriteLine("Сховище порожнє.");
         return;
     }
     double low = ReadDouble("Бал від (0-100): ", 0, 100);
     double high = ReadDouble("Бал до (0-100): ", 0, 100);
     if (low > high)
     {
         Console.WriteLine("Помилка: нижня межа більша за верхню.");
         return;
     }
     int found = 0;
     for (int i = 0; i < count; i++)
     {
         if (scores[i] >= low && scores[i] <= high)
         {
             if (found == 0)
             {
                 PrintHeader();
             }
             PrintRow(contracts, surnames, languages, groups, startDates, paidMonths, scores, i,
                 LevelName(lvlIds, lvlNames, lvlCount, levelIds[i]));
             found++;
         }
     }
     if (found == 0)
     {
         Console.WriteLine($"У діапазоні {low:F1}-{high:F1} записів немає.");
     }
     else
     {
         Console.WriteLine($"\nЗнайдено: {found}.");
     }
 }

// вибір способу пошуку
 static void SearchStudents(string[] contracts, string[] surnames, string[] languages,
     int[] levelIds, string[] groups, DateTime[] startDates, int[] paidMonths,
     double[] scores, int[] lvlIds, string[] lvlNames, int lvlCount, int count)
 {
     Console.WriteLine("Пошук:");
     Console.WriteLine("1 - за частиною прізвища");
     Console.WriteLine("2 - за діапазоном балу");
     Console.WriteLine("3 - у всіх текстових полях");
     int mode = ReadInt("Спосіб пошуку (1-3): ", 1, 3);
     if (mode == 1)
     {
         SearchBySurname(contracts, surnames, languages, levelIds, groups,
             startDates, paidMonths, scores, lvlIds, lvlNames, lvlCount, count);
     }
     else if (mode == 2)
     {
         SearchByScore(contracts, surnames, languages, levelIds, groups,
             startDates, paidMonths, scores, lvlIds, lvlNames, lvlCount, count);
     }
     else
     {
         SearchEverywhere(contracts, surnames, languages, levelIds, groups,
             startDates, paidMonths, scores, lvlIds, lvlNames, lvlCount, count);
     }
 }
 
 // Складає номер договору з числа: 1 -> «Д-001»
 static string MakeContract(int id)
 {
     return "Д-" + id.ToString("D3");
 }

// Лінійний пошук за номером договору: повертає індекс або -1
 static int FindIndexByContract(string[] contracts, int count, string contract)
 {
     for (int i = 0; i < count; i++)
     {
         if (contracts[i] == contract)
         {
             return i;
         }
     }
     return -1;
 }

// Читає рядок для зміни: порожній Enter -> false (поле лишається як було)
 static bool ReadOptionalText(string prompt, int minLength, int maxLength, int kind,
     out string value)
 {
     while (true)
     {
         Console.Write(prompt);
         string text = Console.ReadLine();
         if (text == null || text.Trim().Length == 0)
         {
             value = "";
             return false;
         }
         string normalized = Normalize(text);
         string error = CheckText(normalized, minLength, maxLength, kind);
         if (error == "")
         {
             value = normalized;
             return true;
         }
         Console.WriteLine(error);
     }
 }
 
 // Зміна запису за номером договору. Порожній Enter лишає поле як було,
// номер договору не редагується
 static void ChangeStudent(ref bool dirty, bool isAdmin, string[] contracts, string[] surnames, string[] languages,
     int[] levelIds, string[] groups, DateTime[] startDates, int[] paidMonths,
     double[] scores, int[] lvlIds, string[] lvlNames, bool[] lvlActive, int lvlCount,  int count)    
 {
        if (!RequireAdmin(isAdmin))
            return;
        if (count == 0)
        {
            Console.WriteLine("Сховище порожнє.");
            return;
        }
        int id = ReadInt("Номер договору (число, наприклад 1 для Д-001): ", 1, int.MaxValue);
        int index = FindIndexByContract(contracts, count, MakeContract(id));
        if (index == -1)
        {
            Console.WriteLine($"Договору {MakeContract(id)} немає.");
            return;
        }

        bool edited = false;
        Console.WriteLine($"Зміна запису {contracts[index]}. Порожній Enter лишає поле як було.");
        if (ReadOptionalText($"Прізвище [{surnames[index]}]: ", 2, 40, 1, out string surname))
        {
            if (surnames[index] != surname) edited = true;
            surnames[index] = surname;
        }
        if (ReadOptionalText($"Мова [{languages[index]}]: ", 2, 40, 3, out string language))
        {
            if (languages[index] != language) edited = true;
            languages[index] = language;
        }
        if (ReadOptionalLevel(lvlIds, lvlNames, lvlActive, lvlCount, levelIds[index], out int levelId))
        {
            if (levelIds[index] != levelId) edited = true;
            levelIds[index] = levelId;
        }
        if (ReadOptionalText($"Група [{groups[index]}]: ", 1, 10, 2, out string group))
        {
            if (groups[index] != group.ToUpper()) edited = true;
            groups[index] = group.ToUpper();
        }
        if (ReadOptionalDate($"Дата початку [{startDates[index]:dd.MM.yyyy}]: ", out DateTime start))
        {
            if (startDates[index] != start) edited = true;
            startDates[index] = start;
        }
        if (ReadOptionalInt($"Оплачено місяців (0-24) [{paidMonths[index]}]: ", 0, 24, out int months))
        {
            if (paidMonths[index] != months) edited = true;
            paidMonths[index] = months;
        }
        if (ReadOptionalDouble($"Поточний бал (0-100) [{scores[index]:F1}]: ", 0, 100, out double score))
        {
            if (scores[index] != score) edited = true;
            scores[index] = score;
        }
        if (edited) dirty = true;
        Console.WriteLine(edited ? "Запис змінено." : "Без змін.");
 }
 static bool ReadOptionalInt(string prompt, int min, int max, out int value)
 {
    while (true)
    {
        Console.Write(prompt);
        string text = Console.ReadLine();
        if (text == null || text.Trim().Length == 0)
        {
            value = 0;
            return false;
        }
        if (!int.TryParse(text.Trim(), out int number))
        {
            Console.WriteLine("Помилка: введіть ціле число.");
            continue;
        }
        if (number < min || number > max)
        {
            Console.WriteLine($"Помилка: число має бути від {min} до {max}.");
            continue;
        }
        value = number;
        return true;
    }
 }

static bool ReadOptionalDouble(string prompt, double min, double max, out double value)
 {
    while (true)
    {
        Console.Write(prompt);
        string text = Console.ReadLine();
        if (text == null || text.Trim().Length == 0)
        {
            value = 0;
            return false;
        }
        // кома й крапка обидві приймаються
        if (!double.TryParse(text.Trim().Replace(',', '.'), NumberStyles.Float,
                CultureInfo.InvariantCulture, out double number))
        {
            Console.WriteLine("Помилка: введіть число.");
            continue;
        }
        if (number < min || number > max)
        {
            Console.WriteLine($"Помилка: число має бути від {min} до {max}.");
            continue;
        }
        value = number;
        return true;
    }
 }

static bool ReadOptionalDate(string prompt, out DateTime value)
 {
    while (true)
    {
        Console.Write(prompt);
        string text = Console.ReadLine();
        if (text == null || text.Trim().Length == 0)
        {
            value = DateTime.MinValue;
            return false;
        }
        if (!DateTime.TryParseExact(text.Trim(), "dd.MM.yyyy", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime date))
        {
            Console.WriteLine("Помилка: дата має бути у форматі дд.мм.рррр, наприклад 01.09.2026.");
            continue;
        }
        if (date > DateTime.Today)
        {
            Console.WriteLine("Помилка: дата початку не може бути в майбутньому.");
            continue;
        }
        value = date;
        return true;
    }
 }

// Видалення за номером договору зі зсувом ВСІХ паралельних масивів
 static void DeleteStudent(ref bool dirty, bool isAdmin, string[] contracts, string[] surnames, string[] languages,
     int[] levelIds, string[] groups, DateTime[] startDates, int[] paidMonths,
     double[] scores, ref int count)
 {
        if (!RequireAdmin(isAdmin))
            return;

        if (count == 0)
        {
            Console.WriteLine("Сховище порожнє.");
            return;
        }
        int id = ReadInt("Номер договору (число, наприклад 1 для Д-001): ", 1, int.MaxValue);
        string contract = MakeContract(id);
        int index = FindIndexByContract(contracts, count, contract);
        if (index == -1)
        {
            Console.WriteLine($"Договору {contract} немає.");
            return;
        }
        Console.Write($"Видалити договір {contract} ({surnames[index]})? (так/ні): ");
        string answer = Console.ReadLine();
        if (answer == null || answer.Trim().ToLower() != "так")
        {
            Console.WriteLine("Скасовано.");
            return;
        }

        // цикл до count - 1, бо на кожному витку береться i + 1
        for (int i = index; i < count - 1; i++)
        {
            contracts[i] = contracts[i + 1];
            surnames[i] = surnames[i + 1];
            languages[i] = languages[i + 1];
            levelIds[i] = levelIds[i + 1];
            groups[i] = groups[i + 1];
            startDates[i] = startDates[i + 1];
            paidMonths[i] = paidMonths[i + 1];
            scores[i] = scores[i + 1];
        }
        dirty = true;
        count--; // лічильник зменшуємо вже після зсуву

        Console.WriteLine($"Договір {contract} видалено. Лишилося записів: {count}.");
 }
 
// Усі підсумки за один прохід. Скалярні величини віддаються через out,
// а суми по групах накопичуються в масивах groupNames/groupSums/groupCounts
static void Summary(double[] scores, string[] groups, int count,
    out int total, out double average,
    out double max, out int maxIndex, out double min, out int minIndex,
    string[] groupNames, double[] groupSums, int[] groupCounts, out int groupTotal)
 {
    total = count;
    average = 0;
    max = 0;
    maxIndex = -1;
    min = 0;
    minIndex = -1;
    groupTotal = 0;
    if (count == 0)
    {
        return;
    }

    double sum = 0;
    max = scores[0];
    maxIndex = 0;
    min = scores[0];
    minIndex = 0;
    for (int i = 0; i < count; i++)
    {
        sum += scores[i];
        if (scores[i] > max)
        {
            max = scores[i];
            maxIndex = i;
        }
        if (scores[i] < min)
        {
            min = scores[i];
            minIndex = i;
        }

        // шукаємо групу цього запису серед уже знайдених
        int g = -1;
        for (int j = 0; j < groupTotal; j++)
        {
            if (groupNames[j] == groups[i])
            {
                g = j;
                break;
            }
        }
        if (g == -1) // нова група
        {
            g = groupTotal;
            groupNames[g] = groups[i];
            groupSums[g] = 0;
            groupCounts[g] = 0;
            groupTotal++;
        }
        groupSums[g] += scores[i];
        groupCounts[g]++;
    }
    average = sum / count;
 }

static void ShowSummary(bool isAdmin, string[] contracts, string[] surnames, string[] groups,
    double[] scores, int count)
 {
        if (!RequireAdmin(isAdmin))
            return;

        if (count == 0)
        {
            Console.WriteLine("Сховище порожнє, підсумків немає.");
            return;
        }
        // робочі масиви для підсумків по групах
        string[] groupNames = new string[groups.Length];
        double[] groupSums = new double[groups.Length];
        int[] groupCounts = new int[groups.Length];

        Summary(scores, groups, count, out int total, out double average,
            out double max, out int maxIndex, out double min, out int minIndex,
            groupNames, groupSums, groupCounts, out int groupTotal);

        Console.WriteLine($"Записів: {total}");
        Console.WriteLine($"Середній бал: {average:F2}");
        Console.WriteLine($"Найбільший бал: {max:F1} ({contracts[maxIndex]}, {surnames[maxIndex]})");
        Console.WriteLine($"Найменший бал: {min:F1} ({contracts[minIndex]}, {surnames[minIndex]})");

        Console.WriteLine("\nСередній бал по групах:");
        for (int k = 0; k < groupTotal; k++)
        {
            Console.WriteLine($"  {groupNames[k],-8}{groupSums[k] / groupCounts[k],8:F2}  (слухачів: {groupCounts[k]})");
        }
 }
// Додає рівень у довідник: назва унікальна (без урахування регістру)
static void AddLevel(ref bool dirty, bool isAdmin, int[] lvlIds, string[] lvlNames, bool[] lvlActive,
    ref int lvlCount, ref int nextLvlId)
 {
        if (!RequireAdmin(isAdmin))
            return;

        if (lvlCount == lvlIds.Length)
        {
            Console.WriteLine("Довідник заповнений.");
            return;
        }
        string name = ReadText("Назва рівня (наприклад, A1): ", 2, 12, 2);
        for (int i = 0; i < lvlCount; i++)
        {
            if (lvlNames[i].ToLower() == name.ToLower())
            {
                Console.WriteLine("Такий рівень уже є.");
                return;
            }
        }
        lvlIds[lvlCount] = nextLvlId;
        lvlNames[lvlCount] = name;
        lvlActive[lvlCount] = true;
        lvlCount++;
        dirty = true;
        nextLvlId++;
        Console.WriteLine($"Додано рівень «{name}», код {lvlIds[lvlCount - 1]}.");
 }

// Виводить усі позиції довідника з позначкою активності
static void PrintLevels(int[] lvlIds, string[] lvlNames, bool[] lvlActive, int lvlCount)
 {
    if (lvlCount == 0)
    {
        Console.WriteLine("Довідник порожній.");
        return;
    }
    Console.WriteLine($"{"Код",4}  {"Назва",-16}{"Стан",-10}");
    for (int i = 0; i < lvlCount; i++)
    {
        string state = lvlActive[i] ? "активний" : "вимкнений";
        Console.WriteLine($"{lvlIds[i],4}  {lvlNames[i],-16}{state,-10}");
    }
    Console.WriteLine($"\nПозицій: {lvlCount}.");
 }

// Пункт 12: довідник рівнів
static void LevelsMenu(ref bool dirty, bool isAdmin, int[] lvlIds, string[] lvlNames, bool[] lvlActive,
    ref int lvlCount, ref int nextLvlId)
 {
        if (!RequireAdmin(isAdmin))
            return;

        Console.WriteLine("Довідник рівнів:");
        Console.WriteLine("1 - переглянути");
        Console.WriteLine("2 - додати рівень");
        Console.WriteLine("3 - вимкнути або увімкнути рівень");
        int mode = ReadInt("Дія (1-3): ", 1, 3);
        if (mode == 1)
        {
            PrintLevels(lvlIds, lvlNames, lvlActive, lvlCount);
        }
        else if (mode == 2)
        {
            AddLevel(ref dirty, isAdmin, lvlIds, lvlNames, lvlActive, ref lvlCount, ref nextLvlId);
        }
        else
        {
            SwitchLevel(ref dirty, isAdmin, lvlIds, lvlNames, lvlActive, lvlCount);
        }
 }

// Пошук позиції довідника за кодом: індекс або -1
 static int LevelIndex(int[] lvlIds, int lvlCount, int id)
 {
     for (int i = 0; i < lvlCount; i++)
     {
         if (lvlIds[i] == id)
         {
             return i;
         }
     }
     return -1;
 }

// Вимикає або вмикає позицію (не видаляє!), щоб старі записи не втратили назву
 static void SwitchLevel(ref bool dirty, bool isAdmin, int[] lvlIds, string[] lvlNames, bool[] lvlActive, int lvlCount)
 {
        if (!RequireAdmin(isAdmin))
            return;

        if (lvlCount == 0)
        {
            Console.WriteLine("Довідник порожній.");
            return;
        }
        PrintLevels(lvlIds, lvlNames, lvlActive, lvlCount);
        int id = ReadInt("\nКод рівня: ", 1, int.MaxValue);
        int index = LevelIndex(lvlIds, lvlCount, id);
        if (index == -1)
        {
            Console.WriteLine($"Рівня з кодом {id} немає.");
            return;
        }
        dirty = true;
        lvlActive[index] = !lvlActive[index];
        string state = lvlActive[index] ? "увімкнено" : "вимкнено";
        Console.WriteLine($"Рівень «{lvlNames[index]}» {state}.");
 }
 
 // Назва за кодом. Невідомий код -> «(невідома)», а не падіння
 static string LevelName(int[] lvlIds, string[] lvlNames, int lvlCount, int id)
 {
     int index = LevelIndex(lvlIds, lvlCount, id);
     return index == -1 ? "(невідома)" : lvlNames[index];
 }

// Скільки в довіднику активних позицій
 static int CountActive(bool[] lvlActive, int lvlCount)
 {
     int n = 0;
     for (int i = 0; i < lvlCount; i++)
     {
         if (lvlActive[i])
         {
             n++;
         }
     }
     return n;
 }

// Перелік активних рівнів для вибору
 static void PrintLevelChoices(int[] lvlIds, string[] lvlNames, bool[] lvlActive, int lvlCount)
 {
     Console.WriteLine("Доступні рівні:");
     for (int i = 0; i < lvlCount; i++)
     {
         if (lvlActive[i])
         {
             Console.WriteLine($"  {lvlIds[i]} - {lvlNames[i]}");
         }
     }
 }

// Вибір рівня за кодом: код має існувати й бути активним
 static int ChooseLevel(int[] lvlIds, string[] lvlNames, bool[] lvlActive, int lvlCount)
 {
     PrintLevelChoices(lvlIds, lvlNames, lvlActive, lvlCount);
     while (true)
     {
         int code = ReadInt("Код рівня: ", 1, int.MaxValue);
         int index = LevelIndex(lvlIds, lvlCount, code);
         if (index != -1 && lvlActive[index])
         {
             return code;
         }
         Console.WriteLine("Помилка: такого активного рівня немає.");
     }
 }

// Заповнює довідник шістьма рівнями, якщо він порожній
 static void FillSampleLevels(ref bool dirty, bool isAdmin, int[] lvlIds, string[] lvlNames, bool[] lvlActive,
     ref int lvlCount, ref int nextLvlId)
 {
        if (!RequireAdmin(isAdmin))
            return;

        if (lvlCount > 0)
        {
            return;
        }
        string[] names = { "A1", "A2", "B1", "B2", "C1", "C2" };
        for (int i = 0; i < names.Length; i++)
        {
            lvlIds[lvlCount] = nextLvlId;
            lvlNames[lvlCount] = names[i];
            lvlActive[lvlCount] = true;
            lvlCount++;
            dirty = true;
            nextLvlId++;
        }
        Console.WriteLine($"Довідник заповнено: {names.Length} рівнів.");
 }
 
 // Зміна рівня: показує перелік, порожній Enter лишає як було, код має бути активним
 static bool ReadOptionalLevel(int[] lvlIds, string[] lvlNames, bool[] lvlActive,
     int lvlCount, int current, out int levelId)
 {
     PrintLevelChoices(lvlIds, lvlNames, lvlActive, lvlCount);
     string currentName = LevelName(lvlIds, lvlNames, lvlCount, current);
     while (true)
     {
         if (!ReadOptionalInt($"Код рівня [{currentName}]: ", 1, int.MaxValue, out int code))
         {
             levelId = current;
             return false;
         }
         int index = LevelIndex(lvlIds, lvlCount, code);
         if (index == -1 || !lvlActive[index])
         {
             Console.WriteLine("Помилка: такого активного рівня немає.");
             continue;
         }
         levelId = code;
         return true;
     }
 }
 
 // Будує сітку: рядки - позиції довідника, стовпці - місяці початку (0..11).
// mode 1 - кількість слухачів, mode 2 - сума оплачених місяців. Нічого не виводить
static int[,] BuildGrid(int[] levelIds, DateTime[] startDates, int[] paidMonths, int count,
    int[] lvlIds, int lvlCount, int mode)
 {
    int[,] grid = new int[lvlCount, 12];
    for (int k = 0; k < count; k++)
    {
        int row = LevelIndex(lvlIds, lvlCount, levelIds[k]);
        int col = startDates[k].Month - 1; // місяць 1..12 -> індекс 0..11
        if (row >= 0)
        {
            grid[row, col] += (mode == 1 ? 1 : paidMonths[k]);
        }
    }
    return grid;
 }

// Виводить сітку з підсумками по краях і перевіркою
static void PrintPivot(int[,] grid, string[] lvlNames, string title)
 {
    string[] months = { "Січ", "Лют", "Бер", "Кві", "Тра", "Чер",
                        "Лип", "Сер", "Вер", "Жов", "Лис", "Гру" };
    int rows = grid.GetLength(0);
    int cols = grid.GetLength(1);

    Console.WriteLine(title);
    Console.Write($"{"Рівень",-10}");
    for (int j = 0; j < cols; j++)
    {
        Console.Write($"{months[j],5}");
    }
    Console.WriteLine($"{"Разом",7}");
    Console.WriteLine(new string('-', 10 + cols * 5 + 7));

    int[] colTotals = new int[cols]; // підсумки стовпців накопичуються через усю таблицю
    int grandTotal = 0;
    for (int i = 0; i < rows; i++)
    {
        int rowTotal = 0; // для кожного рядка свій
        Console.Write($"{lvlNames[i],-10}");
        for (int j = 0; j < cols; j++)
        {
            Console.Write($"{grid[i, j],5}");
            rowTotal += grid[i, j];
            colTotals[j] += grid[i, j];
        }
        Console.WriteLine($"{rowTotal,7}");
        grandTotal += rowTotal;
    }

    Console.WriteLine(new string('-', 10 + cols * 5 + 7));
    Console.Write($"{"Разом",-10}");
    int sumOfColTotals = 0;
    for (int j = 0; j < cols; j++)
    {
        Console.Write($"{colTotals[j],5}");
        sumOfColTotals += colTotals[j];
    }
    Console.WriteLine($"{grandTotal,7}");

    // перевірка: сума підсумків рядків має дорівнювати сумі підсумків стовпців
    string verdict = grandTotal == sumOfColTotals ? "збігаються" : "НЕ збігаються!";
    Console.WriteLine($"\nПеревірка: сума підсумків рядків = {grandTotal}, " +
                      $"сума підсумків стовпців = {sumOfColTotals}: {verdict}");
 }

// Пункт 6: зведена таблиця, режим обирає користувач. BuildGrid один для обох режимів
static void ShowPivot(int[] levelIds, DateTime[] startDates, int[] paidMonths, int count,
    int[] lvlIds, string[] lvlNames, int lvlCount)
 {
    if (lvlCount == 0)
    {
        Console.WriteLine("Довідник порожній, зведену таблицю будувати нема з чого.");
        return;
    }
    if (count == 0)
    {
        Console.WriteLine("Записів поки немає, таблиця була б порожньою.");
        return;
    }
    Console.WriteLine("Зведена таблиця:");
    Console.WriteLine("1 - кількість слухачів");
    Console.WriteLine("2 - сума оплачених місяців");
    int mode = ReadInt("Режим (1-2): ", 1, 2);

    int[,] grid = BuildGrid(levelIds, startDates, paidMonths, count, lvlIds, lvlCount, mode);
    string title = mode == 1 ? "Кількість слухачів за рівнем і місяцем початку"
        : "Сума оплачених місяців за рівнем і місяцем початку";
    Console.WriteLine();
    PrintPivot(grid, lvlNames, title);
 }
// Нормалізація. Обрізає краї й стискає подвійні пробіли всередині
 static string Normalize(string? input)
 {
     if (input == null)
     {
         return "";
     }
     string result = input.Trim();
     while (result.Contains("  "))
     {
         result = result.Replace("  ", " ");
     }
     return result;
 }  

 // Обрізає задовге значення з "…" і доповнює закоротке пробілами до потрібної ширини
 static string Fit(string value, int width)
 {
     if (value.Length <= width)
     {
         return value.PadRight(width);
     }
     return value.Substring(0, width - 1) + "…";
 }
 
 // Прізвище, мова: літери, пробіли, дефіси й апострофи; щонайменше дві літери
 static bool LooksLikeName(string value)
 {
     int letters = 0;
     for (int i = 0; i < value.Length; i++)
     {
         char c = value[i];
         if (char.IsLetter(c))
         {
             letters++;
         }
         else if (c != ' ' && c != '-' && c != '\'' && c != '’' && c != 'ʼ')
         {
             return false;
         }
     }
     return letters >= 2;
 }

// Група, назва рівня: літери, цифри й дефіс, без пробілів
 static bool LooksLikeCode(string value)
 {
     int useful = 0;
     for (int i = 0; i < value.Length; i++)
     {
         char c = value[i];
         if (char.IsLetterOrDigit(c))
         {
             useful++;
         }
         else if (c != '-')
         {
             return false;
         }
     }
     return useful >= 1;
 }

// Повертає текст помилки або порожній рядок, якщо значення прийнятне.
// kind: 0 - будь-який текст, 1 - ім'я (літери, пробіли, дефіси, апострофи), 2 - код
 static string CheckText(string value, int minLength, int maxLength, int kind)
 {
     if (value.Length < minLength)
     {
         return $"Помилка: введіть не менше {minLength} симв.";
     }
     if (value.Length > maxLength)
     {
         return $"Помилка: не більше {maxLength} символів.";
     }
     if (kind == 3)
        {
            string[] names = value.Split(';');
            if (names.Length > 2) return "Допускається одна або дві мови.";
            for (int i = 0; i < names.Length; i++)
                if (!LooksLikeName(names[i].Trim())) return "Перевірте назву мови.";
        }
        if (kind == 1 && !LooksLikeName(value))
        {
            return "Помилка: лише літери, пробіли, дефіси й апострофи (щонайменше дві літери).";
        }
        if (kind == 2 && !LooksLikeCode(value))
        {
            return "Помилка: лише літери, цифри й дефіс, без пробілів.";
        }
        return "";
 }
 
 // Чи збігається значення із запитом: mode 1 - будь-де, mode 2 - тільки з початку
static bool Matches(string value, string query, int mode)
{
    if (mode == 1)
    {
        return value.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
    }
    return value.StartsWith(query, StringComparison.OrdinalIgnoreCase);
}

// Додає назву поля до переліку збігів
static string AddField(string fields, string name)
{
    return fields.Length == 0 ? name : fields + ", " + name;
}

// Перелік текстових полів запису, де знайшовся запит (порожній рядок - збігів немає)
static string MatchedFields(string contract, string surname, string language,
    string group, string levelName, string query, int mode)
{
    string fields = "";
    if (Matches(contract, query, mode))
    {
        fields = AddField(fields, "договір");
    }
    if (Matches(surname, query, mode))
    {
        fields = AddField(fields, "прізвище");
    }
    if (Matches(language, query, mode))
    {
        fields = AddField(fields, "мова");
    }
    if (Matches(group, query, mode))
    {
        fields = AddField(fields, "група");
    }
    if (Matches(levelName, query, mode))
    {
        fields = AddField(fields, "рівень");
    }
    return fields;
}

// Пошук одного запиту в усіх текстових полях. Поруч із результатом
// зазначено, у яких саме полях був збіг
static void SearchEverywhere(string[] contracts, string[] surnames, string[] languages,
    int[] levelIds, string[] groups, DateTime[] startDates, int[] paidMonths,
    double[] scores, int[] lvlIds, string[] lvlNames, int lvlCount, int count)
 {
    if (count == 0)
    {
        Console.WriteLine("Сховище порожнє.");
        return;
    }
    string query = ReadText("Що шукати: ", 1, 40, 0);
    Console.WriteLine("Де шукати збіг:");
    Console.WriteLine("1 - будь-де в значенні");
    Console.WriteLine("2 - тільки з початку значення");
    int mode = ReadInt("Режим (1-2): ", 1, 2);
    int found = 0;
    for (int i = 0; i < count; i++)
    {
        string levelName = LevelName(lvlIds, lvlNames, lvlCount, levelIds[i]);
        string fields = MatchedFields(contracts[i], surnames[i], languages[i], groups[i],
            levelName, query, mode);
        if (fields.Length > 0)
        {
            if (found == 0)
            {
                PrintHeader();
            }
            PrintRow(contracts, surnames, languages, groups, startDates, paidMonths,
                scores, i, levelName, fields);
            found++;
        }
    }
    if (found == 0)
    {
        Console.WriteLine($"За запитом «{query}» нічого не знайдено.");
    }
    else
    {
        Console.WriteLine($"\nЗнайдено: {found}.");
    }
 }
 static int SymbolCount(string text)
 {
     int count = 0;
     for (int i = 0; i < text.Length; i++)
     {
         if (char.IsSurrogatePair(text, i))
             i++;
         count++;
     }
     return count;
 }

    static void ShowCodes(bool isAdmin)
 {
        if (!RequireAdmin(isAdmin))
            return; 
        Console.Write("Введіть рядок: ");
     string text = Console.ReadLine() ?? "";
     Console.WriteLine("Символ    Код        Unicode    Байтів UTF-8");
     for (int i = 0; i < text.Length; i++)
     {
         // Сурогатна пара відповідає одній кодовій точці.
         int size = char.IsSurrogatePair(text, i) ? 2 : 1;
         string symbol = text.Substring(i, size);
         int code = char.ConvertToUtf32(text, i);
         int bytes = Encoding.UTF8.GetByteCount(symbol);
         string label = symbol == " " ? "[пробіл]" : symbol;
         string unicode = $"U+{code:X4}";
         Console.WriteLine($"{label,-10}{code,-11}{unicode,-11}{bytes}");
         i += size - 1;
     }
     Console.WriteLine($"Символів: {SymbolCount(text)}, байтів UTF-8: {Encoding.UTF8.GetByteCount(text)}");
 }
     static int PasswordHash(string password)
    {
        // Навчальний відбиток залежить від порядку символів.
        int hash = 7; 
        for (int i = 0; i < password.Length; i++) 
            hash = unchecked(hash * 31 + (int)password[i]);
        return hash;
    }

    static string ReadPassword(string prompt)
    {
        Console.Write(prompt);
        string password = "";
        while (true)
        {
            // true вимикає автоматичне відображення клавіші.
            ConsoleKeyInfo key = Console.ReadKey(true);
            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return password;
            }
            if (key.Key == ConsoleKey.Backspace)
            {
                if (password.Length > 0)
                {
                    int length = password.Length;
                    int remove = length >= 2 && char.IsSurrogatePair(password, length - 2) ? 2 : 1;
                    password = password.Substring(0, length - remove);
                    Console.Write("\b \b");
                }
                continue;
            }
            if (char.IsControl(key.KeyChar))
                continue;
            password += key.KeyChar;
            if (!char.IsLowSurrogate(key.KeyChar))
                Console.Write("*");
        }
    }

    static void AddUser(ref bool dirty, string login, int hash, string fullName, string role,
        int[] userIds, string[] logins, int[] hashes,
        string[] fullNames, string[] roles, bool[] userActive, ref int userCount, ref int nextUserId)
    {
        userIds[userCount] = nextUserId;
        logins[userCount] = login;
        hashes[userCount] = hash;
        fullNames[userCount] = fullName;
        roles[userCount] = role;
        userActive[userCount] = true;
        userCount++;
        dirty = true;
        nextUserId++;
    }

    static void CreateFirstAdmin(ref bool dirty, int[] userIds, string[] logins, int[] hashes,
        string[] fullNames, string[] roles, bool[] userActive, ref int userCount, ref int nextUserId)
    {
        if (userCount != 0)
            return;
        Console.WriteLine("Перший запуск. Логін адміністратора: admin");
        while (true)
        {
            string password = ReadPassword("Задайте пароль адміністратора: ");
            if (SymbolCount(password) >= 4)
            {
                AddUser(ref dirty, "admin", PasswordHash(password), "Адміністратор системи", "адміністратор",
                userIds, logins, hashes, fullNames, roles, userActive, ref userCount, ref nextUserId);
                return;
            }
            Console.WriteLine("Потрібно щонайменше 4 символи.");
        }
    }

    static int FindUser(string login, string[] logins, int userCount)
    {
        for (int i = 0; i < userCount; i++)
        {
            if (string.Equals(logins[i], login, StringComparison.OrdinalIgnoreCase))
                return i;
        }
        return -1;
    }

    static int Login(string[] logins, int[] hashes, bool[] userActive, int userCount)
    {
        Console.Write("Логін: ");
        string login = Normalize(Console.ReadLine() ?? "");
        string password = ReadPassword("Пароль: ");
        int index = FindUser(login, logins, userCount);
        // Одна відповідь для невідомого логіна, хибного пароля та неактивного запису.
        if (index >= 0 && userActive[index] && hashes[index] == PasswordHash(password))
            return index;
        Console.WriteLine("Неправильний логін або пароль.");
        return -1;
    }
    static void Register(ref bool dirty, int[] userIds, string[] logins, int[] hashes,
        string[] fullNames, string[] roles, bool[] userActive, ref int userCount, ref int nextUserId)
    {
        if (userCount == userIds.Length)
        {
            Console.WriteLine("Сховище користувачів заповнене.");
            return;
}
        Console.Write("Логін: ");
        string login = Console.ReadLine() ?? "";
        int length = SymbolCount(login);
        if (length < 3 || length > 20)
        {
            Console.WriteLine("Логін має містити від 3 до 20 символів.");
            return;
        }
        for (int i = 0; i < login.Length; i++)
        {
            if (char.IsWhiteSpace(login[i]))
            {
                Console.WriteLine("Логін не може містити пробілів.");
                return;
            }
        }
        // Пошук без урахування регістру не дозволяє створити дублікати.
        if (FindUser(login, logins, userCount) != -1)
        {
            Console.WriteLine("Такий логін уже зайнятий.");
            return;
        }
        string password = ReadPassword("Пароль: ");
        if (SymbolCount(password) < 4)
        {
            Console.WriteLine("Потрібно щонайменше 4 символи.");
            return;
        }
        string name = ReadText("Прізвище та ім'я: ", 2, 40, 1);
        // Під час реєстрації роль задає програма.
        AddUser(ref dirty, login, PasswordHash(password), name, "користувач",
                userIds, logins, hashes, fullNames, roles, userActive, ref userCount, ref nextUserId);
        Console.WriteLine($"Користувача {login} створено.");
    }

    static bool IsAdmin(int currentUser, string[] roles, bool[] userActive, int userCount)
    {
        return currentUser >= 0 && currentUser < userCount
            && userActive[currentUser] && roles[currentUser] == "адміністратор";
    }

    static bool RequireAdmin(bool isAdmin)
    {
        if (isAdmin)
            return true;
        Console.WriteLine("Доступ заборонено. Потрібні права адміністратора.");
        return false;
    }

    static void ChangePassword(ref bool dirty, int currentUser, int[] hashes, bool[] userActive, int userCount)
    {
        if (currentUser < 0 || currentUser >= userCount || !userActive[currentUser])
        {
            Console.WriteLine("Спочатку увійдіть.");
            return;
        }
        string oldPassword = ReadPassword("Поточний пароль: ");
        if (PasswordHash(oldPassword) != hashes[currentUser])
        {
            Console.WriteLine("Неправильний поточний пароль.");
            return;
        }
        string password = ReadPassword("Новий пароль: ");
        if (SymbolCount(password) < 4)
        {
            Console.WriteLine("Потрібно щонайменше 4 символи.");
            return;
        }
        string repeat = ReadPassword("Повторіть новий пароль: ");
        if (password != repeat)
        {
            Console.WriteLine("Нові паролі не збігаються.");
            return;
        }
        int newHash = PasswordHash(password);
        if (hashes[currentUser] != newHash) dirty = true;
        hashes[currentUser] = newHash;
        Console.WriteLine("Пароль змінено.");
    }

    static string PathTo(string name)
    {
        return Path.Combine(AppContext.BaseDirectory, name);
    }

    static void ShowPaths()
    {
        Console.WriteLine("Файли мовних курсів:");
        Console.WriteLine(PathTo("categories.txt"));
        Console.WriteLine(PathTo("records.txt"));
        Console.WriteLine(PathTo("users.txt"));
    }

    // Екрануємо роздільник у текстових полях TXT.
    static string Pack(string value)
    {
        return value.Replace("%", "%25").Replace(";", "%3B");
    }

    static string StudentLine(string contract, string surname, string language, int levelId,
        string group, DateTime date, int months, double score)
    {
        return contract + ";" + surname + ";" + Pack(language) + ";" + levelId + ";" + group
            + ";" + date.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)
            + ";" + months + ";" + score.ToString(CultureInfo.InvariantCulture);
    }

    static bool SaveAll(string[] contracts, string[] surnames, string[] languages,
        int[] levelIds, string[] groups, DateTime[] startDates, int[] paidMonths, double[] scores,
        int count, int[] lvlIds, string[] lvlNames, bool[] lvlActive, int lvlCount,
        int[] userIds, string[] logins, int[] hashes, string[] fullNames, string[] roles,
        bool[] userActive, int userCount)
    {
        // Записуємо тільки заповнені елементи масивів.
        string[] levels = new string[lvlCount];
        string[] records = new string[count];
        string[] users = new string[userCount];
        for (int i = 0; i < lvlCount; i++)
            levels[i] = lvlIds[i] + ";" + lvlNames[i] + ";" + lvlActive[i];
        for (int i = 0; i < count; i++)
            records[i] = StudentLine(contracts[i], surnames[i], languages[i], levelIds[i],
                groups[i], startDates[i], paidMonths[i], scores[i]);
        for (int i = 0; i < userCount; i++)
        {
            // У файлі зберігається числовий відбиток пароля.
            users[i] = userIds[i] + ";" + Pack(logins[i]) + ";" + hashes[i]
                + ";" + fullNames[i] + ";" + roles[i] + ";" + userActive[i];
        }
        try
        {
            File.WriteAllLines(PathTo("categories.txt"), levels, Encoding.UTF8);
            File.WriteAllLines(PathTo("records.txt"), records, Encoding.UTF8);
            File.WriteAllLines(PathTo("users.txt"), users, Encoding.UTF8);
            Console.WriteLine($"Збережено рівнів: {lvlCount}, слухачів: {count}, користувачів: {userCount}.");
            return true;
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("Немає дозволу на запис файлів.");
        }
        catch (IOException e)
        {
            Console.WriteLine($"Не вдалося завершити збереження: {e.Message}");
        }
        return false;
    }

    static string Unpack(string value)
    {
        return value.Replace("%3B", ";").Replace("%25", "%");
    }

    static string[] ReadData(string name)
    {
        string path = PathTo(name);
        if (File.Exists(path))
            return File.ReadAllLines(path, Encoding.UTF8);
        Console.WriteLine($"Файл {name} не знайдено. Починаємо з порожнього сховища.");
        return new string[0];
    }

    static bool ValidId(string text, out int id)
    {
        return int.TryParse(text, out id) && id > 0 && id < int.MaxValue - 100;
    }

    static void LoadLevels(string[] lines, int[] ids, string[] names, bool[] active,
        ref int count, ref int nextId)
    {
        count = 0;
        nextId = 1;
        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i].Trim() == "") continue;
            if (count == ids.Length)
            {
                Console.WriteLine("Довідник заповнено.");
                break;
            }
            string[] p = lines[i].Split(';');
            if (p.Length != 3 || !ValidId(p[0], out int id)
                || CheckText(p[1], 2, 12, 2) != "" || !bool.TryParse(p[2], out bool state)
                || LevelIndex(ids, count, id) >= 0) continue;
            bool duplicate = false;
            for (int j = 0; j < count; j++)
                if (string.Equals(names[j], p[1], StringComparison.OrdinalIgnoreCase)) duplicate = true;
            if (duplicate) continue;
            ids[count] = id;
            names[count] = p[1];
            active[count] = state;
            count++;
            nextId = Math.Max(nextId, id + 1);
        }
    }

    // Спільна перевірка полів перед записом у паралельні масиви.
    static string StudentError(string[] p, int[] lvlIds, int lvlCount, out int id,
        out int level, out DateTime date, out int months, out double score)
    {
        id = level = months = 0;
        date = DateTime.MinValue;
        score = 0;
        if (p.Length != 8) return "очікується 8 полів";
        if (!p[0].StartsWith("Д-") || !ValidId(p[0].Substring(2), out id)
            || p[0] != MakeContract(id)) return "неправильний номер договору";
        if (CheckText(p[1], 2, 40, 1) != "") return "неправильне прізвище";
        if (CheckText(p[2], 2, 40, 3) != "") return "неправильна мова";
        if (!int.TryParse(p[3], out level) || LevelIndex(lvlIds, lvlCount, level) < 0)
            return "невідомий код рівня";
        if (CheckText(p[4], 1, 10, 2) != "") return "неправильна група";
        if (!DateTime.TryParseExact(p[5], "dd.MM.yyyy", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out date) || date > DateTime.Today) return "неправильна дата";
        if (!int.TryParse(p[6], out months) || months < 0 || months > 24)
            return "неправильна кількість місяців";
        if (!double.TryParse(p[7], NumberStyles.Float, CultureInfo.InvariantCulture,
            out score) || !double.IsFinite(score) || score < 0 || score > 100)
            return "неправильний бал";
        return "";
    }

    static void LoadRecords(string[] lines, string[] contracts, string[] surnames,
        string[] languages, int[] levelIds, string[] groups, DateTime[] startDates,
        int[] paidMonths, double[] scores, int[] lvlIds, int lvlCount, ref int count, ref int nextId)
    {
        // Повторне читання не повинно подвоювати записи.
        count = 0;
        nextId = 1;
        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i].Trim() == "") continue;
            if (count == contracts.Length)
            {
                Console.WriteLine("Сховище слухачів заповнено.");
                break;
            }
            string[] p = lines[i].Split(';');
            if (p.Length == 8) p[2] = Unpack(p[2]);
            string error = StudentError(p, lvlIds, lvlCount, out int id, out int level,
                out DateTime date, out int months, out double score);
            if (error == "" && FindIndexByContract(contracts, count, p[0]) >= 0)
                error = "повтор договору";
            if (error != "")
            {
                Console.WriteLine($"records.txt, рядок {i + 1}: {error}.");
                continue;
            }
            contracts[count] = p[0];
            surnames[count] = p[1];
            languages[count] = p[2];
            levelIds[count] = level;
            groups[count] = p[4];
            startDates[count] = date;
            paidMonths[count] = months;
            scores[count] = score;
            count++;
            nextId = Math.Max(nextId, id + 1);
        }
    }

    static void LoadUsers(string[] lines, int[] ids, string[] logins, int[] hashes,
        string[] names, string[] roles, bool[] active, ref int count, ref int nextId)
    {
        count = 0;
        nextId = 1;
        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i].Trim() == "") continue;
            if (count == ids.Length)
            {
                Console.WriteLine("Сховище користувачів заповнено.");
                break;
            }
            string[] p = lines[i].Split(';');
            if (p.Length != 6 || !ValidId(p[0], out int id) || !int.TryParse(p[2], out int hash)
                || CheckText(p[3], 2, 40, 1) != "" || !bool.TryParse(p[5], out bool state)
                || (p[4] != "користувач" && p[4] != "адміністратор")) continue;
            string login = Unpack(p[1]);
            bool invalid = SymbolCount(login) < 3 || SymbolCount(login) > 20
                || FindUser(login, logins, count) >= 0;
            for (int j = 0; j < login.Length; j++)
                if (char.IsWhiteSpace(login[j])) invalid = true;
            for (int j = 0; j < count; j++)
                if (ids[j] == id) invalid = true;
            if (invalid) continue;
            ids[count] = id;
            logins[count] = login;
            hashes[count] = hash;
            names[count] = p[3];
            roles[count] = p[4];
            active[count] = state;
            count++;
            nextId = Math.Max(nextId, id + 1);
        }
    }

    static bool LoadAll(string[] contracts, string[] surnames, string[] languages,
        int[] levelIds, string[] groups, DateTime[] startDates, int[] paidMonths, double[] scores,
        ref int count, ref int nextId, int[] lvlIds, string[] lvlNames, bool[] lvlActive, ref int lvlCount, ref int nextLvlId,
        int[] userIds, string[] logins, int[] hashes, string[] fullNames, string[] roles,
        bool[] userActive, ref int userCount, ref int nextUserId)
    {
        try
        {
            // Спочатку читаємо всі файли. При помилці читання масиви не зміняться.
            string[] levels = ReadData("categories.txt");
            string[] records = ReadData("records.txt");
            string[] users = ReadData("users.txt");
            LoadLevels(levels, lvlIds, lvlNames, lvlActive, ref lvlCount, ref nextLvlId);
            LoadRecords(records, contracts, surnames, languages, levelIds, groups,
                startDates, paidMonths, scores, lvlIds, lvlCount, ref count, ref nextId);
            LoadUsers(users, userIds, logins, hashes, fullNames, roles, userActive,
                ref userCount, ref nextUserId);
            Console.WriteLine($"Завантажено рівнів: {lvlCount}, слухачів: {count}, користувачів: {userCount}.");
            return true;
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("Немає дозволу на читання файлів.");
        }
        catch (IOException e)
        {
            Console.WriteLine($"Не вдалося завантажити: {e.Message}");
        }
        return false;
    }

    const char Separator = ';';

    static string Escape(string value)
    {
        // Спочатку подвоюємо внутрішні лапки, потім додаємо зовнішні.
        if (value.Contains(Separator) || value.Contains('"')
            || value.Contains('\n') || value.Contains('\r'))
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        return value;
    }

    static string CsvHeader()
    {
        return string.Join(Separator, "Договір", "Прізвище", "Мова", "Код рівня",
            "Група", "Дата початку", "Оплачено місяців", "Бал");
    }

    static void ExportCsv(bool isAdmin, string[] contracts, string[] surnames,
        string[] languages, int[] levelIds, string[] groups, DateTime[] startDates,
        int[] paidMonths, double[] scores, int count)
    {
        if (!RequireAdmin(isAdmin)) return;
        string path = PathTo("records.csv");
        string[] lines = new string[count + 1];
        lines[0] = CsvHeader();
        for (int i = 0; i < count; i++)
        {
            lines[i + 1] = string.Join(Separator, Escape(contracts[i]), Escape(surnames[i]),
                Escape(languages[i]), levelIds[i].ToString(), Escape(groups[i]),
                startDates[i].ToString("dd.MM.yyyy", CultureInfo.InvariantCulture),
                paidMonths[i].ToString(), scores[i].ToString(CultureInfo.InvariantCulture));
        }
        try
        {
            File.WriteAllLines(path, lines, Encoding.UTF8);
            Console.WriteLine($"Експортовано записів: {count}. Файл: {path}");
        }
        catch (DirectoryNotFoundException)
        {
            Console.WriteLine("Папку для експорту не знайдено.");
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("Немає прав на запис CSV.");
        }
        catch (IOException e)
        {
            CsvError(e);
        }
    }

    static void CsvError(IOException e)
    {
        int code = e.HResult & 65535;
        if (code == 32 || code == 33)
            Console.WriteLine("Файл зайнятий іншою програмою. Закрийте його й повторіть.");
        else
            Console.WriteLine($"Помилка роботи з CSV: {e.Message}");
    }

    // Зчитуємо рівно вісім полів. Усередині лапок роздільник є частиною тексту.
    static string SplitCsv(string line, string[] fields)
    {
        int column = 0;
        string value = "";
        bool quoted = false;
        bool closed = false;
        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];
            if (quoted)
            {
                if (c != '"') value += c;
                else if (i + 1 < line.Length && line[i + 1] == '"')
                {
                    value += '"';
                    i++;
                }
                else
                {
                    quoted = false;
                    closed = true;
                }
            }
            else if (c == Separator)
            {
                if (column >= fields.Length - 1) return "забагато полів";
                fields[column++] = value;
                value = "";
                closed = false;
            }
            else if (closed) return "текст після лапок";
            else if (c == '"')
            {
                if (value != "") return "зайві лапки";
                quoted = true;
            }
            else value += c;
        }
        if (quoted) return "незакриті лапки";
        if (column != fields.Length - 1) return $"полів {column + 1} замість 8";
        fields[column] = value;
        return "";
    }

    static void ImportCsv(bool isAdmin, string[] contracts, string[] surnames, string[] languages,
        int[] levelIds, string[] groups, DateTime[] startDates, int[] paidMonths, double[] scores,
        int[] lvlIds, int lvlCount, ref int count, ref int nextId, ref bool dirty)
    {
        if (!RequireAdmin(isAdmin)) return;
        Console.Write("Шлях до CSV (Enter - records.csv): ");
        string name = (Console.ReadLine() ?? "").Trim().Trim('"');
        string path = PathTo(name == "" ? "records.csv" : name);
        int mode = ReadInt("1 - додати, 2 - замінити слухачів, 0 - скасувати: ", 0, 2);
        if (mode == 0) return;
        string[] lines;
        try
        {
            lines = File.ReadAllLines(path, Encoding.UTF8);
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Файл CSV не знайдено.");
            return;
        }
        catch (DirectoryNotFoundException)
        {
            Console.WriteLine("Папку з CSV не знайдено.");
            return;
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("Немає прав на читання CSV.");
            return;
        }
        catch (IOException e)
        {
            CsvError(e);
            return;
        }

        int read = 0, accepted = 0, overflow = 0;
        // Лише перший коректний рядок починає заміну. Порожній файл не стирає даних.
        int used = mode == 2 ? 0 : count;
        int next = mode == 2 ? 1 : nextId;
        bool first = true;
        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i].Trim() == "") continue;
            string[] p = new string[8];
            string error = SplitCsv(lines[i], p);
            // Перший запис файлу без заголовка також має пройти перевірку.
            if (first)
            {
                first = false;
                if (error == "" && string.Join(Separator, p) == CsvHeader()) continue;
            }
            read++;
            int id = 0, level = 0, months = 0;
            DateTime date = DateTime.MinValue;
            double score = 0;
            if (error == "")
                error = StudentError(p, lvlIds, lvlCount, out id, out level, out date, out months, out score);
            if (error == "" && FindIndexByContract(contracts, used, p[0]) >= 0)
                error = "повтор договору";
            if (error == "" && used == contracts.Length)
            {
                error = "немає місця";
                overflow++;
            }
            if (error != "")
            {
                Console.WriteLine($"Рядок {i + 1}: {error}.");
                continue;
            }
            contracts[used] = p[0];
            surnames[used] = p[1];
            languages[used] = p[2];
            levelIds[used] = level;
            groups[used] = p[4].ToUpper();
            startDates[used] = date;
            paidMonths[used] = months;
            scores[used] = score;
            used++;
            accepted++;
            next = Math.Max(next, id + 1);
            dirty = true;
        }
        if (accepted > 0)
        {
            count = used;
            nextId = next;
        }
        else Console.WriteLine("Сховище не змінено.");
        Console.WriteLine($"Не вмістилося: {overflow}.");
        Console.WriteLine($"Прочитано: {read}. Прийнято: {accepted}. Відкинуто: {read - accepted}.");
    }
}
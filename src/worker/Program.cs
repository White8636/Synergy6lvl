using System.Globalization;
using System.Text;

internal static class Program
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        if (args.Any(arg => arg.Equals("--self-test", StringComparison.OrdinalIgnoreCase)))
        {
            RunSelfTests();
            return;
        }

        Console.WriteLine("Программа учёта работников — класс WORKER");
        Console.WriteLine("----------------------------------------");

        int count = ReadInt("Введите количество работников: ", 1, 500);
        List<WORKER> workers = new();

        for (int i = 0; i < count; i++)
        {
            Console.WriteLine();
            Console.WriteLine($"Работник №{i + 1}");

            string surname = ReadRequired("Фамилия и инициалы: ");
            string position = ReadRequired("Должность: ");
            decimal salary = ReadDecimal("Зарплата: ");
            int hireYear = ReadInt(
                $"Год поступления (1900–{DateTime.Now.Year}): ",
                1900,
                DateTime.Now.Year);

            workers.Add(new WORKER(surname, position, salary, hireYear));
        }

        Console.WriteLine();
        int minimumExperience = ReadInt("Введите минимальный стаж в годах: ", 0, 200);

        List<WORKER> result = workers
            .Where(worker => worker.HasExperienceGreaterThan(minimumExperience))
            .ToList();

        Console.WriteLine();
        Console.WriteLine($"Работники со стажем более {minimumExperience} лет:");

        if (result.Count == 0)
        {
            Console.WriteLine("Работников с таким стажем не найдено.");
            return;
        }

        foreach (WORKER worker in result)
        {
            Console.WriteLine(
                $"{worker.SurnameAndInitials} — {worker.Position}; " +
                $"стаж: {worker.GetExperienceYears()} лет; " +
                $"зарплата: {worker.Salary.ToString("N2", CultureInfo.CurrentCulture)}");
        }
    }

    private static string ReadRequired(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? value = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(value))
            {
                return value.Trim();
            }

            Console.WriteLine("Поле не должно быть пустым. Повторите ввод.");
        }
    }

    private static int ReadInt(string prompt, int minimum, int maximum)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value)
                && value >= minimum
                && value <= maximum)
            {
                return value;
            }

            Console.WriteLine($"Введите целое число от {minimum} до {maximum}.");
        }
    }

    private static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            string normalized = (input ?? string.Empty)
                .Trim()
                .Replace(" ", string.Empty)
                .Replace("\u00A0", string.Empty)
                .Replace(',', '.');

            if (decimal.TryParse(
                    normalized,
                    NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture,
                    out decimal value)
                && value >= 0m)
            {
                return value;
            }

            Console.WriteLine("Введите неотрицательное число, например 45000 или 45000,50.");
        }
    }

    private static void RunSelfTests()
    {
        int passed = 0;

        void Check(bool condition, string description)
        {
            if (!condition)
            {
                throw new InvalidOperationException($"ТЕСТ НЕ ПРОЙДЕН: {description}");
            }

            passed++;
            Console.WriteLine($"[OK] {description}");
        }

        WORKER worker = new("Иванов И.И.", "Мастер", 80000m, 2010);

        Check(worker.GetExperienceYears(2026) == 16, "расчёт стажа по годам");
        Check(worker.HasExperienceGreaterThan(15, 2026), "стаж строго больше порога");
        Check(!worker.HasExperienceGreaterThan(16, 2026), "равенство порогу не проходит фильтр");

        worker.ChangeData("Петров П.П.", "Технолог", 90000m, 2018);
        Check(worker.SurnameAndInitials == "Петров П.П." && worker.GetExperienceYears(2026) == 8,
            "изменение всех полей работника");

        WORKER defaultWorker = new();
        Check(!string.IsNullOrWhiteSpace(defaultWorker.SurnameAndInitials),
            "конструктор по умолчанию");

        bool rejectedNegativeSalary = false;
        try
        {
            _ = new WORKER("Сидоров С.С.", "Мастер", -1m, 2020);
        }
        catch (ArgumentOutOfRangeException)
        {
            rejectedNegativeSalary = true;
        }

        Check(rejectedNegativeSalary, "отрицательная зарплата отклоняется");

        bool rejectedFutureYear = false;
        try
        {
            _ = new WORKER("Сидоров С.С.", "Мастер", 50000m, DateTime.Now.Year + 1);
        }
        catch (ArgumentOutOfRangeException)
        {
            rejectedFutureYear = true;
        }

        Check(rejectedFutureYear, "год поступления из будущего отклоняется");

        List<WORKER> shortExperience = new()
        {
            new WORKER("Кузнецов К.К.", "Мастер", 50000m, DateTime.Now.Year - 2)
        };

        Check(!shortExperience.Any(w => w.HasExperienceGreaterThan(5)),
            "пустой результат фильтрации обрабатывается корректно");

        Console.WriteLine();
        Console.WriteLine($"Самопроверка завершена: {passed}/8 тестов пройдены.");
    }
}

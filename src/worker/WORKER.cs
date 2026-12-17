using System;

public sealed class WORKER
{
    private string _surnameAndInitials;
    private string _position;
    private decimal _salary;
    private int _hireYear;

    public string SurnameAndInitials => _surnameAndInitials;
    public string Position => _position;
    public decimal Salary => _salary;
    public int HireYear => _hireYear;

    public WORKER()
        : this("Не указано", "Не указана", 0m, DateTime.Now.Year)
    {
    }

    public WORKER(string surnameAndInitials, string position, decimal salary, int hireYear)
    {
        _surnameAndInitials = ValidateRequired(surnameAndInitials, nameof(surnameAndInitials));
        _position = ValidateRequired(position, nameof(position));
        _salary = ValidateSalary(salary);
        _hireYear = ValidateHireYear(hireYear);
    }

    public WORKER(string surnameAndInitials, string position)
        : this(surnameAndInitials, position, 0m, DateTime.Now.Year)
    {
    }

    public WORKER(string surnameAndInitials, decimal salary, int hireYear)
        : this(surnameAndInitials, "Не указана", salary, hireYear)
    {
    }

    public void ChangeData(string surnameAndInitials, string position, decimal salary, int hireYear)
    {
        // Сначала проверяем все значения, затем меняем состояние объекта.
        string checkedSurname = ValidateRequired(surnameAndInitials, nameof(surnameAndInitials));
        string checkedPosition = ValidateRequired(position, nameof(position));
        decimal checkedSalary = ValidateSalary(salary);
        int checkedHireYear = ValidateHireYear(hireYear);

        _surnameAndInitials = checkedSurname;
        _position = checkedPosition;
        _salary = checkedSalary;
        _hireYear = checkedHireYear;
    }

    public void ChangePosition(string position)
    {
        _position = ValidateRequired(position, nameof(position));
    }

    public void ChangeSalary(decimal salary)
    {
        _salary = ValidateSalary(salary);
    }

    public void ChangeHireYear(int hireYear)
    {
        _hireYear = ValidateHireYear(hireYear);
    }

    public int GetExperienceYears(int? currentYear = null)
    {
        int year = currentYear ?? DateTime.Now.Year;

        if (year < _hireYear)
        {
            throw new ArgumentOutOfRangeException(
                nameof(currentYear),
                "Год расчёта не может быть меньше года поступления на работу.");
        }

        return year - _hireYear;
    }

    public bool HasExperienceGreaterThan(int minimumYears, int? currentYear = null)
    {
        if (minimumYears < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(minimumYears),
                "Минимальный стаж не может быть отрицательным.");
        }

        return GetExperienceYears(currentYear) > minimumYears;
    }

    public void Display()
    {
        Console.WriteLine(
            $"{SurnameAndInitials}; должность: {Position}; зарплата: {Salary:N2}; " +
            $"год поступления: {HireYear}; стаж: {GetExperienceYears()} лет");
    }

    private static string ValidateRequired(string value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Значение не должно быть пустым.", parameterName);
        }

        return value.Trim();
    }

    private static decimal ValidateSalary(decimal salary)
    {
        if (salary < 0m)
        {
            throw new ArgumentOutOfRangeException(
                nameof(salary),
                "Зарплата не может быть отрицательной.");
        }

        return salary;
    }

    private static int ValidateHireYear(int hireYear)
    {
        if (hireYear < 1900 || hireYear > DateTime.Now.Year)
        {
            throw new ArgumentOutOfRangeException(
                nameof(hireYear),
                $"Год поступления должен быть в диапазоне 1900–{DateTime.Now.Year}.");
        }

        return hireYear;
    }

    // Финализатор добавлен для соответствия формулировке учебного задания.
    // Класс не владеет неуправляемыми ресурсами, поэтому освобождать здесь нечего.
    ~WORKER()
    {
    }
}

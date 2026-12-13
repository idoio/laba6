using PracticalWork6.Logic.BankServices;

namespace PracticalWork6.Logic.Employees;

/// <summary>
/// Базовый абстрактный класс сотрудника.
/// В паттерне "Декоратор" это КОМПОНЕНТ.
/// </summary>
public abstract class Employee
{
    public string Name { get; set; }
    public double BaseSalary { get; set; }

    /// <summary>
    /// Стратегия банковского обслуживания.
    /// Ключевое слово тут — её можно ЗАМЕНИТЬ в любой момент ("на лету").
    /// </summary>
    public IBankService? BankService { get; set; }

    protected Employee(string name, double baseSalary)
    {
        Name = name;
        BaseSalary = baseSalary;
    }

    /// <summary>
    /// Текст для отображения в списке сотрудников.
    /// Виртуальный GetInfo() даёт уже декорированное описание.
    /// </summary>
    public override string ToString() => $"{Name} — {GetInfo()}";

    /// <summary>
    /// Возвращает название должности. Переопределяется в наследниках,
    /// а декораторы расширяют эту строку.
    /// </summary>
    public abstract string GetInfo();

    /// <summary>
    /// Расчёт зарплаты к выплате. Делегируем стратегии — сами комиссию не считаем.
    /// </summary>
    public double CalculateSalary()
    {
        if (BankService is null)
            throw new InvalidOperationException("Не выбран банковский сервис.");

        return BankService.CalculateSalary(BaseSalary);
    }
}

using PracticalWork6.Logic.BankServices;

namespace PracticalWork6.Logic.Employees;

/// <summary>
/// Базовый абстрактный класс сотрудника.
/// В паттерне "Декоратор" это КОМПОНЕНТ.
/// </summary>
public abstract class Employee
{
    /// <summary>
    /// Имя сотрудника.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Базовая зарплата (до вычета комиссии банка).
    /// </summary>
    public double BaseSalary { get; set; }

    /// <summary>
    /// Стратегия банковского обслуживания.
    /// Ключевое слово тут — её можно ЗАМЕНИТЬ в любой момент ("на лету").
    /// </summary>
    public IBankService? BankService { get; set; }

    /// <summary>
    /// Конструктор базового сотрудника.
    /// </summary>
    /// <param name="name">Имя сотрудника</param>
    /// <param name="baseSalary">Базовая зарплата</param>
    protected Employee(string name, double baseSalary)
    {
        Name = name;
        BaseSalary = baseSalary;
    }

    /// <summary>
    /// Текст для отображения в списке сотрудников.
    /// Виртуальный GetInfo() даёт уже декорированное описание.
    /// </summary>
    /// <returns>Строка для отображения в ListBox</returns>
    public override string ToString() => $"{Name} — {GetInfo()}";

    /// <summary>
    /// Возвращает название должности. Переопределяется в наследниках,
    /// а декораторы расширяют эту строку.
    /// </summary>
    /// <returns>Название должности с учётом декораторов</returns>
    public abstract string GetInfo();

    /// <summary>
    /// Расчёт зарплаты к выплате. Делегируем стратегии — сами комиссию не считаем.
    /// </summary>
    /// <returns>Сумма к выплате после вычета комиссии</returns>
    /// <exception cref="InvalidOperationException">
    /// Бросается, если банковский сервис не выбран.
    /// </exception>
    public double CalculateSalary()
    {
        if (BankService is null)
            throw new InvalidOperationException("Не выбран банковский сервис.");

        return BankService.CalculateSalary(BaseSalary);
    }
}
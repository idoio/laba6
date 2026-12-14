namespace PracticalWork6.Logic.Employees;

/// <summary>
/// Сотрудник-менеджер.
/// </summary>
public class Manager : Employee
{
    /// <summary>
    /// Конструктор менеджера
    /// </summary>
    /// <param name="name">Имя сотрудника</param>
    /// <param name="baseSalary">Базовая зарплата</param>
    public Manager(string name, double baseSalary) : base(name, baseSalary) { }

    /// <summary>
    /// Название должности без учёта декораторов
    /// </summary>
    public override string PositionName => "Менеджер";

    /// <summary>
    /// Возвращает название должности
    /// </summary>
    /// <returns>Строка с названием должности</returns>
    public override string GetInfo() => PositionName;
}
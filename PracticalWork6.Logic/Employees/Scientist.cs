namespace PracticalWork6.Logic.Employees;

/// <summary>
/// Сотрудник-учёный.
/// </summary>
public class Scientist : Employee
{
    /// <summary>
    /// Конструктор учёного
    /// </summary>
    /// <param name="name">Имя сотрудника</param>
    /// <param name="baseSalary">Базовая зарплата</param>
    public Scientist(string name, double baseSalary) : base(name, baseSalary) { }

    /// <summary>
    /// Название должности без учёта декораторов
    /// </summary>
    public override string PositionName => "Учёный";

    /// <summary>
    /// Возвращает название должности
    /// </summary>
    /// <returns>Строка с названием должности</returns>
    public override string GetInfo() => PositionName;
}
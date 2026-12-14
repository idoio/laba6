namespace PracticalWork6.Logic.Employees;

/// <summary>
/// Сотрудник-инженер.
/// </summary>
public class Engineer : Employee
{
    /// <summary>
    /// Конструктор инженера
    /// </summary>
    /// <param name="name">Имя сотрудника</param>
    /// <param name="baseSalary">Базовая зарплата</param>
    public Engineer(string name, double baseSalary) : base(name, baseSalary) { }

    /// <summary>
    /// Название должности без учёта декораторов
    /// </summary>
    public override string PositionName => "Инженер";

    /// <summary>
    /// Возвращает название должности
    /// </summary>
    /// <returns>Строка с названием должности</returns>
    public override string GetInfo() => PositionName;
}
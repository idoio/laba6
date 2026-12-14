using PracticalWork6.Logic.Employees;

namespace PracticalWork6.Logic.Decorators;

/// <summary>
/// Базовый ДЕКОРАТОР. Наследует Employee и оборачивает другой Employee.
/// Сам по себе ничего не добавляет — этим занимаются конкретные декораторы.
/// </summary>
public abstract class EmployeeDecorator : Employee
{
    /// <summary>
    /// Оборачиваемый сотрудник (композиция).
    /// </summary>
    protected Employee WrappedEmployee { get; }

    /// <summary>
    /// Доступ к оборачиваемому сотруднику для обхода цепочки декораторов
    /// (например, при сохранении в БД).
    /// </summary>
    public Employee Inner => WrappedEmployee;

    /// <summary>
    /// Конструктор базового декоратора.
    /// </summary>
    /// <param name="employee">Сотрудник, которого нужно обернуть</param>
    protected EmployeeDecorator(Employee employee)
        : base(employee.Name, employee.BaseSalary)
    {
        WrappedEmployee = employee;
        BankService = employee.BankService;
        Id = employee.Id;
    }

    /// <summary>
    /// Должность берём у самого внутреннего сотрудника.
    /// </summary>
    public override string PositionName => WrappedEmployee.PositionName;

    /// <summary>
    /// По умолчанию просто делегируем вызов внутрь.
    /// Конкретные декораторы переопределят и дополнят.
    /// </summary>
    public override string GetInfo() => WrappedEmployee.GetInfo();
}

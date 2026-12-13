namespace PracticalWork6.Logic.Employees;

public class Manager : Employee
{
    public Manager(string name, double baseSalary) : base(name, baseSalary) { }

    public override string GetInfo()
    {
        // TODO: уникальная логика менеджера будет добавлена позже
        return "Manager";
    }
}

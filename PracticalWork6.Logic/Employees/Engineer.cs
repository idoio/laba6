namespace PracticalWork6.Logic.Employees;

public class Engineer : Employee
{
    public Engineer(string name, double baseSalary) : base(name, baseSalary) { }

    public override string GetInfo()
    {
        // TODO: уникальная логика инженера будет добавлена позже (по заданию)
        return "Engineer";
    }
}

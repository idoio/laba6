namespace PracticalWork6.Logic.Employees;

public class Scientist : Employee
{
    public Scientist(string name, double baseSalary) : base(name, baseSalary) { }

    public override string GetInfo()
    {
        // TODO: уникальная логика учёного будет добавлена позже
        return "Scientist";
    }
}

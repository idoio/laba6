using PracticalWork6.Logic.Employees;

namespace PracticalWork6.Logic.Decorators;

/// <summary>
/// Конкретный декоратор: учёная степень.
/// </summary>
public class AcademicDegree : EmployeeDecorator
{
    public string DissertationTitle { get; set; } // тема диссертации
    public int Year { get; set; }                 // год защиты
    public string ScienceArea { get; set; }       // область наук

    public AcademicDegree(
        Employee employee,
        string dissertationTitle,
        int year,
        string scienceArea)
        : base(employee)
    {
        DissertationTitle = dissertationTitle;
        Year = year;
        ScienceArea = scienceArea;
    }

    public override string GetInfo()
        => $"{base.GetInfo()} | Учёная степень по {ScienceArea}, диссертация \"{DissertationTitle}\", защита {Year} г.";
}

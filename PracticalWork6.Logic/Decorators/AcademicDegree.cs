using PracticalWork6.Logic.Employees;

namespace PracticalWork6.Logic.Decorators;

/// <summary>
/// Конкретный декоратор: добавляет информацию об учёной степени.
/// </summary>
public class AcademicDegree : EmployeeDecorator
{
    /// <summary>Тема диссертационной работы</summary>
    public string DissertationTitle { get; set; }

    /// <summary>Год защиты диссертации</summary>
    public int Year { get; set; }

    /// <summary>Область наук</summary>
    public string ScienceArea { get; set; }

    /// <summary>
    /// Конструктор декоратора учёной степени
    /// </summary>
    /// <param name="employee">Сотрудник, которого нужно обернуть</param>
    /// <param name="dissertationTitle">Тема диссертации</param>
    /// <param name="year">Год защиты</param>
    /// <param name="scienceArea">Область наук</param>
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

    /// <summary>
    /// Пересобирает цепочку декораторов поверх нового базового сотрудника.
    /// </summary>
    /// <param name="newBase">Новый базовый сотрудник (например, после смены должности)</param>
    /// <returns>Новый экземпляр декоратора с обновлённой цепочкой</returns>
    public override Employee Rebase(Employee newBase)
        => new AcademicDegree(WrappedEmployee.Rebase(newBase), DissertationTitle, Year, ScienceArea);

    /// <summary>
    /// Возвращает информацию о сотруднике с добавлением данных об учёной степени
    /// </summary>
    /// <returns>Строка с информацией</returns>
    public override string GetInfo()
        => $"{base.GetInfo()} | Учёная степень по {ScienceArea}, диссертация \"{DissertationTitle}\", защита {Year} г.";
}
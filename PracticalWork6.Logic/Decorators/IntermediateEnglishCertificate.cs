using PracticalWork6.Logic.Employees;

namespace PracticalWork6.Logic.Decorators;

/// <summary>
/// Конкретный декоратор: добавляет информацию о знании английского языка (Intermediate) и сертификате.
/// </summary>
public class IntermediateEnglishCertificate : EmployeeDecorator
{
    /// <summary>Наименование сертификата</summary>
    public string ExaminationTitle { get; set; }

    /// <summary>Год получения сертификата</summary>
    public int YearOfCertificate { get; set; }

    /// <summary>
    /// Конструктор декоратора сертификата по английскому
    /// </summary>
    /// <param name="employee">Сотрудник, которого нужно обернуть</param>
    /// <param name="examinationTitle">Наименование сертификата</param>
    /// <param name="yearOfCertificate">Год получения</param>
    public IntermediateEnglishCertificate(
        Employee employee,
        string examinationTitle,
        int yearOfCertificate)
        : base(employee)
    {
        ExaminationTitle = examinationTitle;
        YearOfCertificate = yearOfCertificate;
    }

    /// <summary>
    /// Пересобирает цепочку декораторов поверх нового базового сотрудника.
    /// </summary>
    /// <param name="newBase">Новый базовый сотрудник (например, после смены должности)</param>
    /// <returns>Новый экземпляр декоратора с обновлённой цепочкой</returns>
    public override Employee Rebase(Employee newBase)
        => new IntermediateEnglishCertificate(WrappedEmployee.Rebase(newBase), ExaminationTitle, YearOfCertificate);

    /// <summary>
    /// Возвращает информацию о сотруднике с добавлением данных о сертификате
    /// </summary>
    /// <returns>Строка с информацией</returns>
    public override string GetInfo()
        => $"{base.GetInfo()} | English: Intermediate, сертификат \"{ExaminationTitle}\", {YearOfCertificate} г.";
}
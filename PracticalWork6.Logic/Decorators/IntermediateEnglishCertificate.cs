using PracticalWork6.Logic.Employees;

namespace PracticalWork6.Logic.Decorators;

/// <summary>
/// Конкретный декоратор: знание английского уровня Intermediate + сертификат.
/// </summary>
public class IntermediateEnglishCertificate : EmployeeDecorator
{
    public string ExaminationTitle { get; set; }   // наименование сертификата
    public int YearOfCertificate { get; set; }     // дата (год)

    public IntermediateEnglishCertificate(
        Employee employee,
        string examinationTitle,
        int yearOfCertificate)
        : base(employee)
    {
        ExaminationTitle = examinationTitle;
        YearOfCertificate = yearOfCertificate;
    }

    public override string GetInfo()
        => $"{base.GetInfo()} | English: Intermediate, сертификат \"{ExaminationTitle}\", {YearOfCertificate} г.";
}

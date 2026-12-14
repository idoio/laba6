using PracticalWork6.Logic.BankServices;
using PracticalWork6.Logic.Decorators;
using PracticalWork6.Logic.Employees;

namespace PracticalWork6.Logic.Persistence;

/// <summary>
/// Преобразует сотрудника (с цепочкой декораторов) в плоскую запись и обратно.
/// </summary>
public static class EmployeeMapper
{
    /// <summary>
    /// Собирает плоскую запись из сотрудника, обходя цепочку декораторов
    /// от внешней обёртки к базовому сотруднику.
    /// </summary>
    /// <param name="employee">Сотрудник (возможно, обёрнутый декораторами)</param>
    /// <returns>Запись для сохранения в БД</returns>
    public static EmployeeRecord ToRecord(Employee employee)
    {
        var record = new EmployeeRecord
        {
            Id = employee.Id,
            Name = employee.Name,
            Position = employee.PositionName,
            BaseSalary = employee.BaseSalary,
            Bank = employee.BankService is Gazprombank ? "Gazprombank" : "Sberbank"
        };

        Employee current = employee;
        while (current is EmployeeDecorator decorator)
        {
            switch (decorator)
            {
                case AcademicDegree degree:
                    record.DissertationTitle = degree.DissertationTitle;
                    record.ScienceArea = degree.ScienceArea;
                    record.DefenseYear = degree.Year;
                    break;

                case IntermediateEnglishCertificate english:
                    record.ExamTitle = english.ExaminationTitle;
                    record.ExamYear = english.YearOfCertificate;
                    break;
            }

            current = decorator.Inner;
        }

        return record;
    }

    /// <summary>
    /// Восстанавливает сотрудника с цепочкой декораторов из плоской записи.
    /// </summary>
    /// <param name="record">Запись, прочитанная из БД</param>
    /// <returns>Сотрудник с восстановленными характеристиками</returns>
    /// <exception cref="InvalidOperationException">Неизвестная должность в записи</exception>
    public static Employee ToEmployee(EmployeeRecord record)
    {
        Employee employee = record.Position switch
        {
            "Инженер" => new Engineer(record.Name, record.BaseSalary),
            "Менеджер" => new Manager(record.Name, record.BaseSalary),
            "Учёный" => new Scientist(record.Name, record.BaseSalary),
            _ => throw new InvalidOperationException($"Неизвестная должность: {record.Position}")
        };

        employee.Id = record.Id;
        employee.BankService = record.Bank == "Gazprombank"
            ? new Gazprombank()
            : new Sberbank();

        if (record.ExamTitle is not null && record.ExamYear is int examYear)
            employee = new IntermediateEnglishCertificate(employee, record.ExamTitle, examYear);

        if (record.DissertationTitle is not null
            && record.ScienceArea is not null
            && record.DefenseYear is int defenseYear)
            employee = new AcademicDegree(employee, record.DissertationTitle, defenseYear, record.ScienceArea);

        return employee;
    }
}

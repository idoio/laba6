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

        int sortOrder = 0;
        Employee current = employee;
        while (current is EmployeeDecorator decorator)
        {
            switch (decorator)
            {
                case AcademicDegree degree:
                    record.AcademicDegrees.Add(new AcademicDegreeRecord
                    {
                        DissertationTitle = degree.DissertationTitle,
                        ScienceArea = degree.ScienceArea,
                        Year = degree.Year,
                        SortOrder = sortOrder
                    });
                    break;

                case IntermediateEnglishCertificate english:
                    record.EnglishCertificates.Add(new EnglishCertificateRecord
                    {
                        ExaminationTitle = english.ExaminationTitle,
                        YearOfCertificate = english.YearOfCertificate,
                        SortOrder = sortOrder
                    });
                    break;
            }

            sortOrder++;
            current = decorator.Inner;
        }

        return record;
    }

    /// <summary>
    /// Восстанавливает сотрудника со всей цепочкой декораторов из плоской записи.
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

        // Собираем все характеристики в один список с их позициями в цепочке
        // и оборачиваем сотрудника от самой внутренней обёртки к самой внешней.
        var chain = record.EnglishCertificates
            .Select(c => (
                c.SortOrder,
                Wrap: (Func<Employee, Employee>)(e =>
                    new IntermediateEnglishCertificate(e, c.ExaminationTitle, c.YearOfCertificate))))
            .Concat(record.AcademicDegrees
                .Select(d => (
                    d.SortOrder,
                    Wrap: (Func<Employee, Employee>)(e =>
                        new AcademicDegree(e, d.DissertationTitle, d.Year, d.ScienceArea)))))
            .OrderByDescending(item => item.SortOrder);

        foreach (var item in chain)
            employee = item.Wrap(employee);

        return employee;
    }
}

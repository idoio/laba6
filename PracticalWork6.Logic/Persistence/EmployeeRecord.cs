namespace PracticalWork6.Logic.Persistence;

/// <summary>
/// Плоская модель записи сотрудника для чтения и записи в БД.
/// Это НЕ таблица, а read-model: собирается из нескольких таблиц схемы 3НФ.
/// </summary>
public class EmployeeRecord
{
    /// <summary>Идентификатор сотрудника (0 — запись ещё не сохранена).</summary>
    public int Id { get; set; }

    /// <summary>Имя сотрудника.</summary>
    public string Name { get; set; } = "";

    /// <summary>Название должности (русская строка из справочника Positions).</summary>
    public string Position { get; set; } = "";

    /// <summary>Базовая зарплата до вычета комиссии.</summary>
    public double BaseSalary { get; set; }

    /// <summary>Название банка из справочника Banks ("Sberbank" или "Gazprombank").</summary>
    public string Bank { get; set; } = "";

    /// <summary>
    /// Все сертификаты по английскому в порядке цепочки декораторов
    /// (0 — самая внешняя обёртка).
    /// </summary>
    public List<EnglishCertificateRecord> EnglishCertificates { get; } = new();

    /// <summary>
    /// Все учёные степени в порядке цепочки декораторов
    /// (0 — самая внешняя обёртка).
    /// </summary>
    public List<AcademicDegreeRecord> AcademicDegrees { get; } = new();
}

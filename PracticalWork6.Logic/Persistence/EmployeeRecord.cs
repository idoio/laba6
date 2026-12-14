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

    /// <summary>Наименование сертификата по английскому (null — сертификата нет).</summary>
    public string? ExamTitle { get; set; }

    /// <summary>Год получения сертификата по английскому (null — сертификата нет).</summary>
    public int? ExamYear { get; set; }

    /// <summary>Тема диссертации (null — учёной степени нет).</summary>
    public string? DissertationTitle { get; set; }

    /// <summary>Область наук (null — учёной степени нет).</summary>
    public string? ScienceArea { get; set; }

    /// <summary>Год защиты диссертации (null — учёной степени нет).</summary>
    public int? DefenseYear { get; set; }
}

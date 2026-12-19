namespace PracticalWork6.Logic.Persistence;

/// <summary>
/// Одна учёная степень (строка таблицы AcademicDegrees).
/// У сотрудника таких строк может быть несколько.
/// </summary>
public class AcademicDegreeRecord
{
    /// <summary>Тема диссертации.</summary>
    public string DissertationTitle { get; set; } = "";

    /// <summary>Область наук.</summary>
    public string ScienceArea { get; set; } = "";

    /// <summary>Год защиты диссертации.</summary>
    public int Year { get; set; }

    /// <summary>Позиция декоратора в цепочке (0 — самая внешняя обёртка).</summary>
    public int SortOrder { get; set; }
}

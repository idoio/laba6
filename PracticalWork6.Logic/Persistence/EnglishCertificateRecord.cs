namespace PracticalWork6.Logic.Persistence;

/// <summary>
/// Один сертификат по английскому языку (строка таблицы EnglishCertificates).
/// У сотрудника таких строк может быть несколько.
/// </summary>
public class EnglishCertificateRecord
{
    /// <summary>Наименование сертификата.</summary>
    public string ExaminationTitle { get; set; } = "";

    /// <summary>Год получения сертификата.</summary>
    public int YearOfCertificate { get; set; }

    /// <summary>Позиция декоратора в цепочке (0 — самая внешняя обёртка).</summary>
    public int SortOrder { get; set; }
}

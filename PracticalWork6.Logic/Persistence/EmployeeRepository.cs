using System.Data;
using Dapper;
using Microsoft.Data.Sqlite;

namespace PracticalWork6.Logic.Persistence;

/// <summary>
/// Репозиторий сотрудников. Нормализованная схема (3НФ).
/// </summary>
public class EmployeeRepository
{
    private const string ConnectionString = "Data Source=employees.db";

    /// <summary>
    /// Конструктор репозитория. Создаёт таблицы и справочники, если их ещё нет.
    /// </summary>
    public EmployeeRepository()
    {
        using var db = Open();
        db.Execute(@"
            CREATE TABLE IF NOT EXISTS Positions(Id INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT NOT NULL UNIQUE);
            CREATE TABLE IF NOT EXISTS Banks(Id INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT NOT NULL UNIQUE, CommissionRate REAL NOT NULL);
            CREATE TABLE IF NOT EXISTS Employees(Id INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT NOT NULL,
                PositionId INTEGER NOT NULL REFERENCES Positions(Id), BaseSalary REAL NOT NULL,
                BankId INTEGER NOT NULL REFERENCES Banks(Id));
            CREATE TABLE IF NOT EXISTS EnglishCertificates(Id INTEGER PRIMARY KEY AUTOINCREMENT,
                EmployeeId INTEGER NOT NULL REFERENCES Employees(Id) ON DELETE CASCADE,
                ExaminationTitle TEXT NOT NULL, YearOfCertificate INTEGER NOT NULL,
                SortOrder INTEGER NOT NULL DEFAULT 0);
            CREATE TABLE IF NOT EXISTS AcademicDegrees(Id INTEGER PRIMARY KEY AUTOINCREMENT,
                EmployeeId INTEGER NOT NULL REFERENCES Employees(Id) ON DELETE CASCADE,
                DissertationTitle TEXT NOT NULL, ScienceArea TEXT NOT NULL, Year INTEGER NOT NULL,
                SortOrder INTEGER NOT NULL DEFAULT 0);");
        db.Execute("INSERT OR IGNORE INTO Positions(Name) VALUES ('Инженер'),('Менеджер'),('Учёный');");
        db.Execute("INSERT OR IGNORE INTO Banks(Name,CommissionRate) VALUES ('Sberbank',0.01),('Gazprombank',0.015);");

        MigrateSingleCharacteristicSchema(db);

        db.Execute(@"
            CREATE INDEX IF NOT EXISTS IX_EnglishCertificates_EmployeeId ON EnglishCertificates(EmployeeId);
            CREATE INDEX IF NOT EXISTS IX_AcademicDegrees_EmployeeId ON AcademicDegrees(EmployeeId);");
    }

    /// <summary>
    /// Открывает соединение с БД и включает поддержку внешних ключей.
    /// </summary>
    /// <returns>Открытое соединение с БД</returns>
    private static IDbConnection Open()
    {
        var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        conn.Execute("PRAGMA foreign_keys=ON;");
        return conn;
    }

    /// <summary>
    /// Возвращает список всех сотрудников (включая все их декораторы).
    /// </summary>
    /// <returns>Список плоских записей EmployeeRecord</returns>
    public List<EmployeeRecord> GetAll()
    {
        using var db = Open();

        var records = db.Query<EmployeeRecord>(@"
            SELECT e.Id, e.Name, p.Name AS Position, e.BaseSalary, b.Name AS Bank
            FROM Employees e
            JOIN Positions p ON p.Id = e.PositionId
            JOIN Banks b ON b.Id = e.BankId
            ORDER BY e.Id").ToList();

        if (records.Count == 0)
            return records;

        var byId = records.ToDictionary(r => r.Id);

        var certificates = db.Query<EnglishCertificateRow>(@"
            SELECT EmployeeId, ExaminationTitle, YearOfCertificate, SortOrder
            FROM EnglishCertificates
            ORDER BY EmployeeId, SortOrder, Id");
        foreach (var row in certificates)
        {
            if (!byId.TryGetValue(row.EmployeeId, out var record)) continue;

            record.EnglishCertificates.Add(new EnglishCertificateRecord
            {
                ExaminationTitle = row.ExaminationTitle,
                YearOfCertificate = row.YearOfCertificate,
                SortOrder = row.SortOrder
            });
        }

        var degrees = db.Query<AcademicDegreeRow>(@"
            SELECT EmployeeId, DissertationTitle, ScienceArea, Year, SortOrder
            FROM AcademicDegrees
            ORDER BY EmployeeId, SortOrder, Id");
        foreach (var row in degrees)
        {
            if (!byId.TryGetValue(row.EmployeeId, out var record)) continue;

            record.AcademicDegrees.Add(new AcademicDegreeRecord
            {
                DissertationTitle = row.DissertationTitle,
                ScienceArea = row.ScienceArea,
                Year = row.Year,
                SortOrder = row.SortOrder
            });
        }

        return records;
    }

    /// <summary>
    /// Сохраняет сотрудника (и все его характеристики) в БД.
    /// </summary>
    /// <param name="r">Плоская запись сотрудника для сохранения</param>
    /// <returns>Идентификатор сохранённого сотрудника</returns>
    public int Save(EmployeeRecord r)
    {
        using var db = Open();
        using var tx = db.BeginTransaction();

        var positionId = db.ExecuteScalar<int>(
            "SELECT Id FROM Positions WHERE Name=@Name", new { Name = r.Position }, tx);
        var bankId = db.ExecuteScalar<int>(
            "SELECT Id FROM Banks WHERE Name=@Name", new { Name = r.Bank }, tx);

        int id = r.Id;
        if (id == 0)
            id = db.ExecuteScalar<int>(
                "INSERT INTO Employees(Name,PositionId,BaseSalary,BankId) VALUES(@Name,@PositionId,@BaseSalary,@BankId); SELECT last_insert_rowid();",
                new { r.Name, PositionId = positionId, r.BaseSalary, BankId = bankId }, tx);
        else
            db.Execute("UPDATE Employees SET Name=@Name,PositionId=@PositionId,BaseSalary=@BaseSalary,BankId=@BankId WHERE Id=@Id",
                new { r.Name, PositionId = positionId, r.BaseSalary, BankId = bankId, Id = id }, tx);

        db.Execute("DELETE FROM EnglishCertificates WHERE EmployeeId=@Id", new { Id = id }, tx);
        foreach (var certificate in r.EnglishCertificates)
            db.Execute(@"INSERT INTO EnglishCertificates(EmployeeId,ExaminationTitle,YearOfCertificate,SortOrder)
                         VALUES(@Id,@Title,@Year,@SortOrder)",
                new
                {
                    Id = id,
                    Title = certificate.ExaminationTitle,
                    Year = certificate.YearOfCertificate,
                    SortOrder = certificate.SortOrder
                }, tx);

        db.Execute("DELETE FROM AcademicDegrees WHERE EmployeeId=@Id", new { Id = id }, tx);
        foreach (var degree in r.AcademicDegrees)
            db.Execute(@"INSERT INTO AcademicDegrees(EmployeeId,DissertationTitle,ScienceArea,Year,SortOrder)
                         VALUES(@Id,@Title,@Area,@Year,@SortOrder)",
                new
                {
                    Id = id,
                    Title = degree.DissertationTitle,
                    Area = degree.ScienceArea,
                    Year = degree.Year,
                    SortOrder = degree.SortOrder
                }, tx);

        tx.Commit();
        return id;
    }

    /// <summary>
    /// Удаляет сотрудника по его идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор сотрудника</param>
    public void Delete(int id)
    {
        using var db = Open();
        db.Execute("DELETE FROM Employees WHERE Id=@Id", new { Id = id });
    }

    /// <summary>
    /// Переносит данные из старой схемы, где у сотрудника могла быть только
    /// одна характеристика каждого типа (EmployeeId был первичным ключом),
    /// в новую схему «много характеристик на сотрудника».
    /// </summary>
    /// <param name="db">Открытое соединение с БД</param>
    private static void MigrateSingleCharacteristicSchema(IDbConnection db)
    {
        if (!HasColumn(db, "EnglishCertificates", "Id"))
        {
            using var tx = db.BeginTransaction();
            db.Execute(@"
                DROP TABLE IF EXISTS EnglishCertificates_old;
                ALTER TABLE EnglishCertificates RENAME TO EnglishCertificates_old;
                CREATE TABLE EnglishCertificates(Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    EmployeeId INTEGER NOT NULL REFERENCES Employees(Id) ON DELETE CASCADE,
                    ExaminationTitle TEXT NOT NULL, YearOfCertificate INTEGER NOT NULL,
                    SortOrder INTEGER NOT NULL DEFAULT 0);
                INSERT INTO EnglishCertificates(EmployeeId,ExaminationTitle,YearOfCertificate,SortOrder)
                    SELECT EmployeeId,ExaminationTitle,YearOfCertificate,0 FROM EnglishCertificates_old;
                DROP TABLE EnglishCertificates_old;", transaction: tx);
            tx.Commit();
        }

        if (!HasColumn(db, "AcademicDegrees", "Id"))
        {
            using var tx = db.BeginTransaction();
            db.Execute(@"
                DROP TABLE IF EXISTS AcademicDegrees_old;
                ALTER TABLE AcademicDegrees RENAME TO AcademicDegrees_old;
                CREATE TABLE AcademicDegrees(Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    EmployeeId INTEGER NOT NULL REFERENCES Employees(Id) ON DELETE CASCADE,
                    DissertationTitle TEXT NOT NULL, ScienceArea TEXT NOT NULL, Year INTEGER NOT NULL,
                    SortOrder INTEGER NOT NULL DEFAULT 0);
                INSERT INTO AcademicDegrees(EmployeeId,DissertationTitle,ScienceArea,Year,SortOrder)
                    SELECT EmployeeId,DissertationTitle,ScienceArea,Year,0 FROM AcademicDegrees_old;
                DROP TABLE AcademicDegrees_old;", transaction: tx);
            tx.Commit();
        }
    }

    /// <summary>
    /// Проверяет, существует ли колонка в таблице.
    /// </summary>
    /// <param name="db">Открытое соединение с БД</param>
    /// <param name="table">Имя таблицы</param>
    /// <param name="column">Имя колонки</param>
    /// <returns>True, если колонка существует; иначе False</returns>
    private static bool HasColumn(IDbConnection db, string table, string column)
    {
        var rows = db.Query($"PRAGMA table_info({table})");
        return rows.Any(r => string.Equals((string)r.name, column, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Вспомогательный класс для чтения строк из таблицы EnglishCertificates.
    /// </summary>
    private sealed class EnglishCertificateRow
    {
        /// <summary>ID сотрудника</summary>
        public int EmployeeId { get; set; }

        /// <summary>Наименование сертификата</summary>
        public string ExaminationTitle { get; set; } = "";

        /// <summary>Год получения сертификата</summary>
        public int YearOfCertificate { get; set; }

        /// <summary>Позиция в цепочке декораторов</summary>
        public int SortOrder { get; set; }
    }

    /// <summary>
    /// Вспомогательный класс для чтения строк из таблицы AcademicDegrees.
    /// </summary>
    private sealed class AcademicDegreeRow
    {
        /// <summary>ID сотрудника</summary>
        public int EmployeeId { get; set; }

        /// <summary>Тема диссертации</summary>
        public string DissertationTitle { get; set; } = "";

        /// <summary>Область наук</summary>
        public string ScienceArea { get; set; } = "";

        /// <summary>Год защиты</summary>
        public int Year { get; set; }

        /// <summary>Позиция в цепочке декораторов</summary>
        public int SortOrder { get; set; }
    }
}
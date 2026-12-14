using System.Data;
using Dapper;
using Microsoft.Data.Sqlite;

namespace PracticalWork6.Logic.Persistence;

/// <summary>Репозиторий сотрудников. Нормализованная схема (3НФ).</summary>
public class EmployeeRepository
{
    private const string ConnectionString = "Data Source=employees.db";

    public EmployeeRepository()
    {
        using var db = Open();
        db.Execute(@"
CREATE TABLE IF NOT EXISTS Positions(Id INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT NOT NULL UNIQUE);
CREATE TABLE IF NOT EXISTS Banks(Id INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT NOT NULL UNIQUE, CommissionRate REAL NOT NULL);
CREATE TABLE IF NOT EXISTS Employees(Id INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT NOT NULL,
    PositionId INTEGER NOT NULL REFERENCES Positions(Id), BaseSalary REAL NOT NULL,
    BankId INTEGER NOT NULL REFERENCES Banks(Id));
CREATE TABLE IF NOT EXISTS EnglishCertificates(EmployeeId INTEGER PRIMARY KEY REFERENCES Employees(Id) ON DELETE CASCADE,
    ExaminationTitle TEXT NOT NULL, YearOfCertificate INTEGER NOT NULL);
CREATE TABLE IF NOT EXISTS AcademicDegrees(EmployeeId INTEGER PRIMARY KEY REFERENCES Employees(Id) ON DELETE CASCADE,
    DissertationTitle TEXT NOT NULL, ScienceArea TEXT NOT NULL, Year INTEGER NOT NULL);");
        db.Execute("INSERT OR IGNORE INTO Positions(Name) VALUES ('Инженер'),('Менеджер'),('Учёный');");
        db.Execute("INSERT OR IGNORE INTO Banks(Name,CommissionRate) VALUES ('Sberbank',0.01),('Gazprombank',0.015);");
    }

    private static IDbConnection Open()
    {
        var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        conn.Execute("PRAGMA foreign_keys=ON;");
        return conn;
    }

    public List<EmployeeRecord> GetAll()
    {
        using var db = Open();
        return db.Query<EmployeeRecord>(@"
            SELECT e.Id, e.Name, p.Name AS Position, e.BaseSalary, b.Name AS Bank,
                   c.ExaminationTitle AS ExamTitle, c.YearOfCertificate AS ExamYear,
                   d.DissertationTitle, d.ScienceArea, d.Year AS DefenseYear
            FROM Employees e
            JOIN Positions p ON p.Id = e.PositionId
            JOIN Banks b ON b.Id = e.BankId
            LEFT JOIN EnglishCertificates c ON c.EmployeeId = e.Id
            LEFT JOIN AcademicDegrees d ON d.EmployeeId = e.Id
            ORDER BY e.Id").ToList();
    }

    public int Save(EmployeeRecord r)
    {
        using var db = Open();
        var positionId = db.ExecuteScalar<int>("SELECT Id FROM Positions WHERE Name=@Name", new { Name = r.Position });
        var bankId = db.ExecuteScalar<int>("SELECT Id FROM Banks WHERE Name=@Name", new { Name = r.Bank });
        int id = r.Id;
        if (id == 0)
            id = db.ExecuteScalar<int>(
                "INSERT INTO Employees(Name,PositionId,BaseSalary,BankId) VALUES(@Name,@PositionId,@BaseSalary,@BankId); SELECT last_insert_rowid();",
                new { r.Name, PositionId = positionId, r.BaseSalary, BankId = bankId });
        else
            db.Execute("UPDATE Employees SET Name=@Name,PositionId=@PositionId,BaseSalary=@BaseSalary,BankId=@BankId WHERE Id=@Id",
                new { r.Name, PositionId = positionId, r.BaseSalary, BankId = bankId, Id = id });

        if (r.ExamTitle is not null && r.ExamYear is int ey)
            db.Execute(@"INSERT INTO EnglishCertificates(EmployeeId,ExaminationTitle,YearOfCertificate) VALUES(@Id,@T,@Y)
                         ON CONFLICT(EmployeeId) DO UPDATE SET ExaminationTitle=@T,YearOfCertificate=@Y;",
                new { Id = id, T = r.ExamTitle, Y = ey });
        else
            db.Execute("DELETE FROM EnglishCertificates WHERE EmployeeId=@Id", new { Id = id });

        if (r.DissertationTitle is not null && r.ScienceArea is not null && r.DefenseYear is int dy)
            db.Execute(@"INSERT INTO AcademicDegrees(EmployeeId,DissertationTitle,ScienceArea,Year) VALUES(@Id,@D,@S,@Y)
                         ON CONFLICT(EmployeeId) DO UPDATE SET DissertationTitle=@D,ScienceArea=@S,Year=@Y;",
                new { Id = id, D = r.DissertationTitle, S = r.ScienceArea, Y = dy });
        else
            db.Execute("DELETE FROM AcademicDegrees WHERE EmployeeId=@Id", new { Id = id });
        return id;
    }

    public void Delete(int id)
    {
        using var db = Open();
        db.Execute("DELETE FROM Employees WHERE Id=@Id", new { Id = id });
    }
}

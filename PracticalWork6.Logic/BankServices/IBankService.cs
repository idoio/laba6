namespace PracticalWork6.Logic.BankServices;

/// <summary>
/// Общий интерфейс всех банковских сервисов.
/// В паттерне "Стратегия" это и есть СТРАТЕГИЯ.
/// </summary>
public interface IBankService
{
    /// <summary>
    /// Возвращает сумму к выплате после комиссии.
    /// </summary>
    double CalculateSalary(double baseSalary);
}

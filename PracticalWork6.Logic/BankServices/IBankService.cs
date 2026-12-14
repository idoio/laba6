namespace PracticalWork6.Logic.BankServices;

/// <summary>
/// Общий интерфейс всех банковских сервисов.
/// Паттерн "Стратегия"
/// </summary>
public interface IBankService
{
    /// <summary>
    /// Возвращает сумму к выплате после вычета комиссии банка.
    /// </summary>
    /// <param name="baseSalary">Базовая зарплата сотрудника (до вычета комиссии)</param>
    /// <returns>Сумма к выплате (базовая зарплата минус комиссия)</returns>
    double CalculateSalary(double baseSalary);
}
namespace PracticalWork6.Logic.BankServices;

/// <summary>
/// Конкретная стратегия: Газпромбанк, комиссия 1,5%.
/// </summary>
public class Gazprombank : IBankService
{
    /// <summary>
    /// Комиссия банка (1,5%).
    /// </summary>
    private const double CommissionRate = 0.015; // 1,5%

    /// <summary>
    /// Рассчитывает сумму к выплате после вычета комиссии.
    /// </summary>
    /// <param name="baseSalary">Базовая зарплата сотрудника</param>
    /// <returns>Сумма к выплате (базовая зарплата минус 1,5%)</returns>
    public double CalculateSalary(double baseSalary)
        => baseSalary * (1 - CommissionRate);

    /// <summary>
    /// Возвращает строковое представление банковского сервиса для UI.
    /// </summary>
    /// <returns>Название банка с указанием комиссии</returns>
    public override string ToString() => "Газпромбанк (комиссия 1,5%)";
}
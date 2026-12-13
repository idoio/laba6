namespace PracticalWork6.Logic.BankServices;

/// <summary>
/// Конкретная стратегия: Газпромбанк, комиссия 1,5%.
/// </summary>
public class Gazprombank : IBankService
{
    private const double CommissionRate = 0.015; // 1,5%

    public double CalculateSalary(double baseSalary)
        => baseSalary * (1 - CommissionRate);

    public override string ToString() => "Газпромбанк (комиссия 1,5%)";
}

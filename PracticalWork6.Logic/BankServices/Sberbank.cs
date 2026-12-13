namespace PracticalWork6.Logic.BankServices;

/// <summary>
/// Конкретная стратегия: Сбербанк, комиссия 1%.
/// </summary>
public class Sberbank : IBankService
{
    private const double CommissionRate = 0.01; // 1%

    public double CalculateSalary(double baseSalary)
        => baseSalary * (1 - CommissionRate);

    // Для красивого вывода в интерфейсе
    public override string ToString() => "Сбербанк (комиссия 1%)";
}

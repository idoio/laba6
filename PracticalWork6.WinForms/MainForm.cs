using System.Text;
using PracticalWork6.Logic.BankServices;
using PracticalWork6.Logic.Decorators;
using PracticalWork6.Logic.Employees;

namespace PracticalWork6.WinForms;

/// <summary>
/// Главная форма приложения (WinForms).
/// </summary>
public partial class MainForm : Form
{
    /// <summary>
    /// Текущий сотрудник (самая внешняя обёртка после всех декораторов).
    /// </summary>
    private Employee? _currentEmployee;

    /// <summary>
    /// Конструктор главной формы.
    /// </summary>
    public MainForm()
    {
        InitializeComponent(); // ← ОБЯЗАТЕЛЬНО
        cmbPosition.SelectedIndex = 0; // Устанавливаем должность по умолчанию
        UpdateResult(); // Начальное сообщение
    }

    /// <summary>
    /// Создаём «чистого» сотрудника (без декораторов).
    /// </summary>
    private void BtnCreate_Click(object? sender, EventArgs e)
    {
        var name = txtName.Text.Trim();
        if (string.IsNullOrEmpty(name))
        {
            MessageBox.Show("Введите имя сотрудника.", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!double.TryParse(txtSalary.Text, out double salary) || salary <= 0)
        {
            MessageBox.Show("Зарплата должна быть положительным числом.", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _currentEmployee = cmbPosition.SelectedItem?.ToString() switch
        {
            "Инженер" => new Engineer(name, salary),
            "Менеджер" => new Manager(name, salary),
            "Учёный" => new Scientist(name, salary),
            _ => null
        };

        if (_currentEmployee is null)
        {
            MessageBox.Show("Выберите должность.", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // По умолчанию ставим Сбербанк
        _currentEmployee.BankService = new Sberbank();
        rbSberbank.Checked = true;

        UpdateResult();
    }

    /// <summary>
    /// Смена стратегии "на лету".
    /// </summary>
    private void Bank_CheckedChanged(object? sender, EventArgs e)
    {
        if (_currentEmployee is null) return;

        _currentEmployee.BankService = rbSberbank.Checked
            ? new Sberbank()
            : new Gazprombank();

        UpdateResult();
    }

    /// <summary>
    /// Оборачиваем текущего сотрудника в декоратор английского.
    /// </summary>
    private void BtnAddEnglish_Click(object? sender, EventArgs e)
    {
        if (_currentEmployee is null)
        {
            MessageBox.Show("Сначала создайте сотрудника.", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!int.TryParse(txtExamYear.Text, out int year))
        {
            MessageBox.Show("Год сертификата должен быть числом.", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var title = string.IsNullOrWhiteSpace(txtExamTitle.Text)
            ? "Без названия"
            : txtExamTitle.Text.Trim();

        // Оборачиваем!
        _currentEmployee = new IntermediateEnglishCertificate(_currentEmployee, title, year);
        UpdateResult();
    }

    /// <summary>
    /// Оборачиваем текущего сотрудника в декоратор учёной степени.
    /// </summary>
    private void BtnAddDegree_Click(object? sender, EventArgs e)
    {
        if (_currentEmployee is null)
        {
            MessageBox.Show("Сначала создайте сотрудника.", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!int.TryParse(txtDefenseYear.Text, out int year))
        {
            MessageBox.Show("Год защиты должен быть числом.", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var dissertation = txtDissertation.Text.Trim();
        var scienceArea = txtScienceArea.Text.Trim();
        if (string.IsNullOrEmpty(dissertation) || string.IsNullOrEmpty(scienceArea))
        {
            MessageBox.Show("Заполните тему диссертации и область наук.", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Оборачиваем!
        _currentEmployee = new AcademicDegree(_currentEmployee, dissertation, year, scienceArea);
        UpdateResult();
    }


    /// <summary>
    /// Вывод результата в текстовое поле.
    /// </summary>
    private void UpdateResult()
    {
        if (_currentEmployee is null)
        {
            txtResult.Text =
                "Сотрудник ещё не создан.\r\n" +
                "Заполните имя, зарплату, должность и нажмите «Создать».";
            return;
        }

        var sb = new StringBuilder();
        sb.AppendLine($"GetInfo() → {_currentEmployee.GetInfo()}");
        sb.AppendLine();
        sb.AppendLine($"Имя:                    {_currentEmployee.Name}");
        sb.AppendLine($"Базовая зарплата:       {_currentEmployee.BaseSalary:N2} руб.");
        sb.AppendLine($"Банковский сервис:      {_currentEmployee.BankService}");

        try
        {
            sb.AppendLine($"К выплате (после комиссии): {_currentEmployee.CalculateSalary():N2} руб.");
        }
        catch (InvalidOperationException ex)
        {
            sb.AppendLine($"Ошибка расчёта: {ex.Message}");
        }

        txtResult.Text = sb.ToString();
    }
}
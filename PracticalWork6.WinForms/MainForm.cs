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
    /// Все созданные сотрудники (внешние обёртки). Источник истины для списка.
    /// </summary>
    private readonly List<Employee> _employees = new();

    /// <summary>
    /// Перестроение списка не должно дёргать обработчик выбора.
    /// </summary>
    private bool _suppressSelection;

    /// <summary>
    /// Конструктор главной формы.
    /// </summary>
    public MainForm()
    {
        InitializeComponent();
        cmbPosition.SelectedIndex = 0;
        UpdateResult();
    }

    /// <summary>
    /// Создаём «чистого» сотрудника (без декораторов).
    /// </summary>
    /// <param name="sender">Источник события (кнопка)</param>
    /// <param name="e">Аргументы события</param>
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

        Employee? created = cmbPosition.SelectedItem?.ToString() switch
        {
            "Инженер" => new Engineer(name, salary),
            "Менеджер" => new Manager(name, salary),
            "Учёный" => new Scientist(name, salary),
            _ => null
        };

        if (created is null)
        {
            MessageBox.Show("Выберите должность.", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        created.BankService = new Sberbank();
        _employees.Add(created);
        RefreshList(_employees.Count - 1);
        UpdateResult();
    }

    /// <summary>
    /// Смена стратегии "на лету".
    /// </summary>
    /// <param name="sender">Источник события (радиокнопка)</param>
    /// <param name="e">Аргументы события</param>
    private void Bank_CheckedChanged(object? sender, EventArgs e)
    {
        if (_currentEmployee is null) return;

        _currentEmployee.BankService = rbSberbank.Checked
            ? new Sberbank()
            : new Gazprombank();

        UpdateResult();
    }

    /// <summary>
    /// Оборачиваем выбранного сотрудника в декоратор английского.
    /// </summary>
    /// <param name="sender">Источник события (кнопка)</param>
    /// <param name="e">Аргументы события</param>
    private void BtnAddEnglish_Click(object? sender, EventArgs e)
    {
        int idx = lstEmployees.SelectedIndex;
        if (idx < 0)
        {
            MessageBox.Show("Сначала создайте и выберите сотрудника.", "Ошибка",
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

        _employees[idx] = new IntermediateEnglishCertificate(_employees[idx], title, year);
        RefreshList(idx);
    }

    /// <summary>
    /// Оборачиваем выбранного сотрудника в декоратор учёной степени.
    /// </summary>
    /// <param name="sender">Источник события (кнопка)</param>
    /// <param name="e">Аргументы события</param>
    private void BtnAddDegree_Click(object? sender, EventArgs e)
    {
        int idx = lstEmployees.SelectedIndex;
        if (idx < 0)
        {
            MessageBox.Show("Сначала создайте и выберите сотрудника.", "Ошибка",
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

        _employees[idx] = new AcademicDegree(_employees[idx], dissertation, year, scienceArea);
        RefreshList(idx);
    }

    /// <summary>
    /// Выбор сотрудника из списка: делаем его текущим.
    /// </summary>
    /// <param name="sender">Источник события (список)</param>
    /// <param name="e">Аргументы события</param>
    private void LstEmployees_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_suppressSelection) return;

        int idx = lstEmployees.SelectedIndex;
        _currentEmployee = idx >= 0 && idx < _employees.Count ? _employees[idx] : null;

        SyncBankRadios();
        UpdateResult();
    }

    /// <summary>
    /// Показываем в радио-кнопках банк выбранного сотрудника.
    /// </summary>
    private void SyncBankRadios()
    {
        if (_currentEmployee?.BankService is Gazprombank)
        {
            if (!rbGazprom.Checked) rbGazprom.Checked = true;
        }
        else
        {
            if (!rbSberbank.Checked) rbSberbank.Checked = true;
        }
    }

    /// <summary>
    /// Перестраивает список из _employees и восстанавливает выделение.
    /// </summary>
    /// <param name="selectIndex">Индекс элемента для выделения</param>
    private void RefreshList(int selectIndex)
    {
        _suppressSelection = true;
        lstEmployees.BeginUpdate();
        lstEmployees.Items.Clear();
        foreach (var employee in _employees)
            lstEmployees.Items.Add(employee);
        lstEmployees.EndUpdate();
        _suppressSelection = false;

        if (selectIndex >= 0 && selectIndex < lstEmployees.Items.Count)
            lstEmployees.SelectedIndex = selectIndex;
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
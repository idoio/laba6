using System.Text;
using PracticalWork6.Logic.BankServices;
using PracticalWork6.Logic.Decorators;
using PracticalWork6.Logic.Employees;
using PracticalWork6.Logic.Persistence;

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
    /// Репозиторий сотрудников (SQLite, нормализованная схема 3НФ).
    /// </summary>
    private readonly EmployeeRepository _repository = new();

    /// <summary>
    /// Конструктор главной формы.
    /// </summary>
    public MainForm()
    {
        InitializeComponent();
        cmbPosition.SelectedIndex = 0;
        cmbEditPosition.SelectedIndex = 0;

        LoadFromDb();

        UpdateResult();
    }

    /// <summary>
    /// Создаёт сотрудника нужной должности.
    /// </summary>
    /// <param name="position">Название должности из выпадающего списка</param>
    /// <param name="name">Имя сотрудника</param>
    /// <param name="salary">Базовая зарплата</param>
    /// <returns>Сотрудник или null, если должность не распознана</returns>
    private static Employee? CreateEmployee(string? position, string name, double salary)
        => position switch
        {
            "Инженер" => new Engineer(name, salary),
            "Менеджер" => new Manager(name, salary),
            "Учёный" => new Scientist(name, salary),
            _ => null
        };

    /// <summary>
    /// Три сотрудника, которые уже есть в списке при запуске приложения.
    /// </summary>
    private void SeedDemoData()
    {
        _employees.Add(new Engineer("Иванов Иван", 80_000) { BankService = new Sberbank() });
        _employees.Add(new Manager("Петрова Мария", 120_000) { BankService = new Gazprombank() });
        _employees.Add(new Scientist("Сидоров Пётр", 95_000) { BankService = new Sberbank() });

        RefreshList(0);
    }

    /// <summary>
    /// Загружает сотрудников из БД. Если база пустая — наполняет её демо-данными
    /// и сразу сохраняет их.
    /// </summary>
    private void LoadFromDb()
    {
        var records = _repository.GetAll();
        if (records.Count == 0)
        {
            SeedDemoData();
            SaveAll();
            return;
        }

        _employees.Clear();
        foreach (var record in records)
            _employees.Add(EmployeeMapper.ToEmployee(record));

        RefreshList(0);
    }

    /// <summary>
    /// Сохраняет всех сотрудников списка в БД.
    /// </summary>
    private void SaveAll()
    {
        foreach (var employee in _employees)
            Persist(employee);
    }

    /// <summary>
    /// Сохраняет одного сотрудника и запоминает присвоенный идентификатор.
    /// </summary>
    /// <param name="employee">Сотрудник для сохранения</param>
    private void Persist(Employee employee)
    {
        employee.Id = _repository.Save(EmployeeMapper.ToRecord(employee));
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

        Employee? created = CreateEmployee(cmbPosition.SelectedItem?.ToString(), name, salary);

        if (created is null)
        {
            MessageBox.Show("Выберите должность.", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        created.BankService = new Sberbank();
        _employees.Add(created);
        Persist(created);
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

        Persist(_currentEmployee);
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
        Persist(_employees[idx]);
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
        Persist(_employees[idx]);
    }

    /// <summary>
    /// Сохраняет новую должность и зарплату выбранного сотрудника.
    /// Цепочка декораторов (английский, учёная степень) при этом сохраняется.
    /// </summary>
    /// <param name="sender">Источник события (кнопка)</param>
    /// <param name="e">Аргументы события</param>
    private void BtnApplyEdit_Click(object? sender, EventArgs e)
    {
        int idx = lstEmployees.SelectedIndex;
        if (idx < 0 || idx >= _employees.Count)
        {
            MessageBox.Show("Сначала выберите сотрудника в списке.", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!double.TryParse(txtEditSalary.Text, out double salary) || salary <= 0)
        {
            MessageBox.Show("Зарплата должна быть положительным числом.", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var position = cmbEditPosition.SelectedItem?.ToString();
        if (string.IsNullOrEmpty(position))
        {
            MessageBox.Show("Выберите должность.", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var current = _employees[idx];
        var newBase = CreateEmployee(position, current.Name, salary);
        if (newBase is null) return;

        // Новый базовый сотрудник получает тот же банк, что и старый.
        newBase.BankService = current.BankService;

        // Rebase пересобирает всю цепочку декораторов поверх нового базового
        // сотрудника, поэтому характеристики не теряются.
        var rebased = current.Rebase(newBase);
        rebased.Id = current.Id;
        _employees[idx] = rebased;
        Persist(rebased);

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
        SyncEditFields();
        UpdateResult();
    }

    /// <summary>
    /// Показываем в полях редактирования должность и зарплату выбранного сотрудника.
    /// </summary>
    private void SyncEditFields()
    {
        if (_currentEmployee is null)
        {
            cmbEditPosition.SelectedIndex = -1;
            txtEditSalary.Clear();
            btnApplyEdit.Enabled = false;
            return;
        }

        btnApplyEdit.Enabled = true;

        int positionIndex = cmbEditPosition.Items.IndexOf(_currentEmployee.PositionName);
        cmbEditPosition.SelectedIndex = positionIndex;
        txtEditSalary.Text = _currentEmployee.BaseSalary.ToString("0.##");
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
        sb.AppendLine($"GetInfo(): {_currentEmployee.GetInfo()}");
        sb.AppendLine();
        sb.AppendLine($"Имя:                    {_currentEmployee.Name}");
        sb.AppendLine($"Должность:              {_currentEmployee.PositionName}");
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

    private void MainForm_Load(object sender, EventArgs e)
    {

    }
}
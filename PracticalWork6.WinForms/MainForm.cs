using System.Text;
using PracticalWork6.Logic.BankServices;
using PracticalWork6.Logic.Decorators;
using PracticalWork6.Logic.Employees;

namespace PracticalWork6.WinForms;

public class MainForm : Form
{
    /// <summary>
    /// Текущий сотрудник. ВСЕГДА самая внешняя обёртка (после всех декораторов).
    /// </summary>
    private Employee? _currentEmployee;

    // --- Создание сотрудника ---
    private TextBox _txtName = null!;
    private TextBox _txtSalary = null!;
    private ComboBox _cmbPosition = null!;
    private Button _btnCreate = null!;

    // --- Банк (Стратегия) ---
    private RadioButton _rbSberbank = null!;
    private RadioButton _rbGazprom = null!;

    // --- Декоратор: английский ---
    private TextBox _txtExamTitle = null!;
    private TextBox _txtExamYear = null!;
    private Button _btnAddEnglish = null!;

    // --- Декоратор: степень ---
    private TextBox _txtDissertation = null!;
    private TextBox _txtScienceArea = null!;
    private TextBox _txtDefenseYear = null!;
    private Button _btnAddDegree = null!;

    // --- Результат ---
    private TextBox _txtResult = null!;

    public MainForm()
    {
        BuildUi();
        UpdateResult(); // стартовое сообщение
    }

    // =====================================================================
    //  ПОСТРОЕНИЕ ИНТЕРФЕЙСА
    // =====================================================================
    private void BuildUi()
    {
        Text = "Практическая работа №6 — Декоратор и Стратегия";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(900, 640);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        BuildCreateGroup();
        BuildBankGroup();
        BuildDecoratorsGroup();
        BuildResultGroup();
    }

    private void BuildCreateGroup()
    {
        var grp = new GroupBox
        {
            Text = "1. Создание сотрудника",
            Location = new Point(12, 12),
            Size = new Size(430, 130)
        };

        grp.Controls.Add(new Label { Text = "Имя:", Location = new Point(15, 30), AutoSize = true });
        _txtName = new TextBox { Location = new Point(110, 27), Size = new Size(150, 23) };
        grp.Controls.Add(_txtName);

        grp.Controls.Add(new Label { Text = "Зарплата:", Location = new Point(15, 62), AutoSize = true });
        _txtSalary = new TextBox { Location = new Point(110, 59), Size = new Size(150, 23) };
        grp.Controls.Add(_txtSalary);

        grp.Controls.Add(new Label { Text = "Должность:", Location = new Point(15, 94), AutoSize = true });
        _cmbPosition = new ComboBox
        {
            Location = new Point(110, 91),
            Size = new Size(150, 23),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        _cmbPosition.Items.AddRange(new object[] { "Engineer", "Manager", "Scientist" });
        _cmbPosition.SelectedIndex = 0;
        grp.Controls.Add(_cmbPosition);

        _btnCreate = new Button
        {
            Text = "Создать",
            Location = new Point(285, 55),
            Size = new Size(125, 40)
        };
        _btnCreate.Click += BtnCreate_Click;
        grp.Controls.Add(_btnCreate);

        Controls.Add(grp);
    }

    private void BuildBankGroup()
    {
        var grp = new GroupBox
        {
            Text = "2. Банковский сервис (паттерн Стратегия)",
            Location = new Point(455, 12),
            Size = new Size(430, 130)
        };

        _rbSberbank = new RadioButton
        {
            Text = "Сбербанк — комиссия 1%",
            Location = new Point(15, 35),
            AutoSize = true,
            Checked = true
        };
        _rbSberbank.CheckedChanged += Bank_CheckedChanged;
        grp.Controls.Add(_rbSberbank);

        _rbGazprom = new RadioButton
        {
            Text = "Газпромбанк — комиссия 1,5%",
            Location = new Point(15, 65),
            AutoSize = true
        };
        _rbGazprom.CheckedChanged += Bank_CheckedChanged;
        grp.Controls.Add(_rbGazprom);

        grp.Controls.Add(new Label
        {
            Text = "↺ Переключайте — стратегия меняется «на лету»",
            Location = new Point(15, 98),
            AutoSize = true,
            ForeColor = Color.Gray
        });

        Controls.Add(grp);
    }

    private void BuildDecoratorsGroup()
    {
        var grp = new GroupBox
        {
            Text = "3. Характеристики (паттерн Декоратор)",
            Location = new Point(12, 152),
            Size = new Size(873, 210)
        };

        // --- Английский ---
        var grpEng = new GroupBox
        {
            Text = "Сертификат английского (Intermediate)",
            Location = new Point(15, 28),
            Size = new Size(410, 165)
        };

        grpEng.Controls.Add(new Label { Text = "Наименование:", Location = new Point(12, 30), AutoSize = true });
        _txtExamTitle = new TextBox { Location = new Point(130, 27), Size = new Size(260, 23) };
        grpEng.Controls.Add(_txtExamTitle);

        grpEng.Controls.Add(new Label { Text = "Год:", Location = new Point(12, 62), AutoSize = true });
        _txtExamYear = new TextBox { Location = new Point(130, 59), Size = new Size(100, 23) };
        grpEng.Controls.Add(_txtExamYear);

        _btnAddEnglish = new Button
        {
            Text = "Добавить английский",
            Location = new Point(130, 100),
            Size = new Size(260, 35)
        };
        _btnAddEnglish.Click += BtnAddEnglish_Click;
        grpEng.Controls.Add(_btnAddEnglish);

        grp.Controls.Add(grpEng);

        // --- Степень ---
        var grpDeg = new GroupBox
        {
            Text = "Учёная степень",
            Location = new Point(445, 28),
            Size = new Size(410, 165)
        };

        grpDeg.Controls.Add(new Label { Text = "Тема диссертации:", Location = new Point(12, 30), AutoSize = true });
        _txtDissertation = new TextBox { Location = new Point(140, 27), Size = new Size(250, 23) };
        grpDeg.Controls.Add(_txtDissertation);

        grpDeg.Controls.Add(new Label { Text = "Область наук:", Location = new Point(12, 62), AutoSize = true });
        _txtScienceArea = new TextBox { Location = new Point(140, 59), Size = new Size(250, 23) };
        grpDeg.Controls.Add(_txtScienceArea);

        grpDeg.Controls.Add(new Label { Text = "Год защиты:", Location = new Point(12, 94), AutoSize = true });
        _txtDefenseYear = new TextBox { Location = new Point(140, 91), Size = new Size(100, 23) };
        grpDeg.Controls.Add(_txtDefenseYear);

        _btnAddDegree = new Button
        {
            Text = "Добавить степень",
            Location = new Point(140, 125),
            Size = new Size(250, 30)
        };
        _btnAddDegree.Click += BtnAddDegree_Click;
        grpDeg.Controls.Add(_btnAddDegree);

        grp.Controls.Add(grpDeg);
        Controls.Add(grp);
    }

    private void BuildResultGroup()
    {
        var grp = new GroupBox
        {
            Text = "4. Результат — GetInfo() и расчёт зарплаты",
            Location = new Point(12, 372),
            Size = new Size(873, 250)
        };

        _txtResult = new TextBox
        {
            Location = new Point(15, 28),
            Size = new Size(840, 205),
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            BackColor = SystemColors.Window
        };
        grp.Controls.Add(_txtResult);

        Controls.Add(grp);
    }

    // =====================================================================
    //  ОБРАБОТЧИКИ СОБЫТИЙ
    // =====================================================================

    /// <summary>
    /// Создаём «чистого» сотрудника (без декораторов).
    /// </summary>
    private void BtnCreate_Click(object? sender, EventArgs e)
    {
        var name = _txtName.Text.Trim();
        if (string.IsNullOrEmpty(name))
        {
            MessageBox.Show("Введите имя сотрудника.", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!double.TryParse(_txtSalary.Text, out double salary) || salary <= 0)
        {
            MessageBox.Show("Зарплата должна быть положительным числом.", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _currentEmployee = _cmbPosition.SelectedItem?.ToString() switch
        {
            "Engineer" => new Engineer(name, salary),
            "Manager" => new Manager(name, salary),
            "Scientist" => new Scientist(name, salary),
            _ => null
        };

        if (_currentEmployee is null)
        {
            MessageBox.Show("Выберите должность.", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // По умолчанию ставим Сбербанк (как в задании — изначально все на нём).
        _currentEmployee.BankService = new Sberbank();
        _rbSberbank.Checked = true;

        UpdateResult();
    }

    /// <summary>
    /// Смена стратегии "на лету": просто подменяем ссылку на банк.
    /// </summary>
    private void Bank_CheckedChanged(object? sender, EventArgs e)
    {
        if (_currentEmployee is null) return;

        _currentEmployee.BankService = _rbSberbank.Checked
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

        if (!int.TryParse(_txtExamYear.Text, out int year))
        {
            MessageBox.Show("Год сертификата должен быть числом.", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var title = string.IsNullOrWhiteSpace(_txtExamTitle.Text)
            ? "Без названия"
            : _txtExamTitle.Text.Trim();

        // ВОТ ОНА, суть декоратора: оборачиваем текущий объект.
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

        if (!int.TryParse(_txtDefenseYear.Text, out int year))
        {
            MessageBox.Show("Год защиты должен быть числом.", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var dissertation = _txtDissertation.Text.Trim();
        var scienceArea = _txtScienceArea.Text.Trim();
        if (string.IsNullOrEmpty(dissertation) || string.IsNullOrEmpty(scienceArea))
        {
            MessageBox.Show("Заполните тему диссертации и область наук.", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _currentEmployee = new AcademicDegree(_currentEmployee, dissertation, year, scienceArea);
        UpdateResult();
    }

    // =====================================================================
    //  ВЫВОД РЕЗУЛЬТАТА
    // =====================================================================
    private void UpdateResult()
    {
        if (_currentEmployee is null)
        {
            _txtResult.Text =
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

        _txtResult.Text = sb.ToString();
    }
}

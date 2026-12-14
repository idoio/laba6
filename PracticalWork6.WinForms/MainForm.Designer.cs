namespace PracticalWork6.WinForms
{
    partial class MainForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освобождает все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">true, если управляемые ресурсы должны быть освобождены; иначе false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            grpCreate = new GroupBox();
            btnCreate = new Button();
            cmbPosition = new ComboBox();
            lblPosition = new Label();
            txtSalary = new TextBox();
            lblSalary = new Label();
            txtName = new TextBox();
            lblName = new Label();
            grpBank = new GroupBox();
            lblBankHint = new Label();
            rbGazprom = new RadioButton();
            rbSberbank = new RadioButton();
            grpDecorators = new GroupBox();
            grpDegree = new GroupBox();
            btnAddDegree = new Button();
            txtDefenseYear = new TextBox();
            lblDefenseYear = new Label();
            txtScienceArea = new TextBox();
            lblScienceArea = new Label();
            txtDissertation = new TextBox();
            lblDissertation = new Label();
            grpEnglish = new GroupBox();
            btnAddEnglish = new Button();
            txtExamYear = new TextBox();
            lblExamYear = new Label();
            txtExamTitle = new TextBox();
            lblExamTitle = new Label();
            grpEmployees = new GroupBox();
            lstEmployees = new ListBox();
            grpEdit = new GroupBox();
            btnApplyEdit = new Button();
            txtEditSalary = new TextBox();
            lblEditSalary = new Label();
            cmbEditPosition = new ComboBox();
            lblEditPosition = new Label();
            grpResult = new GroupBox();
            txtResult = new TextBox();
            grpCreate.SuspendLayout();
            grpBank.SuspendLayout();
            grpDecorators.SuspendLayout();
            grpDegree.SuspendLayout();
            grpEnglish.SuspendLayout();
            grpEmployees.SuspendLayout();
            grpEdit.SuspendLayout();
            grpResult.SuspendLayout();
            SuspendLayout();
            // 
            // grpCreate
            // 
            grpCreate.Controls.Add(btnCreate);
            grpCreate.Controls.Add(cmbPosition);
            grpCreate.Controls.Add(lblPosition);
            grpCreate.Controls.Add(txtSalary);
            grpCreate.Controls.Add(lblSalary);
            grpCreate.Controls.Add(txtName);
            grpCreate.Controls.Add(lblName);
            grpCreate.Location = new Point(14, 16);
            grpCreate.Margin = new Padding(3, 4, 3, 4);
            grpCreate.Name = "grpCreate";
            grpCreate.Padding = new Padding(3, 4, 3, 4);
            grpCreate.Size = new Size(491, 160);
            grpCreate.TabIndex = 0;
            grpCreate.TabStop = false;
            grpCreate.Text = "1. Создание сотрудника";
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(326, 73);
            btnCreate.Margin = new Padding(3, 4, 3, 4);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(143, 53);
            btnCreate.TabIndex = 6;
            btnCreate.Text = "Создать";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += BtnCreate_Click;
            // 
            // cmbPosition
            // 
            cmbPosition.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPosition.FormattingEnabled = true;
            cmbPosition.Items.AddRange(new object[] { "Инженер", "Менеджер", "Учёный" });
            cmbPosition.Location = new Point(126, 121);
            cmbPosition.Margin = new Padding(3, 4, 3, 4);
            cmbPosition.Name = "cmbPosition";
            cmbPosition.Size = new Size(171, 28);
            cmbPosition.TabIndex = 5;
            // 
            // lblPosition
            // 
            lblPosition.AutoSize = true;
            lblPosition.Location = new Point(17, 125);
            lblPosition.Name = "lblPosition";
            lblPosition.Size = new Size(89, 20);
            lblPosition.TabIndex = 4;
            lblPosition.Text = "Должность:";
            // 
            // txtSalary
            // 
            txtSalary.Location = new Point(126, 79);
            txtSalary.Margin = new Padding(3, 4, 3, 4);
            txtSalary.Name = "txtSalary";
            txtSalary.Size = new Size(171, 27);
            txtSalary.TabIndex = 3;
            // 
            // lblSalary
            // 
            lblSalary.AutoSize = true;
            lblSalary.Location = new Point(17, 83);
            lblSalary.Name = "lblSalary";
            lblSalary.Size = new Size(76, 20);
            lblSalary.TabIndex = 2;
            lblSalary.Text = "Зарплата:";
            // 
            // txtName
            // 
            txtName.Location = new Point(126, 36);
            txtName.Margin = new Padding(3, 4, 3, 4);
            txtName.Name = "txtName";
            txtName.Size = new Size(171, 27);
            txtName.TabIndex = 1;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(17, 40);
            lblName.Name = "lblName";
            lblName.Size = new Size(42, 20);
            lblName.TabIndex = 0;
            lblName.Text = "Имя:";
            // 
            // grpBank
            // 
            grpBank.Controls.Add(lblBankHint);
            grpBank.Controls.Add(rbGazprom);
            grpBank.Controls.Add(rbSberbank);
            grpBank.Location = new Point(520, 16);
            grpBank.Margin = new Padding(3, 4, 3, 4);
            grpBank.Name = "grpBank";
            grpBank.Padding = new Padding(3, 4, 3, 4);
            grpBank.Size = new Size(491, 160);
            grpBank.TabIndex = 1;
            grpBank.TabStop = false;
            grpBank.Text = "2. Банковский сервис (паттерн Стратегия)";
            // 
            // lblBankHint
            // 
            lblBankHint.AutoSize = true;
            lblBankHint.ForeColor = Color.Gray;
            lblBankHint.Location = new Point(17, 131);
            lblBankHint.Name = "lblBankHint";
            lblBankHint.Size = new Size(0, 20);
            lblBankHint.TabIndex = 2;
            // 
            // rbGazprom
            // 
            rbGazprom.AutoSize = true;
            rbGazprom.Location = new Point(17, 87);
            rbGazprom.Margin = new Padding(3, 4, 3, 4);
            rbGazprom.Name = "rbGazprom";
            rbGazprom.Size = new Size(239, 24);
            rbGazprom.TabIndex = 1;
            rbGazprom.Text = "Газпромбанк - комиссия 1,5%";
            rbGazprom.UseVisualStyleBackColor = true;
            rbGazprom.CheckedChanged += Bank_CheckedChanged;
            // 
            // rbSberbank
            // 
            rbSberbank.AutoSize = true;
            rbSberbank.Checked = true;
            rbSberbank.Location = new Point(17, 47);
            rbSberbank.Margin = new Padding(3, 4, 3, 4);
            rbSberbank.Name = "rbSberbank";
            rbSberbank.Size = new Size(203, 24);
            rbSberbank.TabIndex = 0;
            rbSberbank.TabStop = true;
            rbSberbank.Text = "Сбербанк - комиссия 1%";
            rbSberbank.UseVisualStyleBackColor = true;
            rbSberbank.CheckedChanged += Bank_CheckedChanged;
            // 
            // grpDecorators
            // 
            grpDecorators.Controls.Add(grpDegree);
            grpDecorators.Controls.Add(grpEnglish);
            grpDecorators.Location = new Point(14, 187);
            grpDecorators.Margin = new Padding(3, 4, 3, 4);
            grpDecorators.Name = "grpDecorators";
            grpDecorators.Padding = new Padding(3, 4, 3, 4);
            grpDecorators.Size = new Size(998, 233);
            grpDecorators.TabIndex = 2;
            grpDecorators.TabStop = false;
            grpDecorators.Text = "3. Характеристики";
            // 
            // grpDegree
            // 
            grpDegree.Controls.Add(btnAddDegree);
            grpDegree.Controls.Add(txtDefenseYear);
            grpDegree.Controls.Add(lblDefenseYear);
            grpDegree.Controls.Add(txtScienceArea);
            grpDegree.Controls.Add(lblScienceArea);
            grpDegree.Controls.Add(txtDissertation);
            grpDegree.Controls.Add(lblDissertation);
            grpDegree.Location = new Point(509, 35);
            grpDegree.Margin = new Padding(3, 4, 3, 4);
            grpDegree.Name = "grpDegree";
            grpDegree.Padding = new Padding(3, 4, 3, 4);
            grpDegree.Size = new Size(469, 189);
            grpDegree.TabIndex = 1;
            grpDegree.TabStop = false;
            grpDegree.Text = "Учёная степень";
            // 
            // btnAddDegree
            // 
            btnAddDegree.Location = new Point(160, 144);
            btnAddDegree.Margin = new Padding(3, 4, 3, 4);
            btnAddDegree.Name = "btnAddDegree";
            btnAddDegree.Size = new Size(286, 37);
            btnAddDegree.TabIndex = 6;
            btnAddDegree.Text = "Добавить степень";
            btnAddDegree.UseVisualStyleBackColor = true;
            btnAddDegree.Click += BtnAddDegree_Click;
            // 
            // txtDefenseYear
            // 
            txtDefenseYear.Location = new Point(160, 107);
            txtDefenseYear.Margin = new Padding(3, 4, 3, 4);
            txtDefenseYear.Name = "txtDefenseYear";
            txtDefenseYear.Size = new Size(114, 27);
            txtDefenseYear.TabIndex = 5;
            // 
            // lblDefenseYear
            // 
            lblDefenseYear.AutoSize = true;
            lblDefenseYear.Location = new Point(14, 111);
            lblDefenseYear.Name = "lblDefenseYear";
            lblDefenseYear.Size = new Size(93, 20);
            lblDefenseYear.TabIndex = 4;
            lblDefenseYear.Text = "Год защиты:";
            // 
            // txtScienceArea
            // 
            txtScienceArea.Location = new Point(160, 79);
            txtScienceArea.Margin = new Padding(3, 4, 3, 4);
            txtScienceArea.Name = "txtScienceArea";
            txtScienceArea.Size = new Size(285, 27);
            txtScienceArea.TabIndex = 3;
            // 
            // lblScienceArea
            // 
            lblScienceArea.AutoSize = true;
            lblScienceArea.Location = new Point(14, 83);
            lblScienceArea.Name = "lblScienceArea";
            lblScienceArea.Size = new Size(104, 20);
            lblScienceArea.TabIndex = 2;
            lblScienceArea.Text = "Область наук:";
            // 
            // txtDissertation
            // 
            txtDissertation.Location = new Point(160, 36);
            txtDissertation.Margin = new Padding(3, 4, 3, 4);
            txtDissertation.Name = "txtDissertation";
            txtDissertation.Size = new Size(285, 27);
            txtDissertation.TabIndex = 1;
            // 
            // lblDissertation
            // 
            lblDissertation.AutoSize = true;
            lblDissertation.Location = new Point(14, 40);
            lblDissertation.Name = "lblDissertation";
            lblDissertation.Size = new Size(140, 20);
            lblDissertation.TabIndex = 0;
            lblDissertation.Text = "Тема диссертации:";
            // 
            // grpEnglish
            // 
            grpEnglish.Controls.Add(btnAddEnglish);
            grpEnglish.Controls.Add(txtExamYear);
            grpEnglish.Controls.Add(lblExamYear);
            grpEnglish.Controls.Add(txtExamTitle);
            grpEnglish.Controls.Add(lblExamTitle);
            grpEnglish.Location = new Point(17, 35);
            grpEnglish.Margin = new Padding(3, 4, 3, 4);
            grpEnglish.Name = "grpEnglish";
            grpEnglish.Padding = new Padding(3, 4, 3, 4);
            grpEnglish.Size = new Size(469, 189);
            grpEnglish.TabIndex = 0;
            grpEnglish.TabStop = false;
            grpEnglish.Text = "Сертификат английского (Intermediate)";
            // 
            // btnAddEnglish
            // 
            btnAddEnglish.Location = new Point(149, 123);
            btnAddEnglish.Margin = new Padding(3, 4, 3, 4);
            btnAddEnglish.Name = "btnAddEnglish";
            btnAddEnglish.Size = new Size(297, 43);
            btnAddEnglish.TabIndex = 4;
            btnAddEnglish.Text = "Добавить английский";
            btnAddEnglish.UseVisualStyleBackColor = true;
            btnAddEnglish.Click += BtnAddEnglish_Click;
            // 
            // txtExamYear
            // 
            txtExamYear.Location = new Point(149, 79);
            txtExamYear.Margin = new Padding(3, 4, 3, 4);
            txtExamYear.Name = "txtExamYear";
            txtExamYear.Size = new Size(114, 27);
            txtExamYear.TabIndex = 3;
            // 
            // lblExamYear
            // 
            lblExamYear.AutoSize = true;
            lblExamYear.Location = new Point(14, 83);
            lblExamYear.Name = "lblExamYear";
            lblExamYear.Size = new Size(36, 20);
            lblExamYear.TabIndex = 2;
            lblExamYear.Text = "Год:";
            // 
            // txtExamTitle
            // 
            txtExamTitle.Location = new Point(149, 36);
            txtExamTitle.Margin = new Padding(3, 4, 3, 4);
            txtExamTitle.Name = "txtExamTitle";
            txtExamTitle.Size = new Size(297, 27);
            txtExamTitle.TabIndex = 1;
            // 
            // lblExamTitle
            // 
            lblExamTitle.AutoSize = true;
            lblExamTitle.Location = new Point(14, 40);
            lblExamTitle.Name = "lblExamTitle";
            lblExamTitle.Size = new Size(119, 20);
            lblExamTitle.TabIndex = 0;
            lblExamTitle.Text = "Наименование:";
            // 
            // grpEmployees
            // 
            grpEmployees.Controls.Add(lstEmployees);
            grpEmployees.Location = new Point(14, 431);
            grpEmployees.Margin = new Padding(3, 4, 3, 4);
            grpEmployees.Name = "grpEmployees";
            grpEmployees.Padding = new Padding(3, 4, 3, 4);
            grpEmployees.Size = new Size(606, 187);
            grpEmployees.TabIndex = 3;
            grpEmployees.TabStop = false;
            grpEmployees.Text = "4. Сотрудники";
            // 
            // lstEmployees
            // 
            lstEmployees.FormattingEnabled = true;
            lstEmployees.Location = new Point(17, 33);
            lstEmployees.Margin = new Padding(3, 4, 3, 4);
            lstEmployees.Name = "lstEmployees";
            lstEmployees.Size = new Size(571, 124);
            lstEmployees.TabIndex = 0;
            lstEmployees.SelectedIndexChanged += LstEmployees_SelectedIndexChanged;
            // 
            // grpEdit
            // 
            grpEdit.Controls.Add(btnApplyEdit);
            grpEdit.Controls.Add(txtEditSalary);
            grpEdit.Controls.Add(lblEditSalary);
            grpEdit.Controls.Add(cmbEditPosition);
            grpEdit.Controls.Add(lblEditPosition);
            grpEdit.Location = new Point(634, 431);
            grpEdit.Margin = new Padding(3, 4, 3, 4);
            grpEdit.Name = "grpEdit";
            grpEdit.Padding = new Padding(3, 4, 3, 4);
            grpEdit.Size = new Size(377, 187);
            grpEdit.TabIndex = 4;
            grpEdit.TabStop = false;
            grpEdit.Text = "5. Редактирование выбранного";
            // 
            // btnApplyEdit
            // 
            btnApplyEdit.Enabled = false;
            btnApplyEdit.Location = new Point(160, 123);
            btnApplyEdit.Margin = new Padding(3, 4, 3, 4);
            btnApplyEdit.Name = "btnApplyEdit";
            btnApplyEdit.Size = new Size(194, 47);
            btnApplyEdit.TabIndex = 4;
            btnApplyEdit.Text = "Сохранить изменения";
            btnApplyEdit.UseVisualStyleBackColor = true;
            btnApplyEdit.Click += BtnApplyEdit_Click;
            // 
            // txtEditSalary
            // 
            txtEditSalary.Location = new Point(160, 79);
            txtEditSalary.Margin = new Padding(3, 4, 3, 4);
            txtEditSalary.Name = "txtEditSalary";
            txtEditSalary.Size = new Size(194, 27);
            txtEditSalary.TabIndex = 3;
            // 
            // lblEditSalary
            // 
            lblEditSalary.AutoSize = true;
            lblEditSalary.Location = new Point(17, 83);
            lblEditSalary.Name = "lblEditSalary";
            lblEditSalary.Size = new Size(76, 20);
            lblEditSalary.TabIndex = 2;
            lblEditSalary.Text = "Зарплата:";
            // 
            // cmbEditPosition
            // 
            cmbEditPosition.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEditPosition.FormattingEnabled = true;
            cmbEditPosition.Items.AddRange(new object[] { "Инженер", "Менеджер", "Учёный" });
            cmbEditPosition.Location = new Point(160, 36);
            cmbEditPosition.Margin = new Padding(3, 4, 3, 4);
            cmbEditPosition.Name = "cmbEditPosition";
            cmbEditPosition.Size = new Size(194, 28);
            cmbEditPosition.TabIndex = 1;
            // 
            // lblEditPosition
            // 
            lblEditPosition.AutoSize = true;
            lblEditPosition.Location = new Point(17, 40);
            lblEditPosition.Name = "lblEditPosition";
            lblEditPosition.Size = new Size(89, 20);
            lblEditPosition.TabIndex = 0;
            lblEditPosition.Text = "Должность:";
            // 
            // grpResult
            // 
            grpResult.Controls.Add(txtResult);
            grpResult.Location = new Point(14, 628);
            grpResult.Margin = new Padding(3, 4, 3, 4);
            grpResult.Name = "grpResult";
            grpResult.Padding = new Padding(3, 4, 3, 4);
            grpResult.Size = new Size(998, 209);
            grpResult.TabIndex = 5;
            grpResult.TabStop = false;
            grpResult.Text = "6. Результат — GetInfo() и расчёт зарплаты";
            // 
            // txtResult
            // 
            txtResult.BackColor = SystemColors.Window;
            txtResult.Location = new Point(17, 37);
            txtResult.Margin = new Padding(3, 4, 3, 4);
            txtResult.Multiline = true;
            txtResult.Name = "txtResult";
            txtResult.ReadOnly = true;
            txtResult.ScrollBars = ScrollBars.Vertical;
            txtResult.Size = new Size(959, 155);
            txtResult.TabIndex = 0;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1025, 853);
            Controls.Add(grpResult);
            Controls.Add(grpEdit);
            Controls.Add(grpEmployees);
            Controls.Add(grpDecorators);
            Controls.Add(grpBank);
            Controls.Add(grpCreate);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Практическая работа №6";
            Load += MainForm_Load;
            grpCreate.ResumeLayout(false);
            grpCreate.PerformLayout();
            grpBank.ResumeLayout(false);
            grpBank.PerformLayout();
            grpDecorators.ResumeLayout(false);
            grpDegree.ResumeLayout(false);
            grpDegree.PerformLayout();
            grpEnglish.ResumeLayout(false);
            grpEnglish.PerformLayout();
            grpEmployees.ResumeLayout(false);
            grpEdit.ResumeLayout(false);
            grpEdit.PerformLayout();
            grpResult.ResumeLayout(false);
            grpResult.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpCreate;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblSalary;
        private System.Windows.Forms.TextBox txtSalary;
        private System.Windows.Forms.Label lblPosition;
        private System.Windows.Forms.ComboBox cmbPosition;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.GroupBox grpBank;
        private System.Windows.Forms.RadioButton rbSberbank;
        private System.Windows.Forms.RadioButton rbGazprom;
        private System.Windows.Forms.Label lblBankHint;
        private System.Windows.Forms.GroupBox grpDecorators;
        private System.Windows.Forms.GroupBox grpEnglish;
        private System.Windows.Forms.Label lblExamTitle;
        private System.Windows.Forms.TextBox txtExamTitle;
        private System.Windows.Forms.Label lblExamYear;
        private System.Windows.Forms.TextBox txtExamYear;
        private System.Windows.Forms.Button btnAddEnglish;
        private System.Windows.Forms.GroupBox grpDegree;
        private System.Windows.Forms.Label lblDissertation;
        private System.Windows.Forms.TextBox txtDissertation;
        private System.Windows.Forms.Label lblScienceArea;
        private System.Windows.Forms.TextBox txtScienceArea;
        private System.Windows.Forms.Label lblDefenseYear;
        private System.Windows.Forms.TextBox txtDefenseYear;
        private System.Windows.Forms.Button btnAddDegree;
        private System.Windows.Forms.GroupBox grpEmployees;
        private System.Windows.Forms.ListBox lstEmployees;
        private System.Windows.Forms.GroupBox grpEdit;
        private System.Windows.Forms.Label lblEditPosition;
        private System.Windows.Forms.ComboBox cmbEditPosition;
        private System.Windows.Forms.Label lblEditSalary;
        private System.Windows.Forms.TextBox txtEditSalary;
        private System.Windows.Forms.Button btnApplyEdit;
        private System.Windows.Forms.GroupBox grpResult;
        private System.Windows.Forms.TextBox txtResult;
    }
}

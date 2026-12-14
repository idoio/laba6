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
            this.grpCreate = new System.Windows.Forms.GroupBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblSalary = new System.Windows.Forms.Label();
            this.txtSalary = new System.Windows.Forms.TextBox();
            this.lblPosition = new System.Windows.Forms.Label();
            this.cmbPosition = new System.Windows.Forms.ComboBox();
            this.btnCreate = new System.Windows.Forms.Button();
            this.grpBank = new System.Windows.Forms.GroupBox();
            this.rbSberbank = new System.Windows.Forms.RadioButton();
            this.rbGazprom = new System.Windows.Forms.RadioButton();
            this.lblBankHint = new System.Windows.Forms.Label();
            this.grpDecorators = new System.Windows.Forms.GroupBox();
            this.grpEnglish = new System.Windows.Forms.GroupBox();
            this.lblExamTitle = new System.Windows.Forms.Label();
            this.txtExamTitle = new System.Windows.Forms.TextBox();
            this.lblExamYear = new System.Windows.Forms.Label();
            this.txtExamYear = new System.Windows.Forms.TextBox();
            this.btnAddEnglish = new System.Windows.Forms.Button();
            this.grpDegree = new System.Windows.Forms.GroupBox();
            this.lblDissertation = new System.Windows.Forms.Label();
            this.txtDissertation = new System.Windows.Forms.TextBox();
            this.lblScienceArea = new System.Windows.Forms.Label();
            this.txtScienceArea = new System.Windows.Forms.TextBox();
            this.lblDefenseYear = new System.Windows.Forms.Label();
            this.txtDefenseYear = new System.Windows.Forms.TextBox();
            this.btnAddDegree = new System.Windows.Forms.Button();
            this.grpEmployees = new System.Windows.Forms.GroupBox();
            this.lstEmployees = new System.Windows.Forms.ListBox();
            this.grpEdit = new System.Windows.Forms.GroupBox();
            this.lblEditPosition = new System.Windows.Forms.Label();
            this.cmbEditPosition = new System.Windows.Forms.ComboBox();
            this.lblEditSalary = new System.Windows.Forms.Label();
            this.txtEditSalary = new System.Windows.Forms.TextBox();
            this.btnApplyEdit = new System.Windows.Forms.Button();
            this.grpResult = new System.Windows.Forms.GroupBox();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.grpCreate.SuspendLayout();
            this.grpBank.SuspendLayout();
            this.grpDecorators.SuspendLayout();
            this.grpEnglish.SuspendLayout();
            this.grpDegree.SuspendLayout();
            this.grpEmployees.SuspendLayout();
            this.grpEdit.SuspendLayout();
            this.grpResult.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpCreate
            // 
            this.grpCreate.Controls.Add(this.btnCreate);
            this.grpCreate.Controls.Add(this.cmbPosition);
            this.grpCreate.Controls.Add(this.lblPosition);
            this.grpCreate.Controls.Add(this.txtSalary);
            this.grpCreate.Controls.Add(this.lblSalary);
            this.grpCreate.Controls.Add(this.txtName);
            this.grpCreate.Controls.Add(this.lblName);
            this.grpCreate.Location = new System.Drawing.Point(12, 12);
            this.grpCreate.Name = "grpCreate";
            this.grpCreate.Size = new System.Drawing.Size(430, 120);
            this.grpCreate.TabIndex = 0;
            this.grpCreate.TabStop = false;
            this.grpCreate.Text = "1. Создание сотрудника";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(15, 30);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(32, 15);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Имя:";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(110, 27);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(150, 23);
            this.txtName.TabIndex = 1;
            // 
            // lblSalary
            // 
            this.lblSalary.AutoSize = true;
            this.lblSalary.Location = new System.Drawing.Point(15, 62);
            this.lblSalary.Name = "lblSalary";
            this.lblSalary.Size = new System.Drawing.Size(60, 15);
            this.lblSalary.TabIndex = 2;
            this.lblSalary.Text = "Зарплата:";
            // 
            // txtSalary
            // 
            this.txtSalary.Location = new System.Drawing.Point(110, 59);
            this.txtSalary.Name = "txtSalary";
            this.txtSalary.Size = new System.Drawing.Size(150, 23);
            this.txtSalary.TabIndex = 3;
            // 
            // lblPosition
            // 
            this.lblPosition.AutoSize = true;
            this.lblPosition.Location = new System.Drawing.Point(15, 94);
            this.lblPosition.Name = "lblPosition";
            this.lblPosition.Size = new System.Drawing.Size(74, 15);
            this.lblPosition.TabIndex = 4;
            this.lblPosition.Text = "Должность:";
            // 
            // cmbPosition
            // 
            this.cmbPosition.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPosition.FormattingEnabled = true;
            this.cmbPosition.Items.AddRange(new object[] {
            "Инженер",
            "Менеджер",
            "Учёный"});
            this.cmbPosition.Location = new System.Drawing.Point(110, 91);
            this.cmbPosition.Name = "cmbPosition";
            this.cmbPosition.Size = new System.Drawing.Size(150, 23);
            this.cmbPosition.TabIndex = 5;
            // 
            // btnCreate
            // 
            this.btnCreate.Location = new System.Drawing.Point(285, 55);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(125, 40);
            this.btnCreate.TabIndex = 6;
            this.btnCreate.Text = "Создать";
            this.btnCreate.UseVisualStyleBackColor = true;
            this.btnCreate.Click += new System.EventHandler(this.BtnCreate_Click);
            // 
            // grpBank
            // 
            this.grpBank.Controls.Add(this.lblBankHint);
            this.grpBank.Controls.Add(this.rbGazprom);
            this.grpBank.Controls.Add(this.rbSberbank);
            this.grpBank.Location = new System.Drawing.Point(455, 12);
            this.grpBank.Name = "grpBank";
            this.grpBank.Size = new System.Drawing.Size(430, 120);
            this.grpBank.TabIndex = 1;
            this.grpBank.TabStop = false;
            this.grpBank.Text = "2. Банковский сервис (паттерн Стратегия)";
            // 
            // rbSberbank
            // 
            this.rbSberbank.AutoSize = true;
            this.rbSberbank.Checked = true;
            this.rbSberbank.Location = new System.Drawing.Point(15, 35);
            this.rbSberbank.Name = "rbSberbank";
            this.rbSberbank.Size = new System.Drawing.Size(177, 19);
            this.rbSberbank.TabIndex = 0;
            this.rbSberbank.TabStop = true;
            this.rbSberbank.Text = "Сбербанк - комиссия 1%";
            this.rbSberbank.UseVisualStyleBackColor = true;
            this.rbSberbank.CheckedChanged += new System.EventHandler(this.Bank_CheckedChanged);
            // 
            // rbGazprom
            // 
            this.rbGazprom.AutoSize = true;
            this.rbGazprom.Location = new System.Drawing.Point(15, 65);
            this.rbGazprom.Name = "rbGazprom";
            this.rbGazprom.Size = new System.Drawing.Size(206, 19);
            this.rbGazprom.TabIndex = 1;
            this.rbGazprom.Text = "Газпромбанк - комиссия 1,5%";
            this.rbGazprom.UseVisualStyleBackColor = true;
            this.rbGazprom.CheckedChanged += new System.EventHandler(this.Bank_CheckedChanged);
            // 
            // lblBankHint
            // 
            this.lblBankHint.AutoSize = true;
            this.lblBankHint.ForeColor = System.Drawing.Color.Gray;
            this.lblBankHint.Location = new System.Drawing.Point(15, 98);
            this.lblBankHint.Name = "lblBankHint";
            this.lblBankHint.Size = new System.Drawing.Size(285, 15);
            this.lblBankHint.TabIndex = 2;
            // 
            // grpDecorators
            // 
            this.grpDecorators.Controls.Add(this.grpDegree);
            this.grpDecorators.Controls.Add(this.grpEnglish);
            this.grpDecorators.Location = new System.Drawing.Point(12, 140);
            this.grpDecorators.Name = "grpDecorators";
            this.grpDecorators.Size = new System.Drawing.Size(873, 175);
            this.grpDecorators.TabIndex = 2;
            this.grpDecorators.TabStop = false;
            this.grpDecorators.Text = "3. Характеристики";
            // 
            // grpEnglish
            // 
            this.grpEnglish.Controls.Add(this.btnAddEnglish);
            this.grpEnglish.Controls.Add(this.txtExamYear);
            this.grpEnglish.Controls.Add(this.lblExamYear);
            this.grpEnglish.Controls.Add(this.txtExamTitle);
            this.grpEnglish.Controls.Add(this.lblExamTitle);
            this.grpEnglish.Location = new System.Drawing.Point(15, 26);
            this.grpEnglish.Name = "grpEnglish";
            this.grpEnglish.Size = new System.Drawing.Size(410, 142);
            this.grpEnglish.TabIndex = 0;
            this.grpEnglish.TabStop = false;
            this.grpEnglish.Text = "Сертификат английского (Intermediate)";
            // 
            // lblExamTitle
            // 
            this.lblExamTitle.AutoSize = true;
            this.lblExamTitle.Location = new System.Drawing.Point(12, 30);
            this.lblExamTitle.Name = "lblExamTitle";
            this.lblExamTitle.Size = new System.Drawing.Size(87, 15);
            this.lblExamTitle.TabIndex = 0;
            this.lblExamTitle.Text = "Наименование:";
            // 
            // txtExamTitle
            // 
            this.txtExamTitle.Location = new System.Drawing.Point(130, 27);
            this.txtExamTitle.Name = "txtExamTitle";
            this.txtExamTitle.Size = new System.Drawing.Size(260, 23);
            this.txtExamTitle.TabIndex = 1;
            // 
            // lblExamYear
            // 
            this.lblExamYear.AutoSize = true;
            this.lblExamYear.Location = new System.Drawing.Point(12, 62);
            this.lblExamYear.Name = "lblExamYear";
            this.lblExamYear.Size = new System.Drawing.Size(32, 15);
            this.lblExamYear.TabIndex = 2;
            this.lblExamYear.Text = "Год:";
            // 
            // txtExamYear
            // 
            this.txtExamYear.Location = new System.Drawing.Point(130, 59);
            this.txtExamYear.Name = "txtExamYear";
            this.txtExamYear.Size = new System.Drawing.Size(100, 23);
            this.txtExamYear.TabIndex = 3;
            // 
            // btnAddEnglish
            // 
            this.btnAddEnglish.Location = new System.Drawing.Point(130, 92);
            this.btnAddEnglish.Name = "btnAddEnglish";
            this.btnAddEnglish.Size = new System.Drawing.Size(260, 32);
            this.btnAddEnglish.TabIndex = 4;
            this.btnAddEnglish.Text = "Добавить английский";
            this.btnAddEnglish.UseVisualStyleBackColor = true;
            this.btnAddEnglish.Click += new System.EventHandler(this.BtnAddEnglish_Click);
            // 
            // grpDegree
            // 
            this.grpDegree.Controls.Add(this.btnAddDegree);
            this.grpDegree.Controls.Add(this.txtDefenseYear);
            this.grpDegree.Controls.Add(this.lblDefenseYear);
            this.grpDegree.Controls.Add(this.txtScienceArea);
            this.grpDegree.Controls.Add(this.lblScienceArea);
            this.grpDegree.Controls.Add(this.txtDissertation);
            this.grpDegree.Controls.Add(this.lblDissertation);
            this.grpDegree.Location = new System.Drawing.Point(445, 26);
            this.grpDegree.Name = "grpDegree";
            this.grpDegree.Size = new System.Drawing.Size(410, 142);
            this.grpDegree.TabIndex = 1;
            this.grpDegree.TabStop = false;
            this.grpDegree.Text = "Учёная степень";
            // 
            // lblDissertation
            // 
            this.lblDissertation.AutoSize = true;
            this.lblDissertation.Location = new System.Drawing.Point(12, 30);
            this.lblDissertation.Name = "lblDissertation";
            this.lblDissertation.Size = new System.Drawing.Size(109, 15);
            this.lblDissertation.TabIndex = 0;
            this.lblDissertation.Text = "Тема диссертации:";
            // 
            // txtDissertation
            // 
            this.txtDissertation.Location = new System.Drawing.Point(140, 27);
            this.txtDissertation.Name = "txtDissertation";
            this.txtDissertation.Size = new System.Drawing.Size(250, 23);
            this.txtDissertation.TabIndex = 1;
            // 
            // lblScienceArea
            // 
            this.lblScienceArea.AutoSize = true;
            this.lblScienceArea.Location = new System.Drawing.Point(12, 62);
            this.lblScienceArea.Name = "lblScienceArea";
            this.lblScienceArea.Size = new System.Drawing.Size(86, 15);
            this.lblScienceArea.TabIndex = 2;
            this.lblScienceArea.Text = "Область наук:";
            // 
            // txtScienceArea
            // 
            this.txtScienceArea.Location = new System.Drawing.Point(140, 59);
            this.txtScienceArea.Name = "txtScienceArea";
            this.txtScienceArea.Size = new System.Drawing.Size(250, 23);
            this.txtScienceArea.TabIndex = 3;
            // 
            // lblDefenseYear
            // 
            this.lblDefenseYear.AutoSize = true;
            this.lblDefenseYear.Location = new System.Drawing.Point(12, 83);
            this.lblDefenseYear.Name = "lblDefenseYear";
            this.lblDefenseYear.Size = new System.Drawing.Size(75, 15);
            this.lblDefenseYear.TabIndex = 4;
            this.lblDefenseYear.Text = "Год защиты:";
            // 
            // txtDefenseYear
            // 
            this.txtDefenseYear.Location = new System.Drawing.Point(140, 80);
            this.txtDefenseYear.Name = "txtDefenseYear";
            this.txtDefenseYear.Size = new System.Drawing.Size(100, 23);
            this.txtDefenseYear.TabIndex = 5;
            // 
            // btnAddDegree
            // 
            this.btnAddDegree.Location = new System.Drawing.Point(140, 108);
            this.btnAddDegree.Name = "btnAddDegree";
            this.btnAddDegree.Size = new System.Drawing.Size(250, 28);
            this.btnAddDegree.TabIndex = 6;
            this.btnAddDegree.Text = "Добавить степень";
            this.btnAddDegree.UseVisualStyleBackColor = true;
            this.btnAddDegree.Click += new System.EventHandler(this.BtnAddDegree_Click);
            // 
            // grpEmployees
            // 
            this.grpEmployees.Controls.Add(this.lstEmployees);
            this.grpEmployees.Location = new System.Drawing.Point(12, 323);
            this.grpEmployees.Name = "grpEmployees";
            this.grpEmployees.Size = new System.Drawing.Size(530, 140);
            this.grpEmployees.TabIndex = 3;
            this.grpEmployees.TabStop = false;
            this.grpEmployees.Text = "4. Сотрудники";
            // 
            // lstEmployees
            // 
            this.lstEmployees.FormattingEnabled = true;
            this.lstEmployees.ItemHeight = 15;
            this.lstEmployees.Location = new System.Drawing.Point(15, 25);
            this.lstEmployees.Name = "lstEmployees";
            this.lstEmployees.Size = new System.Drawing.Size(500, 103);
            this.lstEmployees.TabIndex = 0;
            this.lstEmployees.SelectedIndexChanged += new System.EventHandler(this.LstEmployees_SelectedIndexChanged);
            // 
            // grpEdit
            // 
            this.grpEdit.Controls.Add(this.btnApplyEdit);
            this.grpEdit.Controls.Add(this.txtEditSalary);
            this.grpEdit.Controls.Add(this.lblEditSalary);
            this.grpEdit.Controls.Add(this.cmbEditPosition);
            this.grpEdit.Controls.Add(this.lblEditPosition);
            this.grpEdit.Location = new System.Drawing.Point(555, 323);
            this.grpEdit.Name = "grpEdit";
            this.grpEdit.Size = new System.Drawing.Size(330, 140);
            this.grpEdit.TabIndex = 4;
            this.grpEdit.TabStop = false;
            this.grpEdit.Text = "5. Редактирование выбранного";
            // 
            // lblEditPosition
            // 
            this.lblEditPosition.AutoSize = true;
            this.lblEditPosition.Location = new System.Drawing.Point(15, 30);
            this.lblEditPosition.Name = "lblEditPosition";
            this.lblEditPosition.Size = new System.Drawing.Size(74, 15);
            this.lblEditPosition.TabIndex = 0;
            this.lblEditPosition.Text = "Должность:";
            // 
            // cmbEditPosition
            // 
            this.cmbEditPosition.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEditPosition.FormattingEnabled = true;
            this.cmbEditPosition.Items.AddRange(new object[] {
            "Инженер",
            "Менеджер",
            "Учёный"});
            this.cmbEditPosition.Location = new System.Drawing.Point(140, 27);
            this.cmbEditPosition.Name = "cmbEditPosition";
            this.cmbEditPosition.Size = new System.Drawing.Size(170, 23);
            this.cmbEditPosition.TabIndex = 1;
            // 
            // lblEditSalary
            // 
            this.lblEditSalary.AutoSize = true;
            this.lblEditSalary.Location = new System.Drawing.Point(15, 62);
            this.lblEditSalary.Name = "lblEditSalary";
            this.lblEditSalary.Size = new System.Drawing.Size(60, 15);
            this.lblEditSalary.TabIndex = 2;
            this.lblEditSalary.Text = "Зарплата:";
            // 
            // txtEditSalary
            // 
            this.txtEditSalary.Location = new System.Drawing.Point(140, 59);
            this.txtEditSalary.Name = "txtEditSalary";
            this.txtEditSalary.Size = new System.Drawing.Size(170, 23);
            this.txtEditSalary.TabIndex = 3;
            // 
            // btnApplyEdit
            // 
            this.btnApplyEdit.Enabled = false;
            this.btnApplyEdit.Location = new System.Drawing.Point(140, 92);
            this.btnApplyEdit.Name = "btnApplyEdit";
            this.btnApplyEdit.Size = new System.Drawing.Size(170, 35);
            this.btnApplyEdit.TabIndex = 4;
            this.btnApplyEdit.Text = "Сохранить изменения";
            this.btnApplyEdit.UseVisualStyleBackColor = true;
            this.btnApplyEdit.Click += new System.EventHandler(this.BtnApplyEdit_Click);
            // 
            // grpResult
            // 
            this.grpResult.Controls.Add(this.txtResult);
            this.grpResult.Location = new System.Drawing.Point(12, 471);
            this.grpResult.Name = "grpResult";
            this.grpResult.Size = new System.Drawing.Size(873, 157);
            this.grpResult.TabIndex = 5;
            this.grpResult.TabStop = false;
            this.grpResult.Text = "6. Результат — GetInfo() и расчёт зарплаты";
            // 
            // txtResult
            // 
            this.txtResult.BackColor = System.Drawing.SystemColors.Window;
            this.txtResult.Location = new System.Drawing.Point(15, 28);
            this.txtResult.Multiline = true;
            this.txtResult.Name = "txtResult";
            this.txtResult.ReadOnly = true;
            this.txtResult.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtResult.Size = new System.Drawing.Size(840, 117);
            this.txtResult.TabIndex = 0;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(897, 640);
            this.Controls.Add(this.grpResult);
            this.Controls.Add(this.grpEdit);
            this.Controls.Add(this.grpEmployees);
            this.Controls.Add(this.grpDecorators);
            this.Controls.Add(this.grpBank);
            this.Controls.Add(this.grpCreate);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Практическая работа №6";
            this.grpCreate.ResumeLayout(false);
            this.grpCreate.PerformLayout();
            this.grpBank.ResumeLayout(false);
            this.grpBank.PerformLayout();
            this.grpDecorators.ResumeLayout(false);
            this.grpEnglish.ResumeLayout(false);
            this.grpEnglish.PerformLayout();
            this.grpDegree.ResumeLayout(false);
            this.grpDegree.PerformLayout();
            this.grpEmployees.ResumeLayout(false);
            this.grpEdit.ResumeLayout(false);
            this.grpEdit.PerformLayout();
            this.grpResult.ResumeLayout(false);
            this.grpResult.PerformLayout();
            this.ResumeLayout(false);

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

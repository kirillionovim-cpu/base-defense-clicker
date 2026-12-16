#nullable enable
namespace ИГРА
{
    partial class FormMenu
    {
        private System.ComponentModel.IContainer? components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing)
                components?.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblName = new Label();
            txtPlayerName = new TextBox();
            lblDifficulty = new Label();
            cmbDifficulty = new ComboBox();
            btnPlay = new Button();
            btnRules = new Button();
            btnRecords = new Button();
            btnExit = new Button();
            SuspendLayout();
            lblTitle.Location = new Point(35, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(370, 65);
            lblTitle.Text = "Симулятор\nСпециальной операции";
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblName.Location = new Point(55, 90);
            lblName.Name = "lblName";
            lblName.Size = new Size(330, 25);
            lblName.Text = "Имя игрока:";
            txtPlayerName.Location = new Point(55, 120);
            txtPlayerName.Name = "txtPlayerName";
            txtPlayerName.Size = new Size(330, 30);
            txtPlayerName.MaxLength = 24;
            txtPlayerName.TabIndex = 0;
            lblDifficulty.Location = new Point(55, 165);
            lblDifficulty.Name = "lblDifficulty";
            lblDifficulty.Size = new Size(330, 25);
            lblDifficulty.Text = "Сложность:";
            cmbDifficulty.Location = new Point(55, 195);
            cmbDifficulty.Name = "cmbDifficulty";
            cmbDifficulty.Size = new Size(330, 30);
            cmbDifficulty.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDifficulty.Items.AddRange(new object[] { "Лёгкая", "Средняя", "Сложная" });
            cmbDifficulty.TabIndex = 1;
            btnPlay.Location = new Point(55, 245);
            btnPlay.Name = "btnPlay";
            btnPlay.Size = new Size(330, 40);
            btnPlay.Text = "Начать";
            btnPlay.Click += btnPlay_Click;
            btnPlay.TabIndex = 2;
            btnRules.Location = new Point(55, 295);
            btnRules.Name = "btnRules";
            btnRules.Size = new Size(330, 40);
            btnRules.Text = "Правила / Управление";
            btnRules.Click += btnRules_Click;
            btnRules.TabIndex = 3;
            btnRecords.Location = new Point(55, 345);
            btnRecords.Name = "btnRecords";
            btnRecords.Size = new Size(330, 40);
            btnRecords.Text = "Таблица рекордов";
            btnRecords.Click += btnRecords_Click;
            btnRecords.TabIndex = 4;
            btnExit.Location = new Point(55, 395);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(330, 40);
            btnExit.Text = "Выход";
            btnExit.Click += btnExit_Click;
            btnExit.TabIndex = 5;
            Controls.Add(lblTitle);
            Controls.Add(lblName);
            Controls.Add(txtPlayerName);
            Controls.Add(lblDifficulty);
            Controls.Add(cmbDifficulty);
            Controls.Add(btnPlay);
            Controls.Add(btnRules);
            Controls.Add(btnRecords);
            Controls.Add(btnExit);
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Font = new Font("Segoe UI", 11F);
            ClientSize = new Size(440, 470);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Name = "FormMenu";
            Text = "Симулятор Специальной операции — меню";
            ResumeLayout(false);
            PerformLayout();
        }
        private Label lblTitle = null!;
        private Label lblName = null!;
        private TextBox txtPlayerName = null!;
        private Label lblDifficulty = null!;
        private ComboBox cmbDifficulty = null!;
        private Button btnPlay = null!;
        private Button btnRules = null!;
        private Button btnRecords = null!;
        private Button btnExit = null!;
    }
}

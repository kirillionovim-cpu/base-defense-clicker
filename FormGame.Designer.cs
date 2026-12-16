#nullable enable
namespace ИГРА
{
    partial class FormGame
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
            components = new System.ComponentModel.Container();
            moveTimer = new System.Windows.Forms.Timer(components);
            clockTimer = new System.Windows.Forms.Timer(components);
            lblScore = new Label();
            lblLives = new Label();
            lblTime = new Label();
            lblHint = new Label();
            pnlArena = new Panel();
            lblBase = new Label();
            btnEnemy = new Button();
            lblCoins = new Label();
            lblDamage = new Label();
            btnUpgrade = new Button();
            lblBonus = new Label();
            btnMenu = new Button();
            SuspendLayout();
            lblScore.Location = new Point(20, 20);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(180, 30);
            lblScore.Text = "Очки: 0";
            lblLives.Location = new Point(220, 20);
            lblLives.Name = "lblLives";
            lblLives.Size = new Size(210, 30);
            lblLives.Text = "Жизни базы: 3";
            lblTime.Location = new Point(440, 20);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(150, 30);
            lblTime.Text = "Время: 45 с";
            lblHint.Location = new Point(20, 65);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(760, 30);
            lblHint.Text = "Кликайте по UA левой кнопкой мыши. Защитите базу 45 секунд.";
            pnlArena.Location = new Point(20, 110);
            pnlArena.Name = "pnlArena";
            pnlArena.Size = new Size(540, 280);
            pnlArena.BackColor = Color.WhiteSmoke;
            pnlArena.BorderStyle = BorderStyle.FixedSingle;
            lblBase.Location = new Point(10, 10);
            lblBase.Name = "lblBase";
            lblBase.Size = new Size(55, 258);
            lblBase.Text = "Б\nА\nЗ\nА";
            lblBase.BackColor = Color.LightSteelBlue;
            lblBase.TextAlign = ContentAlignment.MiddleCenter;
            btnEnemy.Location = new Point(445, 100);
            btnEnemy.Name = "btnEnemy";
            btnEnemy.Size = new Size(80, 65);
            btnEnemy.Text = "UA\nHP: 2";
            btnEnemy.BackColor = Color.Tomato;
            btnEnemy.UseVisualStyleBackColor = false;
            btnEnemy.TabStop = false;
            btnEnemy.MouseDown += btnEnemy_MouseDown;
            lblCoins.Location = new Point(585, 115);
            lblCoins.Name = "lblCoins";
            lblCoins.Size = new Size(200, 30);
            lblCoins.Text = "Монеты: 0";
            lblDamage.Location = new Point(585, 155);
            lblDamage.Name = "lblDamage";
            lblDamage.Size = new Size(200, 30);
            lblDamage.Text = "Урон клика: 1";
            btnUpgrade.Location = new Point(585, 205);
            btnUpgrade.Name = "btnUpgrade";
            btnUpgrade.Size = new Size(190, 65);
            btnUpgrade.Text = "+1 урон\nЦена: 20";
            btnUpgrade.Click += btnUpgrade_Click;
            lblBonus.Location = new Point(585, 290);
            lblBonus.Name = "lblBonus";
            lblBonus.Size = new Size(190, 100);
            lblBonus.Text = "Золотой UA:\n20 очков и монет.\nОбычный: 10.";
            btnMenu.Location = new Point(20, 405);
            btnMenu.Name = "btnMenu";
            btnMenu.Size = new Size(200, 35);
            btnMenu.Text = "В главное меню";
            btnMenu.Click += btnMenu_Click;
            Controls.Add(lblScore);
            Controls.Add(lblLives);
            Controls.Add(lblTime);
            Controls.Add(lblHint);
            Controls.Add(pnlArena);
            pnlArena.Controls.Add(lblBase);
            pnlArena.Controls.Add(btnEnemy);
            Controls.Add(lblCoins);
            Controls.Add(lblDamage);
            Controls.Add(btnUpgrade);
            Controls.Add(lblBonus);
            Controls.Add(btnMenu);
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Font = new Font("Segoe UI", 11F);
            ClientSize = new Size(800, 460);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Name = "FormGame";
            Text = "Симулятор Специальной операции";
            FormClosing += FormGame_FormClosing;
            moveTimer.Tick += moveTimer_Tick;
            clockTimer.Interval = 1000;
            clockTimer.Tick += clockTimer_Tick;
            ResumeLayout(false);
            PerformLayout();
        }
        private Label lblScore = null!;
        private Label lblLives = null!;
        private Label lblTime = null!;
        private Label lblHint = null!;
        private Panel pnlArena = null!;
        private Label lblBase = null!;
        private Button btnEnemy = null!;
        private Label lblCoins = null!;
        private Label lblDamage = null!;
        private Button btnUpgrade = null!;
        private Label lblBonus = null!;
        private Button btnMenu = null!;
        private System.Windows.Forms.Timer moveTimer = null!;
        private System.Windows.Forms.Timer clockTimer = null!;
    }
}

#nullable enable
namespace ИГРА
{
    partial class FormRules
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
            lblRules = new Label();
            btnBack = new Button();
            SuspendLayout();
            lblTitle.Location = new Point(25, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(570, 40);
            lblTitle.Text = "Правила и управление";
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblRules.Location = new Point(25, 80);
            lblRules.Name = "lblRules";
            lblRules.Size = new Size(570, 330);
            lblRules.Text = "Цель: сохранить хотя бы 1 из 3 жизней базы за 45 секунд.\n\nЛКМ по UA — нанести урон. При нуле HP UA исчезает.\nUA дошёл до базы — минус 1 жизнь.\nОбычный UA: +10 очков и монет; золотой: +20.\nКнопка «+1 урон» покупает улучшение за монеты.\nПервая покупка — 20 монет, каждая следующая на 20 дороже.\n\nЛёгкая: 2 HP, шаг каждые 100 мс; средняя: 3 HP / 80 мс;\nсложная: 4 HP / 60 мс. Очки при покупке не тратятся.\nКрестик или «В главное меню» прерывает партию без записи.\nРекорды хранятся до выхода из программы.";
            btnBack.Location = new Point(195, 435);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(230, 40);
            btnBack.Text = "В главное меню";
            btnBack.Click += btnBack_Click;
            Controls.Add(lblTitle);
            Controls.Add(lblRules);
            Controls.Add(btnBack);
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Font = new Font("Segoe UI", 11F);
            ClientSize = new Size(620, 495);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Name = "FormRules";
            Text = "Симулятор Специальной операции — правила";
            ResumeLayout(false);
            PerformLayout();
        }
        private Label lblTitle = null!;
        private Label lblRules = null!;
        private Button btnBack = null!;
    }
}

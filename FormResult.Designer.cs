#nullable enable
namespace ИГРА
{
    partial class FormResult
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
            lblPlayer = new Label();
            lblScore = new Label();
            btnPlayAgain = new Button();
            btnMenu = new Button();
            SuspendLayout();
            lblTitle.Location = new Point(25, 25);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(410, 45);
            lblTitle.Text = "Результат";
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblPlayer.Location = new Point(25, 95);
            lblPlayer.Name = "lblPlayer";
            lblPlayer.Size = new Size(410, 30);
            lblPlayer.Text = "Игрок:";
            lblScore.Location = new Point(25, 140);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(410, 30);
            lblScore.Text = "Очки:";
            btnPlayAgain.Location = new Point(25, 215);
            btnPlayAgain.Name = "btnPlayAgain";
            btnPlayAgain.Size = new Size(195, 50);
            btnPlayAgain.Text = "Начать заново";
            btnPlayAgain.Click += btnPlayAgain_Click;
            btnMenu.Location = new Point(240, 215);
            btnMenu.Name = "btnMenu";
            btnMenu.Size = new Size(195, 50);
            btnMenu.Text = "В главное меню";
            btnMenu.Click += btnMenu_Click;
            Controls.Add(lblTitle);
            Controls.Add(lblPlayer);
            Controls.Add(lblScore);
            Controls.Add(btnPlayAgain);
            Controls.Add(btnMenu);
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Font = new Font("Segoe UI", 11F);
            ClientSize = new Size(460, 310);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Name = "FormResult";
            Text = "Симулятор Специальной операции — результат";
            ResumeLayout(false);
            PerformLayout();
        }
        private Label lblTitle = null!;
        private Label lblPlayer = null!;
        private Label lblScore = null!;
        private Button btnPlayAgain = null!;
        private Button btnMenu = null!;
    }
}

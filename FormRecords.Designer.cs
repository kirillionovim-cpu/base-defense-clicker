#nullable enable
namespace ИГРА
{
    partial class FormRecords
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
            lstRecords = new ListBox();
            btnBack = new Button();
            SuspendLayout();
            lblTitle.Location = new Point(20, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(640, 40);
            lblTitle.Text = "Результаты текущего запуска";
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lstRecords.Location = new Point(20, 75);
            lstRecords.Name = "lstRecords";
            lstRecords.Size = new Size(640, 230);
            lstRecords.HorizontalScrollbar = true;
            btnBack.Location = new Point(225, 325);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(230, 40);
            btnBack.Text = "В главное меню";
            btnBack.Click += btnBack_Click;
            Controls.Add(lblTitle);
            Controls.Add(lstRecords);
            Controls.Add(btnBack);
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Font = new Font("Segoe UI", 11F);
            ClientSize = new Size(680, 390);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Name = "FormRecords";
            Text = "Симулятор Специальной операции — рекорды";
            ResumeLayout(false);
            PerformLayout();
        }
        private Label lblTitle = null!;
        private ListBox lstRecords = null!;
        private Button btnBack = null!;
    }
}

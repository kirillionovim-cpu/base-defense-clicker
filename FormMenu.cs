namespace ИГРА
{
    public partial class FormMenu : Form
    {
        public FormMenu()
        {
            InitializeComponent();
            cmbDifficulty.SelectedIndex = 0;
        }

        private void btnPlay_Click(object? sender, EventArgs e)
        {
            string playerName = txtPlayerName.Text.Trim();
            if (playerName == "")
            {
                MessageBox.Show(this, "Введите имя игрока!", "Имя игрока");
                txtPlayerName.Focus();
                return;
            }

            FormGame game = new FormGame(playerName, cmbDifficulty.Text, this);
            Hide();
            game.Show();
        }

        private void btnRules_Click(object? sender, EventArgs e)
        {
            using FormRules rules = new FormRules();
            rules.ShowDialog(this);
        }

        private void btnRecords_Click(object? sender, EventArgs e)
        {
            using FormRecords records = new FormRecords();
            records.ShowDialog(this);
        }

        private void btnExit_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}

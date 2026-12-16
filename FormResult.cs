namespace ИГРА
{
    public partial class FormResult : Form
    {
        public FormResult(string name, int points, bool victory)
        {
            InitializeComponent();
            lblTitle.Text = victory ? "База защищена!" : "База разрушена";
            lblPlayer.Text = "Игрок: " + name;
            lblScore.Text = "Очки: " + points;
        }

        private void btnPlayAgain_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Retry;
        }

        private void btnMenu_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}

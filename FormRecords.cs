namespace ИГРА
{
    public partial class FormRecords : Form
    {
        public static readonly List<string> Records = new List<string>();

        public FormRecords()
        {
            InitializeComponent();
            for (int i = Records.Count - 1; i >= 0; i--)
                lstRecords.Items.Add(Records[i]);
            if (Records.Count == 0)
                lstRecords.Items.Add("Пока нет завершённых партий.");
        }

        private void btnBack_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}

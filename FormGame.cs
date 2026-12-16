namespace ИГРА
{
    public partial class FormGame : Form
    {
        private readonly string playerName;
        private readonly string difficulty;
        private readonly FormMenu menu;
        private readonly Random random = new Random();
        private int score;
        private int coins;
        private int lives;
        private int timeLeft;
        private int damage;
        private int upgradePrice;
        private int enemyHealth;
        private int enemyMaxHealth;
        private int enemyReward;
        private bool gameEnded;

        public FormGame(string name, string level, FormMenu mainMenu)
        {
            InitializeComponent();
            playerName = name;
            difficulty = level;
            menu = mainMenu;
            Text = "Симулятор Специальной операции — " + playerName + " — " + difficulty;
            StartGame();
        }

        private void StartGame()
        {
            score = 0;
            coins = 0;
            lives = 3;
            timeLeft = 45;
            damage = 1;
            upgradePrice = 20;
            gameEnded = false;

            if (difficulty == "Лёгкая")
            {
                moveTimer.Interval = 100;
                enemyMaxHealth = 2;
            }
            else if (difficulty == "Средняя")
            {
                moveTimer.Interval = 80;
                enemyMaxHealth = 3;
            }
            else
            {
                moveTimer.Interval = 60;
                enemyMaxHealth = 4;
            }

            SpawnEnemy();
            UpdateStats();
            moveTimer.Start();
            clockTimer.Start();
        }

        private void SpawnEnemy()
        {
            enemyHealth = enemyMaxHealth;
            enemyReward = random.Next(5) == 0 ? 20 : 10;
            btnEnemy.BackColor = enemyReward == 20 ? Color.Gold : Color.Tomato;
            btnEnemy.Location = new Point(
                pnlArena.ClientSize.Width - btnEnemy.Width - 10,
                random.Next(20, pnlArena.ClientSize.Height - btnEnemy.Height - 20));
            btnEnemy.Text = "UA\nHP: " + enemyHealth;
        }

        private void MoveObjects()
        {
            btnEnemy.Left -= 6;
        }

        private void CheckCollision()
        {
            if (btnEnemy.Bounds.IntersectsWith(lblBase.Bounds))
            {
                lives--;
                if (lives == 0)
                {
                    EndGame(false);
                    return;
                }
                SpawnEnemy();
                UpdateStats();
            }
        }

        private void moveTimer_Tick(object? sender, EventArgs e)
        {
            MoveObjects();
            CheckCollision();
        }

        private void clockTimer_Tick(object? sender, EventArgs e)
        {
            timeLeft--;
            UpdateStats();
            if (timeLeft == 0)
                EndGame(true);
        }

        private void btnEnemy_MouseDown(object? sender, MouseEventArgs e)
        {
            if (gameEnded || e.Button != MouseButtons.Left)
                return;

            enemyHealth -= damage;
            if (enemyHealth <= 0)
            {
                score += enemyReward;
                coins += enemyReward;
                SpawnEnemy();
            }
            else
                btnEnemy.Text = "UA\nHP: " + enemyHealth;
            UpdateStats();
        }

        private void btnUpgrade_Click(object? sender, EventArgs e)
        {
            if (gameEnded || coins < upgradePrice)
                return;

            coins -= upgradePrice;
            damage++;
            upgradePrice += 20;
            UpdateStats();
        }

        private void UpdateStats()
        {
            lblScore.Text = "Очки: " + score;
            lblCoins.Text = "Монеты: " + coins;
            lblLives.Text = "Жизни базы: " + lives;
            lblTime.Text = "Время: " + timeLeft + " с";
            lblDamage.Text = "Урон клика: " + damage;
            btnUpgrade.Text = "+1 урон\nЦена: " + upgradePrice;
            btnUpgrade.Enabled = !gameEnded && coins >= upgradePrice;
        }

        private void EndGame(bool victory)
        {
            if (gameEnded)
                return;
            gameEnded = true;
            moveTimer.Stop();
            clockTimer.Stop();
            UpdateStats();

            FormRecords.Records.Add(playerName + " — " + score + " очков (" +
                difficulty + ", " + (victory ? "победа" : "поражение") + ")");

            using FormResult result = new FormResult(playerName, score, victory);
            Hide();
            if (result.ShowDialog() == DialogResult.Retry)
            {
                StartGame();
                Show();
            }
            else
                Close();
        }

        private void btnMenu_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void FormGame_FormClosing(object? sender, FormClosingEventArgs e)
        {
            moveTimer.Stop();
            clockTimer.Stop();
            if (e.CloseReason == CloseReason.UserClosing)
                menu.Show();
        }
    }
}

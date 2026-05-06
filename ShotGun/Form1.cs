using ShotGun.Classes;

namespace ShotGun
{
    public partial class Form1 : Form
    {
        private Game game;
        public Form1()
        {
            InitializeComponent();
            game = new Game();
            UpdateUI();
        }

        private void UpdateUI()
        {
            labelPlayerShot.Text = $"Player Shots: {game.PlayerShot}";
            labelComputerShot.Text = $"Computer Shots: {game.ComputerShot}";
            buttonShoot.Enabled = game.PlayerCanShoot();
            buttonShotGun.Enabled = game.PlayerCanUseShotgun();
        }


        private void buttonShoot_Click(object sender, EventArgs e)
        {
            if (game.PlayerCanShoot())
            {
                game.PlayerShoot();
                string computerMove = game.GetComputerMove();
                string result = game.Winner("Shoot", computerMove);
                labelStatus.Text = $"Computer chose {computerMove}. {result}";
                UpdateUI();
            }

        }

        private void buttonLoad_Click(object sender, EventArgs e)
        {
          
            string computerMove = game.GetComputerMove();
            string result = game.Winner("Load", computerMove);
            labelStatus.Text = $"Computer chose {computerMove}. {result}";
            UpdateUI();
        }

        private void buttonBlock_Click(object sender, EventArgs e)
        {
            string computerMove = game.GetComputerMove();
            string result = game.Winner("Block", computerMove);
            labelStatus.Text = $"Computer chose {computerMove}. {result}";
            UpdateUI();
        }

        private void buttonShotGun_Click(object sender, EventArgs e)
        {
            if (game.PlayerCanUseShotgun())
            {
                string result = game.Winner("Shotgun", "");
                labelStatus.Text = result;
                UpdateUI();
            }
        }

        private void buttonRestart_Click(object sender, EventArgs e)
        {
            game.Reset();
            labelStatus.Text = "Game reset. Let's play again.";
            UpdateUI();
        }
    }
}

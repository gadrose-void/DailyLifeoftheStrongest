using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DailyLifeoftheStrongest
{
    public partial class BattleForm : Form
    {
        private Player player;
        private Enemy enemy;
        private Random rand = new Random();
        private bool defending = false;
        public BattleForm(Player chosenPlayer)
        {
            InitializeComponent();
            player = chosenPlayer;
        }

        private void BattleForm_Load(object sender, EventArgs e)
        {
            btnAttack.Text = "Attack";
            btnAlt.Text = "Alt Attack";
            btnDefend.Text = "Defend";
            btnExitBattle.Text = "Exit";

            try { enemy = new Enemy("Goblin", 1, 100, 12, Properties.Resources.GoblinAttack, Properties.Resources.GoblinAttack); ; }
            catch { enemy = new Enemy("Goblin", 1, 100, 12, null, null); }
            SetEnemyUI();

            UpdatePlayerUI();
            UpdateXPUIInstant();

            AppendLog($" Battle Start! {player.Name} faces a {enemy.Name}!");
        }
        private void UpdatePlayerUI()
        {
            lblPlayerName.Text = $"{player.Name}  Lv.{player.Level}";
            progressBarPlayerHP.Maximum = player.MaxHP;
            progressBarPlayerHP.Value = Math.Max(0, player.HP);
        }

        private void UpdateXPUIInstant()
        {
            progressBarXP.Maximum = player.XPToNext;
            progressBarXP.Value = Math.Min(player.XP, player.XPToNext);
            labelXP.Text = $"Level: {player.Level}   XP: {player.XP} / {player.XPToNext}";
        }

        private async void btnAttack_Click(object sender, EventArgs e)
        {
            int damage = rand.Next(player.Attack - 5, player.Attack + 6);

            bool crit = rand.NextDouble() < player.CritChance;
            if (crit) damage = (int)(damage * 1.5);
            damage = Math.Max(0, damage - enemy.Defense / 3);

            pbPlayer.Image = player.AttackSprite;
            await Task.Delay(300);
            pbPlayer.Image = player.IdleSprite;

            enemy.HP -= damage;
            if (enemy.HP < 0) enemy.HP = 0;

            AppendLog(crit
                ? $"{player.Name} lands The Greatest HIT for {damage} damage!"
                : $"{player.Name} attacks the {enemy.Name} for {damage} damage!");

            progressBarEnemyHP.Value = Math.Max(0, enemy.HP);

            await EnemyAttackAnimation(pbEnemy);
            await CheckBattleStateAsync();
        }

        private async void btnAlt_Click(object sender, EventArgs e)
        {
            int roll = rand.Next(1, 101);
            if (roll <= 70)
            {
                int damage = rand.Next(player.Attack + 5, player.Attack + 16);
                bool crit = rand.NextDouble() < player.CritChance;
                if (crit) damage = (int)(damage * 1.5);
                damage = Math.Max(0, damage - enemy.Defense / 2);

                pbPlayer.Image = player.AttackSprite;
                await Task.Delay(400);
                pbPlayer.Image = player.IdleSprite;

                enemy.HP -= damage;
                if (enemy.HP < 0) enemy.HP = 0;

                AppendLog(crit
                    ? $"{player.Name} performs The Greatest Alt Attack for {damage} damage!"
                    : $"{player.Name} uses Alt Attack for {damage} damage!");

                progressBarEnemyHP.Value = Math.Max(0, enemy.HP);

                await EnemyAttackAnimation(pbEnemy);
            }
            else
            {
                AppendLog($"{player.Name} missed the Alt Attack!");
            }

            await CheckBattleStateAsync();
        }

        private async void btnDefend_Click(object sender, EventArgs e)
        {
            defending = true;
            AppendLog($"{player.Name} braces for impact!");
            await EnemyTurnAsync();
            defending = false;
        }

        private void btnExitBattle_Click(object sender, EventArgs e)
        {
            AppendLog($"{player.Name} retreated from battle!");
            var select = new CharacterSelectForm();
            select.Show();
            this.Close();
        }
        private async Task EnemyTurnAsync()
        {
            if (enemy.HP <= 0) return;

            int damage = rand.Next(enemy.Attack - 3, enemy.Attack + 4);
            bool crit = rand.NextDouble() < enemy.CritChance;
            if (crit) damage = (int)(damage * 1.5);

            if (defending)
            {
                damage = Math.Max(0, (damage - player.Defense / 2) / 2);
                AppendLog($"The {enemy.Name} attacks but {player.Name} defends! Damage reduced!");
            }
            else
            {
                damage = Math.Max(0, damage - player.Defense / 3);
                AppendLog($"The {enemy.Name} attacks!");
            }

            pbEnemy.Image = enemy.AttackSprite;
            await Task.Delay(350);
            pbEnemy.Image = enemy.IdleSprite;

            player.HP -= damage;
            if (player.HP < 0) player.HP = 0;
            progressBarPlayerHP.Value = Math.Max(0, player.HP);

            AppendLog(crit
                ? $"The {enemy.Name} lands The Greatest HIT for {damage} damage!"
                : $"The {enemy.Name} deals {damage} damage!");

            if (player.HP <= 0)
            {
                AppendLog(" You were defeated...");
                MessageBox.Show("Game Over!");
                Application.Exit();
            }
        }
        private async Task CheckBattleStateAsync()
        {
            if (enemy.HP <= 0)
            {
                AppendLog($" {enemy.Name} defeated!");
                AppendLog("+100 XP gained!");

                int oldXP = player.XP;
                bool leveledUp = player.GainXP(100);

                await AnimateXPAsync(oldXP, player.XP);

                if (enemy.Name == "Demon King")
                {
                    await Task.Delay(800);
                    AppendLog(" You have defeated the Demon King!");
                    MessageBox.Show(" YOU WIN!", "Victory");

                    var select = new CharacterSelectForm();
                    select.Show();
                    this.Close();
                    return;
                }

                if (leveledUp)
                {
                    AppendLog($" {player.Name} leveled up to Lv.{player.Level}!");
                    SpawnNextEnemy();
                }
                else
                {
                    await Task.Delay(600);
                    RespawnSameEnemy();
                }

                UpdatePlayerUI();
            }
            else
            {
                await EnemyTurnAsync();
            }
        }
        private async Task AnimateXPAsync(int oldXP, int newXP)
        {
            progressBarXP.Maximum = player.XPToNext;

            int start = Math.Min(oldXP, progressBarXP.Maximum);
            int end = Math.Min(newXP, progressBarXP.Maximum);

            if (end >= start)
            {
                for (int v = start; v <= end; v += 2)
                {
                    progressBarXP.Value = v;
                    labelXP.Text = $"Level: {player.Level}   XP: {v} / {player.XPToNext}";
                    await Task.Delay(8);
                }
            }
            else
            {
                for (int v = start; v >= 0; v -= 4)
                {
                    progressBarXP.Value = v;
                    labelXP.Text = $"Level: {player.Level}   XP: {v} / {player.XPToNext}";
                    await Task.Delay(6);
                }

                progressBarXP.Value = Math.Min(newXP, progressBarXP.Maximum);
                labelXP.Text = $"Level: {player.Level}   XP: {player.XP} / {player.XPToNext}";
            }

            progressBarXP.Value = Math.Min(newXP, progressBarXP.Maximum);
            labelXP.Text = $"Level: {player.Level}   XP: {player.XP} / {player.XPToNext}";
        }
        private void SpawnNextEnemy()
        {
            switch (player.Level)
            {
                case 1:
                    enemy = new Enemy("Goblin", 1, 100, 12,
                        Properties.Resources.GoblinIdle,
                        Properties.Resources.GoblinAttack);
                    break;
                case 2:
                    enemy = new Enemy("Orc", 2, 120, 16,
                        Properties.Resources.OrcIdle,
                        Properties.Resources.OrcAttack);
                    break;
                case 3:
                    enemy = new Enemy("Knight", 3, 150, 20,
                        Properties.Resources.KnightIdle,
                        Properties.Resources.KnightAttack);
                    break;
                case 4:
                    enemy = new Enemy("Dragon", 4, 200, 25,
                        Properties.Resources.DragonIdle,
                        Properties.Resources.DragonAttack);
                    break;
                case 5:
                default:
                    enemy = new Enemy("Demon King", 5, 250, 30,
                        Properties.Resources.DemonKingIdle,
                        Properties.Resources.DemonKingAttack);
                    break;
            }
            SetEnemyUI();
            AppendLog($" A {enemy.Name} appears!");
        }
        private void RespawnSameEnemy()
        {
            enemy = new Enemy(enemy.Name, enemy.Level, enemy.MaxHP, enemy.Attack, enemy.IdleSprite);
            SetEnemyUI();
            AppendLog($"Another {enemy.Name} appears!");
        }
        private void SetEnemyUI()
        {
            lblEnemyName.Text = enemy.Name;
            progressBarEnemyHP.Maximum = enemy.MaxHP;
            progressBarEnemyHP.Value = Math.Max(0, enemy.HP);
            pbEnemy.Image = enemy.IdleSprite;
        }
        private async Task EnemyAttackAnimation(PictureBox target)
        {
            var original = target.Location;
            for (int i = 0; i < 3; i++)
            {
                target.Location = new Point(original.X - 6, original.Y);
                await Task.Delay(40);
                target.Location = new Point(original.X + 6, original.Y);
                await Task.Delay(40);
            }
            target.Location = original;
        }
        private void AppendLog(string text)
        {
            txtLog.AppendText($"{text}\r\n");
        }
    }
}

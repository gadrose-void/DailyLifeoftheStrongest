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
    public partial class CharacterSelectForm : Form
    {
        private Player selected;
        public CharacterSelectForm()
        {
            InitializeComponent();
        }

        private void CharacterSelectForm_Load(object sender, EventArgs e)
        {
            lblCharInfo.Text = "No character selected";

            pbChar1.SizeMode = PictureBoxSizeMode.Zoom;
            pbChar2.SizeMode = PictureBoxSizeMode.Zoom;
            pbChar3.SizeMode = PictureBoxSizeMode.Zoom;

            pbChar1.MouseEnter += Pb_MouseEnter;
            pbChar2.MouseEnter += Pb_MouseEnter;
            pbChar3.MouseEnter += Pb_MouseEnter;
            pbChar1.MouseLeave += Pb_MouseLeave;
            pbChar2.MouseLeave += Pb_MouseLeave;
            pbChar3.MouseLeave += Pb_MouseLeave;
        }
        private void Pb_MouseEnter(object sender, EventArgs e)
        {
            ((PictureBox)sender).BorderStyle = BorderStyle.Fixed3D;
        }

        private void Pb_MouseLeave(object sender, EventArgs e)
        {
            ((PictureBox)sender).BorderStyle = BorderStyle.None;
        }

        private void pbChar1_Click(object sender, EventArgs e)
        {
            selected = new Player("Jeanrick", 130, 1, 80,
       Properties.Resources.JeanrickIdle,
       Properties.Resources.JeanrickAttack);
            lblCharInfo.Text = $"{selected.Name}  ATK:{selected.Attack} DEF:{selected.Defense}";
        }

        private void pbChar2_Click(object sender, EventArgs e)
        {
            selected = new Player("Gerby", 100, 1, 100,
        Properties.Resources.GerbyIdle,
        Properties.Resources.GerbyAttack);
            lblCharInfo.Text = $"{selected.Name}  ATK:{selected.Attack} DEF:{selected.Defense}";
        }

        private void pbChar3_Click(object sender, EventArgs e)
        {
            selected = new Player("CJ", 80, 1, 130,
        Properties.Resources.CjIdle,
        Properties.Resources.CjAttack);
            lblCharInfo.Text = $"{selected.Name}  ATK:{selected.Attack} DEF:{selected.Defense}";
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (selected == null)
            {
                MessageBox.Show("Please select a character.");
                return;
            }

            var battle = new BattleForm(selected);
            battle.Show();
            this.Hide();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            var main = new MainMenuForm();
            main.Show();
            this.Close();
        }
    }
}

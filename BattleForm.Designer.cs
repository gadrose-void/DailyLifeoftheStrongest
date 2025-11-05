namespace DailyLifeoftheStrongest
{
    partial class BattleForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BattleForm));
            this.lblPlayerName = new System.Windows.Forms.Label();
            this.lblEnemyName = new System.Windows.Forms.Label();
            this.labelHP = new System.Windows.Forms.Label();
            this.progressBarEnemyHP = new System.Windows.Forms.ProgressBar();
            this.progressBarXP = new System.Windows.Forms.ProgressBar();
            this.pbPlayer = new System.Windows.Forms.PictureBox();
            this.pbEnemy = new System.Windows.Forms.PictureBox();
            this.btnAttack = new System.Windows.Forms.Button();
            this.btnAlt = new System.Windows.Forms.Button();
            this.btnDefend = new System.Windows.Forms.Button();
            this.btnExitBattle = new System.Windows.Forms.Button();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.labelXP = new System.Windows.Forms.Label();
            this.progressBarPlayerHP = new System.Windows.Forms.ProgressBar();
            ((System.ComponentModel.ISupportInitialize)(this.pbPlayer)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbEnemy)).BeginInit();
            this.SuspendLayout();
            // 
            // lblPlayerName
            // 
            this.lblPlayerName.AutoSize = true;
            this.lblPlayerName.Location = new System.Drawing.Point(35, 43);
            this.lblPlayerName.Name = "lblPlayerName";
            this.lblPlayerName.Size = new System.Drawing.Size(35, 13);
            this.lblPlayerName.TabIndex = 0;
            this.lblPlayerName.Text = "player";
            // 
            // lblEnemyName
            // 
            this.lblEnemyName.AutoSize = true;
            this.lblEnemyName.Location = new System.Drawing.Point(607, 1);
            this.lblEnemyName.Name = "lblEnemyName";
            this.lblEnemyName.Size = new System.Drawing.Size(45, 13);
            this.lblEnemyName.TabIndex = 1;
            this.lblEnemyName.Text = "ENEMY";
            // 
            // labelHP
            // 
            this.labelHP.AutoSize = true;
            this.labelHP.Location = new System.Drawing.Point(144, 59);
            this.labelHP.Name = "labelHP";
            this.labelHP.Size = new System.Drawing.Size(22, 13);
            this.labelHP.TabIndex = 2;
            this.labelHP.Text = "HP";
            // 
            // progressBarEnemyHP
            // 
            this.progressBarEnemyHP.Location = new System.Drawing.Point(563, 17);
            this.progressBarEnemyHP.Name = "progressBarEnemyHP";
            this.progressBarEnemyHP.Size = new System.Drawing.Size(138, 23);
            this.progressBarEnemyHP.TabIndex = 3;
            // 
            // progressBarXP
            // 
            this.progressBarXP.Location = new System.Drawing.Point(38, 88);
            this.progressBarXP.Name = "progressBarXP";
            this.progressBarXP.Size = new System.Drawing.Size(100, 10);
            this.progressBarXP.TabIndex = 4;
            // 
            // pbPlayer
            // 
            this.pbPlayer.BackColor = System.Drawing.Color.Transparent;
            this.pbPlayer.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.pbPlayer.Location = new System.Drawing.Point(0, 104);
            this.pbPlayer.Name = "pbPlayer";
            this.pbPlayer.Size = new System.Drawing.Size(466, 353);
            this.pbPlayer.TabIndex = 6;
            this.pbPlayer.TabStop = false;
            // 
            // pbEnemy
            // 
            this.pbEnemy.BackColor = System.Drawing.Color.Transparent;
            this.pbEnemy.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.pbEnemy.Location = new System.Drawing.Point(472, 43);
            this.pbEnemy.Name = "pbEnemy";
            this.pbEnemy.Size = new System.Drawing.Size(328, 314);
            this.pbEnemy.TabIndex = 7;
            this.pbEnemy.TabStop = false;
            // 
            // btnAttack
            // 
            this.btnAttack.Location = new System.Drawing.Point(610, 363);
            this.btnAttack.Name = "btnAttack";
            this.btnAttack.Size = new System.Drawing.Size(91, 42);
            this.btnAttack.TabIndex = 8;
            this.btnAttack.Text = "ATTACK";
            this.btnAttack.UseVisualStyleBackColor = true;
            this.btnAttack.Click += new System.EventHandler(this.btnAttack_Click);
            // 
            // btnAlt
            // 
            this.btnAlt.Location = new System.Drawing.Point(709, 363);
            this.btnAlt.Name = "btnAlt";
            this.btnAlt.Size = new System.Drawing.Size(91, 42);
            this.btnAlt.TabIndex = 9;
            this.btnAlt.Text = "ATTACK!!!!!!!!!";
            this.btnAlt.UseVisualStyleBackColor = true;
            this.btnAlt.Click += new System.EventHandler(this.btnAlt_Click);
            // 
            // btnDefend
            // 
            this.btnDefend.Location = new System.Drawing.Point(610, 415);
            this.btnDefend.Name = "btnDefend";
            this.btnDefend.Size = new System.Drawing.Size(91, 42);
            this.btnDefend.TabIndex = 10;
            this.btnDefend.Text = "DEFEND";
            this.btnDefend.UseVisualStyleBackColor = true;
            this.btnDefend.Click += new System.EventHandler(this.btnDefend_Click);
            // 
            // btnExitBattle
            // 
            this.btnExitBattle.Location = new System.Drawing.Point(709, 415);
            this.btnExitBattle.Name = "btnExitBattle";
            this.btnExitBattle.Size = new System.Drawing.Size(91, 42);
            this.btnExitBattle.TabIndex = 11;
            this.btnExitBattle.Text = "EXIT";
            this.btnExitBattle.UseVisualStyleBackColor = true;
            this.btnExitBattle.Click += new System.EventHandler(this.btnExitBattle_Click);
            // 
            // txtLog
            // 
            this.txtLog.AccessibleRole = System.Windows.Forms.AccessibleRole.ScrollBar;
            this.txtLog.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.txtLog.Location = new System.Drawing.Point(0, 458);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.Size = new System.Drawing.Size(800, 82);
            this.txtLog.TabIndex = 12;
            // 
            // labelXP
            // 
            this.labelXP.AutoSize = true;
            this.labelXP.Location = new System.Drawing.Point(143, 88);
            this.labelXP.Name = "labelXP";
            this.labelXP.Size = new System.Drawing.Size(21, 13);
            this.labelXP.TabIndex = 13;
            this.labelXP.Text = "XP";
            // 
            // progressBarPlayerHP
            // 
            this.progressBarPlayerHP.Location = new System.Drawing.Point(0, 59);
            this.progressBarPlayerHP.Name = "progressBarPlayerHP";
            this.progressBarPlayerHP.Size = new System.Drawing.Size(138, 23);
            this.progressBarPlayerHP.TabIndex = 14;
            // 
            // BattleForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(800, 540);
            this.Controls.Add(this.progressBarPlayerHP);
            this.Controls.Add(this.labelXP);
            this.Controls.Add(this.txtLog);
            this.Controls.Add(this.btnExitBattle);
            this.Controls.Add(this.btnDefend);
            this.Controls.Add(this.btnAlt);
            this.Controls.Add(this.btnAttack);
            this.Controls.Add(this.pbEnemy);
            this.Controls.Add(this.pbPlayer);
            this.Controls.Add(this.progressBarXP);
            this.Controls.Add(this.progressBarEnemyHP);
            this.Controls.Add(this.labelHP);
            this.Controls.Add(this.lblEnemyName);
            this.Controls.Add(this.lblPlayerName);
            this.Name = "BattleForm";
            this.Text = "BattleForm";
            this.Load += new System.EventHandler(this.BattleForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbPlayer)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbEnemy)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblPlayerName;
        private System.Windows.Forms.Label lblEnemyName;
        private System.Windows.Forms.Label labelHP;
        private System.Windows.Forms.ProgressBar progressBarEnemyHP;
        private System.Windows.Forms.ProgressBar progressBarXP;
        private System.Windows.Forms.PictureBox pbPlayer;
        private System.Windows.Forms.PictureBox pbEnemy;
        private System.Windows.Forms.Button btnAttack;
        private System.Windows.Forms.Button btnAlt;
        private System.Windows.Forms.Button btnDefend;
        private System.Windows.Forms.Button btnExitBattle;
        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.Label labelXP;
        private System.Windows.Forms.ProgressBar progressBarPlayerHP;
    }
}
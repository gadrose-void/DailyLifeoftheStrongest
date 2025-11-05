namespace DailyLifeoftheStrongest
{
    partial class CharacterSelectForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CharacterSelectForm));
            this.lblChoose = new System.Windows.Forms.Label();
            this.lblCharInfo = new System.Windows.Forms.Label();
            this.pbChar1 = new System.Windows.Forms.PictureBox();
            this.pbChar2 = new System.Windows.Forms.PictureBox();
            this.pbChar3 = new System.Windows.Forms.PictureBox();
            this.btnConfirm = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pbChar1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbChar2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbChar3)).BeginInit();
            this.SuspendLayout();
            // 
            // lblChoose
            // 
            this.lblChoose.BackColor = System.Drawing.Color.DimGray;
            this.lblChoose.Font = new System.Drawing.Font("Impact", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChoose.Location = new System.Drawing.Point(175, 9);
            this.lblChoose.Name = "lblChoose";
            this.lblChoose.Size = new System.Drawing.Size(227, 54);
            this.lblChoose.TabIndex = 0;
            this.lblChoose.Text = "CHOOSE";
            this.lblChoose.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCharInfo
            // 
            this.lblCharInfo.BackColor = System.Drawing.Color.DimGray;
            this.lblCharInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCharInfo.Location = new System.Drawing.Point(408, 10);
            this.lblCharInfo.Name = "lblCharInfo";
            this.lblCharInfo.Size = new System.Drawing.Size(232, 53);
            this.lblCharInfo.TabIndex = 1;
            this.lblCharInfo.Text = "INFO";
            this.lblCharInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pbChar1
            // 
            this.pbChar1.BackColor = System.Drawing.Color.IndianRed;
            this.pbChar1.BackgroundImage = global::DailyLifeoftheStrongest.Properties.Resources.DemonKingIdle;
            this.pbChar1.Location = new System.Drawing.Point(66, 75);
            this.pbChar1.Name = "pbChar1";
            this.pbChar1.Size = new System.Drawing.Size(153, 318);
            this.pbChar1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbChar1.TabIndex = 2;
            this.pbChar1.TabStop = false;
            this.pbChar1.Click += new System.EventHandler(this.pbChar1_Click);
            // 
            // pbChar2
            // 
            this.pbChar2.BackColor = System.Drawing.Color.SeaGreen;
            this.pbChar2.BackgroundImage = global::DailyLifeoftheStrongest.Properties.Resources.Gerby;
            this.pbChar2.Location = new System.Drawing.Point(326, 75);
            this.pbChar2.Name = "pbChar2";
            this.pbChar2.Size = new System.Drawing.Size(153, 318);
            this.pbChar2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbChar2.TabIndex = 3;
            this.pbChar2.TabStop = false;
            this.pbChar2.Click += new System.EventHandler(this.pbChar2_Click);
            // 
            // pbChar3
            // 
            this.pbChar3.BackColor = System.Drawing.Color.DeepPink;
            this.pbChar3.BackgroundImage = global::DailyLifeoftheStrongest.Properties.Resources.CJ;
            this.pbChar3.Location = new System.Drawing.Point(583, 75);
            this.pbChar3.Name = "pbChar3";
            this.pbChar3.Size = new System.Drawing.Size(153, 318);
            this.pbChar3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbChar3.TabIndex = 4;
            this.pbChar3.TabStop = false;
            this.pbChar3.Click += new System.EventHandler(this.pbChar3_Click);
            // 
            // btnConfirm
            // 
            this.btnConfirm.Location = new System.Drawing.Point(231, 415);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(75, 23);
            this.btnConfirm.TabIndex = 5;
            this.btnConfirm.Text = "CONFIRM";
            this.btnConfirm.UseVisualStyleBackColor = true;
            this.btnConfirm.Click += new System.EventHandler(this.btnConfirm_Click);
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(494, 415);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(75, 23);
            this.btnBack.TabIndex = 6;
            this.btnBack.Text = "BACK";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // CharacterSelectForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnConfirm);
            this.Controls.Add(this.pbChar3);
            this.Controls.Add(this.pbChar2);
            this.Controls.Add(this.pbChar1);
            this.Controls.Add(this.lblCharInfo);
            this.Controls.Add(this.lblChoose);
            this.Name = "CharacterSelectForm";
            this.Text = "CharacterSelectForm";
            this.Load += new System.EventHandler(this.CharacterSelectForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbChar1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbChar2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbChar3)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblChoose;
        private System.Windows.Forms.Label lblCharInfo;
        private System.Windows.Forms.PictureBox pbChar1;
        private System.Windows.Forms.PictureBox pbChar2;
        private System.Windows.Forms.PictureBox pbChar3;
        private System.Windows.Forms.Button btnConfirm;
        private System.Windows.Forms.Button btnBack;
    }
}
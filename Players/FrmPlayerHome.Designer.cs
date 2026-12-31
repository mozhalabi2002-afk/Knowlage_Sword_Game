namespace Knowlage_Sword_Game.Players
{
    partial class FrmPlayerHome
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
            this.BtnClose = new System.Windows.Forms.Button();
            this.LabUserName = new System.Windows.Forms.Label();
            this.LabDate = new System.Windows.Forms.Label();
            this.LabTime = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.LabLevel = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.LabGrade = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.LinkEditPlayer = new System.Windows.Forms.LinkLabel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnStartNewGame = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.PBPlayer = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PBPlayer)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // BtnClose
            // 
            this.BtnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.BtnClose.BackColor = System.Drawing.Color.White;
            this.BtnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.BtnClose.Location = new System.Drawing.Point(750, 398);
            this.BtnClose.Name = "BtnClose";
            this.BtnClose.Size = new System.Drawing.Size(122, 44);
            this.BtnClose.TabIndex = 0;
            this.BtnClose.Text = "Close";
            this.BtnClose.UseVisualStyleBackColor = false;
            this.BtnClose.Click += new System.EventHandler(this.BtnClose_Click);
            // 
            // LabUserName
            // 
            this.LabUserName.AutoSize = true;
            this.LabUserName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.LabUserName.Font = new System.Drawing.Font("Tempus Sans ITC", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabUserName.ForeColor = System.Drawing.Color.Green;
            this.LabUserName.Location = new System.Drawing.Point(96, 17);
            this.LabUserName.Name = "LabUserName";
            this.LabUserName.Size = new System.Drawing.Size(75, 31);
            this.LabUserName.TabIndex = 1;
            this.LabUserName.Text = "label1";
            // 
            // LabDate
            // 
            this.LabDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.LabDate.AutoSize = true;
            this.LabDate.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabDate.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.LabDate.Location = new System.Drawing.Point(37, 75);
            this.LabDate.Name = "LabDate";
            this.LabDate.Size = new System.Drawing.Size(80, 25);
            this.LabDate.TabIndex = 3;
            this.LabDate.Text = "[????]";
            // 
            // LabTime
            // 
            this.LabTime.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.LabTime.AutoSize = true;
            this.LabTime.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabTime.Location = new System.Drawing.Point(89, 19);
            this.LabTime.Margin = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.LabTime.Name = "LabTime";
            this.LabTime.Size = new System.Drawing.Size(76, 31);
            this.LabTime.TabIndex = 4;
            this.LabTime.Text = "[????]";
            this.LabTime.UseCompatibleTextRendering = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(-2, 103);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 25);
            this.label1.TabIndex = 5;
            this.label1.Text = "Level: ";
            // 
            // LabLevel
            // 
            this.LabLevel.AutoSize = true;
            this.LabLevel.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabLevel.Location = new System.Drawing.Point(97, 103);
            this.LabLevel.Name = "LabLevel";
            this.LabLevel.Size = new System.Drawing.Size(60, 25);
            this.LabLevel.TabIndex = 6;
            this.LabLevel.Text = "????";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.linkLabel1);
            this.panel1.Controls.Add(this.LabGrade);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.LinkEditPlayer);
            this.panel1.Controls.Add(this.PBPlayer);
            this.panel1.Controls.Add(this.LabLevel);
            this.panel1.Controls.Add(this.LabUserName);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(244, 216);
            this.panel1.TabIndex = 7;
            // 
            // LabGrade
            // 
            this.LabGrade.AutoSize = true;
            this.LabGrade.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabGrade.Location = new System.Drawing.Point(97, 144);
            this.LabGrade.Name = "LabGrade";
            this.LabGrade.Size = new System.Drawing.Size(60, 25);
            this.LabGrade.TabIndex = 10;
            this.LabGrade.Text = "????";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(-2, 144);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(83, 25);
            this.label2.TabIndex = 9;
            this.label2.Text = "Grade:";
            // 
            // LinkEditPlayer
            // 
            this.LinkEditPlayer.AutoSize = true;
            this.LinkEditPlayer.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LinkEditPlayer.Location = new System.Drawing.Point(12, 169);
            this.LinkEditPlayer.Name = "LinkEditPlayer";
            this.LinkEditPlayer.Size = new System.Drawing.Size(113, 23);
            this.LinkEditPlayer.TabIndex = 8;
            this.LinkEditPlayer.TabStop = true;
            this.LinkEditPlayer.Text = "Edit Player";
            this.LinkEditPlayer.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LinkEditPlayer_LinkClicked);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.LabTime);
            this.panel2.Controls.Add(this.LabDate);
            this.panel2.Location = new System.Drawing.Point(652, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(248, 128);
            this.panel2.TabIndex = 8;
            // 
            // btnStartNewGame
            // 
            this.btnStartNewGame.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnStartNewGame.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnStartNewGame.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStartNewGame.Font = new System.Drawing.Font("Verdana", 26.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStartNewGame.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnStartNewGame.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnStartNewGame.Location = new System.Drawing.Point(194, 249);
            this.btnStartNewGame.Name = "btnStartNewGame";
            this.btnStartNewGame.Size = new System.Drawing.Size(298, 112);
            this.btnStartNewGame.TabIndex = 9;
            this.btnStartNewGame.Text = "Start New Game ";
            this.btnStartNewGame.UseVisualStyleBackColor = false;
            this.btnStartNewGame.Click += new System.EventHandler(this.button1_Click);
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Verdana", 26.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button1.Location = new System.Drawing.Point(528, 249);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(298, 112);
            this.button1.TabIndex = 10;
            this.button1.Text = "Continue Game ";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // PBPlayer
            // 
            this.PBPlayer.Image = global::Knowlage_Sword_Game.Properties.Resources.Male_512;
            this.PBPlayer.Location = new System.Drawing.Point(3, 3);
            this.PBPlayer.Name = "PBPlayer";
            this.PBPlayer.Size = new System.Drawing.Size(87, 66);
            this.PBPlayer.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PBPlayer.TabIndex = 2;
            this.PBPlayer.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = global::Knowlage_Sword_Game.Properties.Resources.The_Sword_of_Knowledge_Title_Screen;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(900, 469);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 11;
            this.pictureBox1.TabStop = false;
            // 
            // linkLabel1
            // 
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabel1.Location = new System.Drawing.Point(3, 192);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(179, 23);
            this.linkLabel1.TabIndex = 11;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "Change Password";
            this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // FrmPlayerHome
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 469);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnStartNewGame);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.BtnClose);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmPlayerHome";
            this.Text = "FrmPlayerHome";
            this.Load += new System.EventHandler(this.FrmPlayerHome_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PBPlayer)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button BtnClose;
        private System.Windows.Forms.Label LabUserName;
        private System.Windows.Forms.PictureBox PBPlayer;
        private System.Windows.Forms.Label LabDate;
        private System.Windows.Forms.Label LabTime;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label LabLevel;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.LinkLabel LinkEditPlayer;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnStartNewGame;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label LabGrade;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.LinkLabel linkLabel1;
    }
}
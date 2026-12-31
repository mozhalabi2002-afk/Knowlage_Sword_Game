namespace Knowlage_Sword_Game.Players
{
    partial class FrmGame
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
            this.components = new System.ComponentModel.Container();
            this.BtnClose = new System.Windows.Forms.Button();
            this.LabQuastion = new System.Windows.Forms.Label();
            this.BtnEnter = new System.Windows.Forms.Button();
            this.panelPlayer1 = new System.Windows.Forms.Panel();
            this.LabRewardPlayer1 = new System.Windows.Forms.Label();
            this.LabPlayer1Name = new System.Windows.Forms.Label();
            this.panelPlayer2 = new System.Windows.Forms.Panel();
            this.LabRewardPlayer2 = new System.Windows.Forms.Label();
            this.LabPlayer2Name = new System.Windows.Forms.Label();
            this.panelPlayer3 = new System.Windows.Forms.Panel();
            this.LabRewardPlayer3 = new System.Windows.Forms.Label();
            this.LabPlayer3Name = new System.Windows.Forms.Label();
            this.panelPlayer4 = new System.Windows.Forms.Panel();
            this.LabRewardPlayer4 = new System.Windows.Forms.Label();
            this.LabPlayer4Name = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.LabQuestion = new System.Windows.Forms.Label();
            this.LabRound = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.LabTimer = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.TBAnswer = new System.Windows.Forms.TextBox();
            this.LabOptionD = new System.Windows.Forms.Label();
            this.LabOptionB = new System.Windows.Forms.Label();
            this.LabOptionC = new System.Windows.Forms.Label();
            this.LabOptionA = new System.Windows.Forms.Label();
            this.panelOption = new System.Windows.Forms.Panel();
            this.BtnPause = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.PBPlayer4 = new System.Windows.Forms.PictureBox();
            this.PBPlayer3 = new System.Windows.Forms.PictureBox();
            this.PBPlayer2 = new System.Windows.Forms.PictureBox();
            this.PBPlayer1 = new System.Windows.Forms.PictureBox();
            this.label3 = new System.Windows.Forms.Label();
            this.panelPlayer1.SuspendLayout();
            this.panelPlayer2.SuspendLayout();
            this.panelPlayer3.SuspendLayout();
            this.panelPlayer4.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panelOption.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBPlayer4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBPlayer3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBPlayer2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBPlayer1)).BeginInit();
            this.SuspendLayout();
            // 
            // BtnClose
            // 
            this.BtnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.BtnClose.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnClose.Location = new System.Drawing.Point(774, 440);
            this.BtnClose.Margin = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.BtnClose.Name = "BtnClose";
            this.BtnClose.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.BtnClose.Size = new System.Drawing.Size(133, 41);
            this.BtnClose.TabIndex = 0;
            this.BtnClose.Text = "Exit";
            this.BtnClose.UseVisualStyleBackColor = true;
            this.BtnClose.Click += new System.EventHandler(this.button1_Click);
            // 
            // LabQuastion
            // 
            this.LabQuastion.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.LabQuastion.AutoSize = true;
            this.LabQuastion.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabQuastion.Location = new System.Drawing.Point(445, 114);
            this.LabQuastion.Name = "LabQuastion";
            this.LabQuastion.Size = new System.Drawing.Size(54, 23);
            this.LabQuastion.TabIndex = 1;
            this.LabQuastion.Text = "????";
            // 
            // BtnEnter
            // 
            this.BtnEnter.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnEnter.Location = new System.Drawing.Point(169, 20);
            this.BtnEnter.Name = "BtnEnter";
            this.BtnEnter.Size = new System.Drawing.Size(135, 29);
            this.BtnEnter.TabIndex = 3;
            this.BtnEnter.Text = "Enter";
            this.BtnEnter.UseVisualStyleBackColor = true;
            this.BtnEnter.Click += new System.EventHandler(this.BtnEnter_Click);
            this.BtnEnter.Enter += new System.EventHandler(this.BtnEnter_Click);
            // 
            // panelPlayer1
            // 
            this.panelPlayer1.Controls.Add(this.LabRewardPlayer1);
            this.panelPlayer1.Controls.Add(this.LabPlayer1Name);
            this.panelPlayer1.Controls.Add(this.PBPlayer1);
            this.panelPlayer1.Location = new System.Drawing.Point(25, 24);
            this.panelPlayer1.Name = "panelPlayer1";
            this.panelPlayer1.Size = new System.Drawing.Size(210, 100);
            this.panelPlayer1.TabIndex = 8;
            // 
            // LabRewardPlayer1
            // 
            this.LabRewardPlayer1.AutoSize = true;
            this.LabRewardPlayer1.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabRewardPlayer1.Location = new System.Drawing.Point(110, 55);
            this.LabRewardPlayer1.Name = "LabRewardPlayer1";
            this.LabRewardPlayer1.Size = new System.Drawing.Size(35, 18);
            this.LabRewardPlayer1.TabIndex = 3;
            this.LabRewardPlayer1.Text = "???";
            // 
            // LabPlayer1Name
            // 
            this.LabPlayer1Name.AutoSize = true;
            this.LabPlayer1Name.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabPlayer1Name.Location = new System.Drawing.Point(110, 17);
            this.LabPlayer1Name.Name = "LabPlayer1Name";
            this.LabPlayer1Name.Size = new System.Drawing.Size(35, 18);
            this.LabPlayer1Name.TabIndex = 1;
            this.LabPlayer1Name.Text = "???";
            // 
            // panelPlayer2
            // 
            this.panelPlayer2.Controls.Add(this.LabRewardPlayer2);
            this.panelPlayer2.Controls.Add(this.LabPlayer2Name);
            this.panelPlayer2.Controls.Add(this.PBPlayer2);
            this.panelPlayer2.Location = new System.Drawing.Point(25, 152);
            this.panelPlayer2.Margin = new System.Windows.Forms.Padding(3, 50, 3, 3);
            this.panelPlayer2.Name = "panelPlayer2";
            this.panelPlayer2.Size = new System.Drawing.Size(210, 100);
            this.panelPlayer2.TabIndex = 9;
            // 
            // LabRewardPlayer2
            // 
            this.LabRewardPlayer2.AutoSize = true;
            this.LabRewardPlayer2.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabRewardPlayer2.Location = new System.Drawing.Point(110, 55);
            this.LabRewardPlayer2.Name = "LabRewardPlayer2";
            this.LabRewardPlayer2.Size = new System.Drawing.Size(35, 18);
            this.LabRewardPlayer2.TabIndex = 3;
            this.LabRewardPlayer2.Text = "???";
            // 
            // LabPlayer2Name
            // 
            this.LabPlayer2Name.AutoSize = true;
            this.LabPlayer2Name.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabPlayer2Name.Location = new System.Drawing.Point(110, 17);
            this.LabPlayer2Name.Name = "LabPlayer2Name";
            this.LabPlayer2Name.Size = new System.Drawing.Size(35, 18);
            this.LabPlayer2Name.TabIndex = 1;
            this.LabPlayer2Name.Text = "???";
            // 
            // panelPlayer3
            // 
            this.panelPlayer3.Controls.Add(this.LabRewardPlayer3);
            this.panelPlayer3.Controls.Add(this.LabPlayer3Name);
            this.panelPlayer3.Controls.Add(this.PBPlayer3);
            this.panelPlayer3.Location = new System.Drawing.Point(25, 280);
            this.panelPlayer3.Name = "panelPlayer3";
            this.panelPlayer3.Size = new System.Drawing.Size(210, 100);
            this.panelPlayer3.TabIndex = 9;
            // 
            // LabRewardPlayer3
            // 
            this.LabRewardPlayer3.AutoSize = true;
            this.LabRewardPlayer3.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabRewardPlayer3.Location = new System.Drawing.Point(110, 55);
            this.LabRewardPlayer3.Name = "LabRewardPlayer3";
            this.LabRewardPlayer3.Size = new System.Drawing.Size(35, 18);
            this.LabRewardPlayer3.TabIndex = 3;
            this.LabRewardPlayer3.Text = "???";
            // 
            // LabPlayer3Name
            // 
            this.LabPlayer3Name.AutoSize = true;
            this.LabPlayer3Name.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabPlayer3Name.Location = new System.Drawing.Point(110, 17);
            this.LabPlayer3Name.Name = "LabPlayer3Name";
            this.LabPlayer3Name.Size = new System.Drawing.Size(35, 18);
            this.LabPlayer3Name.TabIndex = 1;
            this.LabPlayer3Name.Text = "???";
            // 
            // panelPlayer4
            // 
            this.panelPlayer4.Controls.Add(this.LabRewardPlayer4);
            this.panelPlayer4.Controls.Add(this.LabPlayer4Name);
            this.panelPlayer4.Controls.Add(this.PBPlayer4);
            this.panelPlayer4.Location = new System.Drawing.Point(25, 408);
            this.panelPlayer4.Name = "panelPlayer4";
            this.panelPlayer4.Size = new System.Drawing.Size(210, 100);
            this.panelPlayer4.TabIndex = 9;
            // 
            // LabRewardPlayer4
            // 
            this.LabRewardPlayer4.AutoSize = true;
            this.LabRewardPlayer4.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabRewardPlayer4.Location = new System.Drawing.Point(110, 55);
            this.LabRewardPlayer4.Name = "LabRewardPlayer4";
            this.LabRewardPlayer4.Size = new System.Drawing.Size(35, 18);
            this.LabRewardPlayer4.TabIndex = 3;
            this.LabRewardPlayer4.Text = "???";
            // 
            // LabPlayer4Name
            // 
            this.LabPlayer4Name.AutoSize = true;
            this.LabPlayer4Name.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabPlayer4Name.Location = new System.Drawing.Point(110, 17);
            this.LabPlayer4Name.Name = "LabPlayer4Name";
            this.LabPlayer4Name.Size = new System.Drawing.Size(35, 18);
            this.LabPlayer4Name.TabIndex = 1;
            this.LabPlayer4Name.Text = "???";
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(347, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(99, 25);
            this.label1.TabIndex = 10;
            this.label1.Text = "Round : ";
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(321, 58);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(125, 25);
            this.label2.TabIndex = 11;
            this.label2.Text = "Question : ";
            // 
            // LabQuestion
            // 
            this.LabQuestion.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.LabQuestion.AutoSize = true;
            this.LabQuestion.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabQuestion.Location = new System.Drawing.Point(464, 58);
            this.LabQuestion.Name = "LabQuestion";
            this.LabQuestion.Size = new System.Drawing.Size(124, 25);
            this.LabQuestion.TabIndex = 12;
            this.LabQuestion.Text = "Question 1";
            // 
            // LabRound
            // 
            this.LabRound.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.LabRound.AutoSize = true;
            this.LabRound.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabRound.Location = new System.Drawing.Point(464, 24);
            this.LabRound.Name = "LabRound";
            this.LabRound.Size = new System.Drawing.Size(98, 25);
            this.LabRound.TabIndex = 12;
            this.LabRound.Text = "Round 1";
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // LabTimer
            // 
            this.LabTimer.AutoSize = true;
            this.LabTimer.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabTimer.Location = new System.Drawing.Point(483, 81);
            this.LabTimer.Name = "LabTimer";
            this.LabTimer.Size = new System.Drawing.Size(72, 25);
            this.LabTimer.TabIndex = 13;
            this.LabTimer.Text = "00:00";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.TBAnswer);
            this.panel2.Controls.Add(this.BtnEnter);
            this.panel2.Location = new System.Drawing.Point(469, 152);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(321, 56);
            this.panel2.TabIndex = 14;
            // 
            // TBAnswer
            // 
            this.TBAnswer.Location = new System.Drawing.Point(3, 26);
            this.TBAnswer.Name = "TBAnswer";
            this.TBAnswer.Size = new System.Drawing.Size(147, 20);
            this.TBAnswer.TabIndex = 4;
            this.TBAnswer.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBAnswer_KeyPress);
            // 
            // LabOptionD
            // 
            this.LabOptionD.AutoSize = true;
            this.LabOptionD.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabOptionD.Location = new System.Drawing.Point(65, 132);
            this.LabOptionD.Name = "LabOptionD";
            this.LabOptionD.Size = new System.Drawing.Size(54, 23);
            this.LabOptionD.TabIndex = 4;
            this.LabOptionD.Tag = "D";
            this.LabOptionD.Text = "????";
            this.LabOptionD.Click += new System.EventHandler(this.LabOption_Click);
            // 
            // LabOptionB
            // 
            this.LabOptionB.AutoSize = true;
            this.LabOptionB.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabOptionB.Location = new System.Drawing.Point(65, 54);
            this.LabOptionB.Name = "LabOptionB";
            this.LabOptionB.Size = new System.Drawing.Size(54, 23);
            this.LabOptionB.TabIndex = 4;
            this.LabOptionB.Tag = "B";
            this.LabOptionB.Text = "????";
            this.LabOptionB.Click += new System.EventHandler(this.LabOption_Click);
            // 
            // LabOptionC
            // 
            this.LabOptionC.AutoSize = true;
            this.LabOptionC.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabOptionC.Location = new System.Drawing.Point(65, 93);
            this.LabOptionC.Name = "LabOptionC";
            this.LabOptionC.Size = new System.Drawing.Size(54, 23);
            this.LabOptionC.TabIndex = 5;
            this.LabOptionC.Tag = "C";
            this.LabOptionC.Text = "????";
            this.LabOptionC.Click += new System.EventHandler(this.LabOption_Click);
            // 
            // LabOptionA
            // 
            this.LabOptionA.AutoSize = true;
            this.LabOptionA.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabOptionA.Location = new System.Drawing.Point(65, 26);
            this.LabOptionA.Name = "LabOptionA";
            this.LabOptionA.Size = new System.Drawing.Size(54, 23);
            this.LabOptionA.TabIndex = 4;
            this.LabOptionA.Tag = "A";
            this.LabOptionA.Text = "????";
            this.LabOptionA.Click += new System.EventHandler(this.LabOption_Click);
            // 
            // panelOption
            // 
            this.panelOption.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelOption.Controls.Add(this.LabOptionA);
            this.panelOption.Controls.Add(this.LabOptionC);
            this.panelOption.Controls.Add(this.LabOptionB);
            this.panelOption.Controls.Add(this.LabOptionD);
            this.panelOption.Location = new System.Drawing.Point(419, 140);
            this.panelOption.Name = "panelOption";
            this.panelOption.Size = new System.Drawing.Size(200, 171);
            this.panelOption.TabIndex = 7;
            // 
            // BtnPause
            // 
            this.BtnPause.AccessibleRole = System.Windows.Forms.AccessibleRole.IpAddress;
            this.BtnPause.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.BtnPause.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnPause.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnPause.Location = new System.Drawing.Point(774, 396);
            this.BtnPause.Name = "BtnPause";
            this.BtnPause.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.BtnPause.Size = new System.Drawing.Size(133, 41);
            this.BtnPause.TabIndex = 5;
            this.BtnPause.Text = "Pause";
            this.BtnPause.UseVisualStyleBackColor = false;
            this.BtnPause.Click += new System.EventHandler(this.BtnPause_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox2.Image = global::Knowlage_Sword_Game.Properties.Resources._1705b337_9f9f_4ef1_b388_a9cb217ce51f;
            this.pictureBox2.Location = new System.Drawing.Point(0, 0);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(919, 513);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 15;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox1.Image = global::Knowlage_Sword_Game.Properties.Resources.Close_64;
            this.pictureBox1.Location = new System.Drawing.Point(813, 24);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(0, 3, 3, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.pictureBox1.Size = new System.Drawing.Size(65, 41);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // PBPlayer4
            // 
            this.PBPlayer4.Location = new System.Drawing.Point(13, 17);
            this.PBPlayer4.Name = "PBPlayer4";
            this.PBPlayer4.Size = new System.Drawing.Size(65, 41);
            this.PBPlayer4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PBPlayer4.TabIndex = 0;
            this.PBPlayer4.TabStop = false;
            // 
            // PBPlayer3
            // 
            this.PBPlayer3.Location = new System.Drawing.Point(13, 17);
            this.PBPlayer3.Name = "PBPlayer3";
            this.PBPlayer3.Size = new System.Drawing.Size(65, 41);
            this.PBPlayer3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PBPlayer3.TabIndex = 0;
            this.PBPlayer3.TabStop = false;
            // 
            // PBPlayer2
            // 
            this.PBPlayer2.Location = new System.Drawing.Point(13, 17);
            this.PBPlayer2.Name = "PBPlayer2";
            this.PBPlayer2.Size = new System.Drawing.Size(65, 41);
            this.PBPlayer2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PBPlayer2.TabIndex = 0;
            this.PBPlayer2.TabStop = false;
            // 
            // PBPlayer1
            // 
            this.PBPlayer1.Location = new System.Drawing.Point(13, 17);
            this.PBPlayer1.Name = "PBPlayer1";
            this.PBPlayer1.Size = new System.Drawing.Size(65, 41);
            this.PBPlayer1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PBPlayer1.TabIndex = 0;
            this.PBPlayer1.TabStop = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(399, 83);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(70, 23);
            this.label3.TabIndex = 16;
            this.label3.Text = "Time :";
            // 
            // FrmGame
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(919, 513);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.panelOption);
            this.Controls.Add(this.BtnPause);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.LabTimer);
            this.Controls.Add(this.LabRound);
            this.Controls.Add(this.LabQuestion);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.panelPlayer4);
            this.Controls.Add(this.panelPlayer3);
            this.Controls.Add(this.panelPlayer2);
            this.Controls.Add(this.panelPlayer1);
            this.Controls.Add(this.LabQuastion);
            this.Controls.Add(this.BtnClose);
            this.Controls.Add(this.pictureBox2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmGame";
            this.Text = "FrmGame";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmGame_Load);
            this.panelPlayer1.ResumeLayout(false);
            this.panelPlayer1.PerformLayout();
            this.panelPlayer2.ResumeLayout(false);
            this.panelPlayer2.PerformLayout();
            this.panelPlayer3.ResumeLayout(false);
            this.panelPlayer3.PerformLayout();
            this.panelPlayer4.ResumeLayout(false);
            this.panelPlayer4.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panelOption.ResumeLayout(false);
            this.panelOption.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBPlayer4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBPlayer3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBPlayer2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBPlayer1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button BtnClose;
        private System.Windows.Forms.Label LabQuastion;
        private System.Windows.Forms.Button BtnEnter;
        private System.Windows.Forms.Panel panelPlayer1;
        private System.Windows.Forms.Label LabRewardPlayer1;
        private System.Windows.Forms.Label LabPlayer1Name;
        private System.Windows.Forms.PictureBox PBPlayer1;
        private System.Windows.Forms.Panel panelPlayer2;
        private System.Windows.Forms.Label LabRewardPlayer2;
        private System.Windows.Forms.Label LabPlayer2Name;
        private System.Windows.Forms.PictureBox PBPlayer2;
        private System.Windows.Forms.Panel panelPlayer3;
        private System.Windows.Forms.Label LabRewardPlayer3;
        private System.Windows.Forms.Label LabPlayer3Name;
        private System.Windows.Forms.PictureBox PBPlayer3;
        private System.Windows.Forms.Panel panelPlayer4;
        private System.Windows.Forms.Label LabRewardPlayer4;
        private System.Windows.Forms.Label LabPlayer4Name;
        private System.Windows.Forms.PictureBox PBPlayer4;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label LabQuestion;
        private System.Windows.Forms.Label LabRound;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label LabTimer;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TextBox TBAnswer;
        private System.Windows.Forms.Label LabOptionD;
        private System.Windows.Forms.Label LabOptionB;
        private System.Windows.Forms.Label LabOptionC;
        private System.Windows.Forms.Label LabOptionA;
        private System.Windows.Forms.Panel panelOption;
        private System.Windows.Forms.Button BtnPause;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label label3;
    }
}
namespace Knowlage_Sword_Game.Users
{
    partial class FrmAddLawOfGame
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
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.BtnClose = new System.Windows.Forms.Button();
            this.LabLevel = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.NUDClassD = new System.Windows.Forms.NumericUpDown();
            this.NUDClassC = new System.Windows.Forms.NumericUpDown();
            this.NUDClassB = new System.Windows.Forms.NumericUpDown();
            this.NUDClassA = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.NUDReward = new System.Windows.Forms.NumericUpDown();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.NUDNumberOfRound = new System.Windows.Forms.NumericUpDown();
            this.NUDNumberOfQuastionForEachRound = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.NUDTimeForEachQuastion = new System.Windows.Forms.NumericUpDown();
            this.BtnSave = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NUDClassD)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NUDClassC)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NUDClassB)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NUDClassA)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NUDReward)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NUDNumberOfRound)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NUDNumberOfQuastionForEachRound)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NUDTimeForEachQuastion)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Knowlage_Sword_Game.Properties.Resources.Close_64;
            this.pictureBox1.Location = new System.Drawing.Point(830, 21);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(94, 57);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // BtnClose
            // 
            this.BtnClose.BackColor = System.Drawing.Color.White;
            this.BtnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.BtnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnClose.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnClose.Location = new System.Drawing.Point(696, 466);
            this.BtnClose.Name = "BtnClose";
            this.BtnClose.Size = new System.Drawing.Size(105, 36);
            this.BtnClose.TabIndex = 1;
            this.BtnClose.Text = "Close";
            this.BtnClose.UseVisualStyleBackColor = false;
            this.BtnClose.Click += new System.EventHandler(this.BtnClose_Click);
            // 
            // LabLevel
            // 
            this.LabLevel.AutoSize = true;
            this.LabLevel.Font = new System.Drawing.Font("Tahoma", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabLevel.Location = new System.Drawing.Point(107, 18);
            this.LabLevel.Name = "LabLevel";
            this.LabLevel.Size = new System.Drawing.Size(111, 39);
            this.LabLevel.TabIndex = 2;
            this.LabLevel.Text = "Level ";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.NUDClassD);
            this.panel1.Controls.Add(this.NUDClassC);
            this.panel1.Controls.Add(this.NUDClassB);
            this.panel1.Controls.Add(this.NUDClassA);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.LabLevel);
            this.panel1.Location = new System.Drawing.Point(34, 131);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(324, 374);
            this.panel1.TabIndex = 3;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(59, 69);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(222, 19);
            this.label5.TabIndex = 11;
            this.label5.Text = "Delemiter Maximum Level";
            // 
            // NUDClassD
            // 
            this.NUDClassD.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NUDClassD.Location = new System.Drawing.Point(150, 120);
            this.NUDClassD.Name = "NUDClassD";
            this.NUDClassD.Size = new System.Drawing.Size(131, 36);
            this.NUDClassD.TabIndex = 1;
            this.NUDClassD.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.NUDClassD.Validating += new System.ComponentModel.CancelEventHandler(this.NUDClassD_Validating);
            // 
            // NUDClassC
            // 
            this.NUDClassC.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NUDClassC.Location = new System.Drawing.Point(150, 177);
            this.NUDClassC.Name = "NUDClassC";
            this.NUDClassC.Size = new System.Drawing.Size(131, 36);
            this.NUDClassC.TabIndex = 2;
            this.NUDClassC.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.NUDClassC.Validating += new System.ComponentModel.CancelEventHandler(this.NUDClassC_Validating);
            // 
            // NUDClassB
            // 
            this.NUDClassB.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NUDClassB.Location = new System.Drawing.Point(150, 234);
            this.NUDClassB.Maximum = new decimal(new int[] {
            97,
            0,
            0,
            0});
            this.NUDClassB.Name = "NUDClassB";
            this.NUDClassB.Size = new System.Drawing.Size(131, 36);
            this.NUDClassB.TabIndex = 3;
            this.NUDClassB.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.NUDClassB.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.NUDClassB.Validating += new System.ComponentModel.CancelEventHandler(this.NUDClassB_Validating);
            // 
            // NUDClassA
            // 
            this.NUDClassA.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NUDClassA.Location = new System.Drawing.Point(150, 297);
            this.NUDClassA.Name = "NUDClassA";
            this.NUDClassA.Size = new System.Drawing.Size(131, 36);
            this.NUDClassA.TabIndex = 4;
            this.NUDClassA.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.NUDClassA.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.NUDClassA.Validating += new System.ComponentModel.CancelEventHandler(this.NUDClassA_Validating);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(36, 127);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(99, 23);
            this.label4.TabIndex = 6;
            this.label4.Text = "Class D : ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(37, 186);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(98, 23);
            this.label3.TabIndex = 5;
            this.label3.Text = "Class C : ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(36, 245);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(98, 23);
            this.label2.TabIndex = 4;
            this.label2.Text = "Class B : ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(36, 304);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(98, 23);
            this.label1.TabIndex = 3;
            this.label1.Text = "Class A : ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(66, 73);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(102, 23);
            this.label6.TabIndex = 4;
            this.label6.Text = "Reward : ";
            // 
            // NUDReward
            // 
            this.NUDReward.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NUDReward.Location = new System.Drawing.Point(184, 73);
            this.NUDReward.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.NUDReward.Name = "NUDReward";
            this.NUDReward.Size = new System.Drawing.Size(131, 36);
            this.NUDReward.TabIndex = 0;
            this.NUDReward.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.NUDReward.Validating += new System.ComponentModel.CancelEventHandler(this.NUDReward_Validating);
            // 
            // errorProvider1
            // 
            this.errorProvider1.BlinkRate = 1000;
            this.errorProvider1.ContainerControl = this;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(536, 251);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(224, 25);
            this.label7.TabIndex = 13;
            this.label7.Text = "Number Of Round :  ";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(396, 308);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(364, 25);
            this.label8.TabIndex = 15;
            this.label8.Text = "Number Of Quastion For Round :  ";
            // 
            // NUDNumberOfRound
            // 
            this.NUDNumberOfRound.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NUDNumberOfRound.Location = new System.Drawing.Point(819, 240);
            this.NUDNumberOfRound.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.NUDNumberOfRound.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.NUDNumberOfRound.Name = "NUDNumberOfRound";
            this.NUDNumberOfRound.Size = new System.Drawing.Size(131, 36);
            this.NUDNumberOfRound.TabIndex = 5;
            this.NUDNumberOfRound.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.NUDNumberOfRound.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // NUDNumberOfQuastionForEachRound
            // 
            this.NUDNumberOfQuastionForEachRound.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NUDNumberOfQuastionForEachRound.Location = new System.Drawing.Point(819, 304);
            this.NUDNumberOfQuastionForEachRound.Maximum = new decimal(new int[] {
            8,
            0,
            0,
            0});
            this.NUDNumberOfQuastionForEachRound.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.NUDNumberOfQuastionForEachRound.Name = "NUDNumberOfQuastionForEachRound";
            this.NUDNumberOfQuastionForEachRound.Size = new System.Drawing.Size(131, 36);
            this.NUDNumberOfQuastionForEachRound.TabIndex = 6;
            this.NUDNumberOfQuastionForEachRound.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.NUDNumberOfQuastionForEachRound.Value = new decimal(new int[] {
            7,
            0,
            0,
            0});
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(369, 362);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(391, 25);
            this.label9.TabIndex = 18;
            this.label9.Text = "Time For Each Quastion in Second  : ";
            // 
            // NUDTimeForEachQuastion
            // 
            this.NUDTimeForEachQuastion.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NUDTimeForEachQuastion.Location = new System.Drawing.Point(819, 363);
            this.NUDTimeForEachQuastion.Maximum = new decimal(new int[] {
            300,
            0,
            0,
            0});
            this.NUDTimeForEachQuastion.Minimum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.NUDTimeForEachQuastion.Name = "NUDTimeForEachQuastion";
            this.NUDTimeForEachQuastion.Size = new System.Drawing.Size(131, 36);
            this.NUDTimeForEachQuastion.TabIndex = 7;
            this.NUDTimeForEachQuastion.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.NUDTimeForEachQuastion.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            // 
            // BtnSave
            // 
            this.BtnSave.BackColor = System.Drawing.Color.White;
            this.BtnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnSave.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnSave.Location = new System.Drawing.Point(845, 466);
            this.BtnSave.Name = "BtnSave";
            this.BtnSave.Size = new System.Drawing.Size(105, 36);
            this.BtnSave.TabIndex = 8;
            this.BtnSave.Text = "Save";
            this.BtnSave.UseVisualStyleBackColor = false;
            this.BtnSave.Click += new System.EventHandler(this.BtnSave_Click);
            // 
            // FrmAddLawOfGame
            // 
            this.AcceptButton = this.BtnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.BtnClose;
            this.ClientSize = new System.Drawing.Size(965, 514);
            this.Controls.Add(this.BtnSave);
            this.Controls.Add(this.NUDTimeForEachQuastion);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.NUDNumberOfQuastionForEachRound);
            this.Controls.Add(this.NUDNumberOfRound);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.NUDReward);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.BtnClose);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmAddLawOfGame";
            this.Text = "FrmAddLawOfGame";
            this.Load += new System.EventHandler(this.FrmAddLawOfGame_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NUDClassD)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NUDClassC)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NUDClassB)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NUDClassA)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NUDReward)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NUDNumberOfRound)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NUDNumberOfQuastionForEachRound)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NUDTimeForEachQuastion)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button BtnClose;
        private System.Windows.Forms.Label LabLevel;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.NumericUpDown NUDClassA;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown NUDClassD;
        private System.Windows.Forms.NumericUpDown NUDClassC;
        private System.Windows.Forms.NumericUpDown NUDClassB;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown NUDReward;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.NumericUpDown NUDNumberOfQuastionForEachRound;
        private System.Windows.Forms.NumericUpDown NUDNumberOfRound;
        private System.Windows.Forms.NumericUpDown NUDTimeForEachQuastion;
        private System.Windows.Forms.Button BtnSave;
    }
}
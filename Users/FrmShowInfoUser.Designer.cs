namespace Knowlage_Sword_Game
{
    partial class FrmShowInfoUser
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
            this.userCardDetails1 = new Knowlage_Sword_Game.UserCardDetails();
            this.SuspendLayout();
            // 
            // BtnClose
            // 
            this.BtnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnClose.Location = new System.Drawing.Point(875, 445);
            this.BtnClose.Name = "BtnClose";
            this.BtnClose.Size = new System.Drawing.Size(105, 39);
            this.BtnClose.TabIndex = 22;
            this.BtnClose.Text = "Close";
            this.BtnClose.UseVisualStyleBackColor = true;
            this.BtnClose.Click += new System.EventHandler(this.BtnClose_Click);
            // 
            // userCardDetails1
            // 
            this.userCardDetails1.Location = new System.Drawing.Point(12, 12);
            this.userCardDetails1.Name = "userCardDetails1";
            this.userCardDetails1.Size = new System.Drawing.Size(1029, 402);
            this.userCardDetails1.TabIndex = 23;
            // 
            // FrmShowInfoUser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 530);
            this.Controls.Add(this.userCardDetails1);
            this.Controls.Add(this.BtnClose);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmShowInfoUser";
            this.Text = "FrmShowInfoUser";
            this.Load += new System.EventHandler(this.FrmShowInfoUser_Load);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button BtnClose;
        private UserCardDetails userCardDetails1;
    }
}
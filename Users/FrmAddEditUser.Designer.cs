namespace Knowlage_Sword_Game
{
    partial class FrmAddEditUser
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
            this.LabAddress = new System.Windows.Forms.Label();
            this.BtnClose = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.PersonDetails = new System.Windows.Forms.TabPage();
            this.addPerson1 = new Knowlage_Sword_Game.AddPerson();
            this.UserDetails = new System.Windows.Forms.TabPage();
            this.BtnBack = new System.Windows.Forms.Button();
            this.BtnSave = new System.Windows.Forms.Button();
            this.TBPassword = new System.Windows.Forms.TextBox();
            this.TBUserName = new System.Windows.Forms.TextBox();
            this.RbDisactive = new System.Windows.Forms.RadioButton();
            this.RbActive = new System.Windows.Forms.RadioButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.PanelSubPersomission = new System.Windows.Forms.Panel();
            this.CHBLaw = new System.Windows.Forms.CheckBox();
            this.CHBReward = new System.Windows.Forms.CheckBox();
            this.CHBPlayers = new System.Windows.Forms.CheckBox();
            this.CHBQuastions = new System.Windows.Forms.CheckBox();
            this.CHBUsers = new System.Windows.Forms.CheckBox();
            this.label6 = new System.Windows.Forms.Label();
            this.RbNo = new System.Windows.Forms.RadioButton();
            this.RbYes = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.LabUserID = new System.Windows.Forms.Label();
            this.Label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.CHBUserLog = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.PersonDetails.SuspendLayout();
            this.UserDetails.SuspendLayout();
            this.panel1.SuspendLayout();
            this.PanelSubPersomission.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // LabAddress
            // 
            this.LabAddress.AutoSize = true;
            this.LabAddress.Font = new System.Drawing.Font("Tahoma", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabAddress.ForeColor = System.Drawing.Color.Red;
            this.LabAddress.Location = new System.Drawing.Point(407, 45);
            this.LabAddress.Name = "LabAddress";
            this.LabAddress.Size = new System.Drawing.Size(144, 39);
            this.LabAddress.TabIndex = 0;
            this.LabAddress.Text = "Address";
            // 
            // BtnClose
            // 
            this.BtnClose.BackColor = System.Drawing.Color.White;
            this.BtnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnClose.Location = new System.Drawing.Point(703, 519);
            this.BtnClose.Name = "BtnClose";
            this.BtnClose.Size = new System.Drawing.Size(96, 40);
            this.BtnClose.TabIndex = 13;
            this.BtnClose.Text = "Close";
            this.BtnClose.UseVisualStyleBackColor = false;
            this.BtnClose.Click += new System.EventHandler(this.BtnClose_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.PersonDetails);
            this.tabControl1.Controls.Add(this.UserDetails);
            this.tabControl1.Location = new System.Drawing.Point(12, 87);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(920, 426);
            this.tabControl1.TabIndex = 14;
            // 
            // PersonDetails
            // 
            this.PersonDetails.Controls.Add(this.addPerson1);
            this.PersonDetails.Location = new System.Drawing.Point(4, 22);
            this.PersonDetails.Name = "PersonDetails";
            this.PersonDetails.Padding = new System.Windows.Forms.Padding(3);
            this.PersonDetails.Size = new System.Drawing.Size(912, 400);
            this.PersonDetails.TabIndex = 0;
            this.PersonDetails.Text = "Person Details";
            this.PersonDetails.UseVisualStyleBackColor = true;
            // 
            // addPerson1
            // 
            this.addPerson1.Location = new System.Drawing.Point(6, 6);
            this.addPerson1.Name = "addPerson1";
            this.addPerson1.Size = new System.Drawing.Size(882, 361);
            this.addPerson1.TabIndex = 0;
            this.addPerson1.Load += new System.EventHandler(this.addPerson1_Load);
            // 
            // UserDetails
            // 
            this.UserDetails.Controls.Add(this.BtnBack);
            this.UserDetails.Controls.Add(this.BtnSave);
            this.UserDetails.Controls.Add(this.TBPassword);
            this.UserDetails.Controls.Add(this.TBUserName);
            this.UserDetails.Controls.Add(this.RbDisactive);
            this.UserDetails.Controls.Add(this.RbActive);
            this.UserDetails.Controls.Add(this.panel1);
            this.UserDetails.Controls.Add(this.label2);
            this.UserDetails.Controls.Add(this.label5);
            this.UserDetails.Controls.Add(this.label4);
            this.UserDetails.Controls.Add(this.label3);
            this.UserDetails.Controls.Add(this.LabUserID);
            this.UserDetails.Controls.Add(this.Label1);
            this.UserDetails.Location = new System.Drawing.Point(4, 22);
            this.UserDetails.Name = "UserDetails";
            this.UserDetails.Padding = new System.Windows.Forms.Padding(3);
            this.UserDetails.Size = new System.Drawing.Size(912, 400);
            this.UserDetails.TabIndex = 1;
            this.UserDetails.Text = "User Details";
            this.UserDetails.UseVisualStyleBackColor = true;
            // 
            // BtnBack
            // 
            this.BtnBack.BackColor = System.Drawing.Color.White;
            this.BtnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnBack.Location = new System.Drawing.Point(687, 354);
            this.BtnBack.Name = "BtnBack";
            this.BtnBack.Size = new System.Drawing.Size(96, 40);
            this.BtnBack.TabIndex = 17;
            this.BtnBack.Text = "Back";
            this.BtnBack.UseVisualStyleBackColor = false;
            this.BtnBack.Click += new System.EventHandler(this.BtnBack_Click);
            // 
            // BtnSave
            // 
            this.BtnSave.BackColor = System.Drawing.Color.White;
            this.BtnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnSave.Location = new System.Drawing.Point(810, 354);
            this.BtnSave.Name = "BtnSave";
            this.BtnSave.Size = new System.Drawing.Size(96, 40);
            this.BtnSave.TabIndex = 15;
            this.BtnSave.Text = "Save";
            this.BtnSave.UseVisualStyleBackColor = false;
            this.BtnSave.Click += new System.EventHandler(this.BtnSave_Click);
            // 
            // TBPassword
            // 
            this.TBPassword.Location = new System.Drawing.Point(182, 132);
            this.TBPassword.Name = "TBPassword";
            this.TBPassword.PasswordChar = '*';
            this.TBPassword.Size = new System.Drawing.Size(134, 20);
            this.TBPassword.TabIndex = 9;
            this.TBPassword.Validating += new System.ComponentModel.CancelEventHandler(this.TBPassword_Validating);
            // 
            // TBUserName
            // 
            this.TBUserName.Location = new System.Drawing.Point(182, 94);
            this.TBUserName.Name = "TBUserName";
            this.TBUserName.Size = new System.Drawing.Size(134, 20);
            this.TBUserName.TabIndex = 8;
            this.TBUserName.Validating += new System.ComponentModel.CancelEventHandler(this.TBUserName_Validating);
            // 
            // RbDisactive
            // 
            this.RbDisactive.AutoSize = true;
            this.RbDisactive.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RbDisactive.Location = new System.Drawing.Point(766, 74);
            this.RbDisactive.Name = "RbDisactive";
            this.RbDisactive.Size = new System.Drawing.Size(101, 23);
            this.RbDisactive.TabIndex = 7;
            this.RbDisactive.Text = "Disactive";
            this.RbDisactive.UseVisualStyleBackColor = true;
            // 
            // RbActive
            // 
            this.RbActive.AutoSize = true;
            this.RbActive.Checked = true;
            this.RbActive.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RbActive.Location = new System.Drawing.Point(766, 35);
            this.RbActive.Name = "RbActive";
            this.RbActive.Size = new System.Drawing.Size(78, 23);
            this.RbActive.TabIndex = 6;
            this.RbActive.TabStop = true;
            this.RbActive.Text = "Active";
            this.RbActive.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.PanelSubPersomission);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.RbNo);
            this.panel1.Controls.Add(this.RbYes);
            this.panel1.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel1.Location = new System.Drawing.Point(207, 181);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(436, 185);
            this.panel1.TabIndex = 5;
            // 
            // PanelSubPersomission
            // 
            this.PanelSubPersomission.Controls.Add(this.CHBUserLog);
            this.PanelSubPersomission.Controls.Add(this.CHBLaw);
            this.PanelSubPersomission.Controls.Add(this.CHBReward);
            this.PanelSubPersomission.Controls.Add(this.CHBPlayers);
            this.PanelSubPersomission.Controls.Add(this.CHBQuastions);
            this.PanelSubPersomission.Controls.Add(this.CHBUsers);
            this.PanelSubPersomission.Enabled = false;
            this.PanelSubPersomission.Location = new System.Drawing.Point(138, 60);
            this.PanelSubPersomission.Name = "PanelSubPersomission";
            this.PanelSubPersomission.Size = new System.Drawing.Size(295, 122);
            this.PanelSubPersomission.TabIndex = 11;
            // 
            // CHBLaw
            // 
            this.CHBLaw.AutoSize = true;
            this.CHBLaw.Location = new System.Drawing.Point(180, 99);
            this.CHBLaw.Name = "CHBLaw";
            this.CHBLaw.Size = new System.Drawing.Size(83, 20);
            this.CHBLaw.TabIndex = 3;
            this.CHBLaw.Tag = "16";
            this.CHBLaw.Text = "For Laws";
            this.CHBLaw.UseVisualStyleBackColor = true;
            // 
            // CHBReward
            // 
            this.CHBReward.AutoSize = true;
            this.CHBReward.Location = new System.Drawing.Point(180, 40);
            this.CHBReward.Name = "CHBReward";
            this.CHBReward.Size = new System.Drawing.Size(100, 20);
            this.CHBReward.TabIndex = 2;
            this.CHBReward.Tag = "4";
            this.CHBReward.Text = "For Reward";
            this.CHBReward.UseVisualStyleBackColor = true;
            // 
            // CHBPlayers
            // 
            this.CHBPlayers.AutoSize = true;
            this.CHBPlayers.Location = new System.Drawing.Point(53, 40);
            this.CHBPlayers.Name = "CHBPlayers";
            this.CHBPlayers.Size = new System.Drawing.Size(98, 20);
            this.CHBPlayers.TabIndex = 2;
            this.CHBPlayers.Tag = "2";
            this.CHBPlayers.Text = "For Players";
            this.CHBPlayers.UseVisualStyleBackColor = true;
            // 
            // CHBQuastions
            // 
            this.CHBQuastions.AutoSize = true;
            this.CHBQuastions.Location = new System.Drawing.Point(54, 99);
            this.CHBQuastions.Name = "CHBQuastions";
            this.CHBQuastions.Size = new System.Drawing.Size(114, 20);
            this.CHBQuastions.TabIndex = 1;
            this.CHBQuastions.Tag = "8";
            this.CHBQuastions.Text = "For Quastions\r\n";
            this.CHBQuastions.UseVisualStyleBackColor = true;
            // 
            // CHBUsers
            // 
            this.CHBUsers.AutoSize = true;
            this.CHBUsers.Location = new System.Drawing.Point(104, 14);
            this.CHBUsers.Name = "CHBUsers";
            this.CHBUsers.Size = new System.Drawing.Size(86, 20);
            this.CHBUsers.TabIndex = 0;
            this.CHBUsers.Tag = "1";
            this.CHBUsers.Text = "For Users\r\n";
            this.CHBUsers.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(3, 15);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(93, 19);
            this.label6.TabIndex = 10;
            this.label6.Text = "Allow All: ";
            // 
            // RbNo
            // 
            this.RbNo.AutoSize = true;
            this.RbNo.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RbNo.Location = new System.Drawing.Point(298, 15);
            this.RbNo.Name = "RbNo";
            this.RbNo.Size = new System.Drawing.Size(89, 27);
            this.RbNo.TabIndex = 9;
            this.RbNo.Text = "Reject";
            this.RbNo.UseVisualStyleBackColor = true;
            this.RbNo.Click += new System.EventHandler(this.RBReject_Click);
            // 
            // RbYes
            // 
            this.RbYes.AutoSize = true;
            this.RbYes.Checked = true;
            this.RbYes.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RbYes.Location = new System.Drawing.Point(138, 15);
            this.RbYes.Name = "RbYes";
            this.RbYes.Size = new System.Drawing.Size(92, 27);
            this.RbYes.TabIndex = 8;
            this.RbYes.TabStop = true;
            this.RbYes.Text = "Accebt";
            this.RbYes.UseVisualStyleBackColor = true;
            this.RbYes.Click += new System.EventHandler(this.RBAllow_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(635, 33);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(96, 19);
            this.label2.TabIndex = 4;
            this.label2.Text = "Is Active : ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(43, 130);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(98, 19);
            this.label5.TabIndex = 3;
            this.label5.Text = "Password: ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(32, 96);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(109, 19);
            this.label4.TabIndex = 2;
            this.label4.Text = "User Name: ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(32, 193);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(109, 19);
            this.label3.TabIndex = 2;
            this.label3.Text = "Permission: ";
            // 
            // LabUserID
            // 
            this.LabUserID.AutoSize = true;
            this.LabUserID.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabUserID.Location = new System.Drawing.Point(178, 51);
            this.LabUserID.Name = "LabUserID";
            this.LabUserID.Size = new System.Drawing.Size(59, 19);
            this.LabUserID.TabIndex = 1;
            this.LabUserID.Text = "[????]";
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label1.Location = new System.Drawing.Point(55, 51);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(86, 19);
            this.Label1.TabIndex = 0;
            this.Label1.Text = "User ID : ";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Knowlage_Sword_Game.Properties.Resources.Close_64;
            this.pictureBox1.Location = new System.Drawing.Point(803, 13);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(100, 50);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 15;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // CHUserLog
            // 
            this.CHBUserLog.AutoSize = true;
            this.CHBUserLog.Location = new System.Drawing.Point(104, 66);
            this.CHBUserLog.Name = "CHUserLog";
            this.CHBUserLog.Size = new System.Drawing.Size(113, 20);
            this.CHBUserLog.TabIndex = 4;
            this.CHBUserLog.Tag = "32";
            this.CHBUserLog.Text = "For User Logs";
            this.CHBUserLog.UseVisualStyleBackColor = true;
            // 
            // FrmAddEditUser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(955, 573);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.BtnClose);
            this.Controls.Add(this.LabAddress);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmAddEditUser";
            this.Text = "FrmAddEditUser";
            this.Load += new System.EventHandler(this.FrmAddEditUser_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.PersonDetails.ResumeLayout(false);
            this.UserDetails.ResumeLayout(false);
            this.UserDetails.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.PanelSubPersomission.ResumeLayout(false);
            this.PanelSubPersomission.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label LabAddress;
        private System.Windows.Forms.Button BtnClose;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage PersonDetails;
        private System.Windows.Forms.TabPage UserDetails;
        private System.Windows.Forms.RadioButton RbYes;
        private System.Windows.Forms.RadioButton RbDisactive;
        private System.Windows.Forms.RadioButton RbActive;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label Label1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.RadioButton RbNo;
        private System.Windows.Forms.Label LabUserID;
        private System.Windows.Forms.TextBox TBPassword;
        private System.Windows.Forms.TextBox TBUserName;
        private System.Windows.Forms.Panel PanelSubPersomission;
        private System.Windows.Forms.CheckBox CHBLaw;
        private System.Windows.Forms.CheckBox CHBReward;
        private System.Windows.Forms.CheckBox CHBPlayers;
        private System.Windows.Forms.CheckBox CHBQuastions;
        private System.Windows.Forms.CheckBox CHBUsers;
        private AddPerson addPerson1;
        private System.Windows.Forms.Button BtnSave;
        private System.Windows.Forms.Button BtnBack;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.CheckBox CHBUserLog;
    }
}
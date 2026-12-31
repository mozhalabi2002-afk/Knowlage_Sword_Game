namespace Knowlage_Sword_Game
{
    partial class AddPerson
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.LinkImage = new System.Windows.Forms.LinkLabel();
            this.LinkRemoveIm = new System.Windows.Forms.LinkLabel();
            this.PbPersonImage = new System.Windows.Forms.PictureBox();
            this.TBFirstName = new System.Windows.Forms.TextBox();
            this.TBEmail = new System.Windows.Forms.TextBox();
            this.TBLastName = new System.Windows.Forms.TextBox();
            this.TBPhone = new System.Windows.Forms.TextBox();
            this.RBMale = new System.Windows.Forms.RadioButton();
            this.RBFemale = new System.Windows.Forms.RadioButton();
            this.CBCountryName = new System.Windows.Forms.ComboBox();
            this.LabPersonID = new System.Windows.Forms.Label();
            this.BtnNext = new System.Windows.Forms.Button();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.panel1 = new System.Windows.Forms.Panel();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.PbPersonImage)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(3, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(28, 19);
            this.label1.TabIndex = 0;
            this.label1.Text = "ID";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(3, 90);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 19);
            this.label2.TabIndex = 1;
            this.label2.Text = "First Name";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(362, 227);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(60, 19);
            this.label3.TabIndex = 3;
            this.label3.Text = "Phone";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(327, 91);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(95, 19);
            this.label4.TabIndex = 2;
            this.label4.Text = "Last Name";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(9, 227);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(54, 19);
            this.label5.TabIndex = 2;
            this.label5.Text = "Email";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(9, 158);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(68, 19);
            this.label6.TabIndex = 3;
            this.label6.Text = "Gendor";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(327, 160);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(125, 19);
            this.label7.TabIndex = 4;
            this.label7.Text = "Country Name";
            // 
            // LinkImage
            // 
            this.LinkImage.AutoSize = true;
            this.LinkImage.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LinkImage.Location = new System.Drawing.Point(736, 226);
            this.LinkImage.Name = "LinkImage";
            this.LinkImage.Size = new System.Drawing.Size(73, 16);
            this.LinkImage.TabIndex = 7;
            this.LinkImage.TabStop = true;
            this.LinkImage.Text = "Set Image";
            this.LinkImage.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LinkImage_LinkClicked);
            // 
            // LinkRemoveIm
            // 
            this.LinkRemoveIm.AutoSize = true;
            this.LinkRemoveIm.Location = new System.Drawing.Point(736, 256);
            this.LinkRemoveIm.Name = "LinkRemoveIm";
            this.LinkRemoveIm.Size = new System.Drawing.Size(76, 13);
            this.LinkRemoveIm.TabIndex = 8;
            this.LinkRemoveIm.TabStop = true;
            this.LinkRemoveIm.Text = "RemoveImage";
            this.LinkRemoveIm.Visible = false;
            this.LinkRemoveIm.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LinkRemoveIm_LinkClicked);
            // 
            // PbPersonImage
            // 
            this.PbPersonImage.ErrorImage = global::Knowlage_Sword_Game.Properties.Resources.Male_512;
            this.PbPersonImage.Image = global::Knowlage_Sword_Game.Properties.Resources.Male_512;
            this.PbPersonImage.Location = new System.Drawing.Point(686, 27);
            this.PbPersonImage.Name = "PbPersonImage";
            this.PbPersonImage.Size = new System.Drawing.Size(177, 185);
            this.PbPersonImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PbPersonImage.TabIndex = 7;
            this.PbPersonImage.TabStop = false;
            // 
            // TBFirstName
            // 
            this.TBFirstName.Location = new System.Drawing.Point(133, 88);
            this.TBFirstName.Name = "TBFirstName";
            this.TBFirstName.Size = new System.Drawing.Size(135, 20);
            this.TBFirstName.TabIndex = 0;
            this.TBFirstName.Validating += new System.ComponentModel.CancelEventHandler(this.ValidateEmptyTextBox);
            // 
            // TBEmail
            // 
            this.TBEmail.Location = new System.Drawing.Point(126, 226);
            this.TBEmail.Name = "TBEmail";
            this.TBEmail.Size = new System.Drawing.Size(135, 20);
            this.TBEmail.TabIndex = 5;
            this.TBEmail.Validating += new System.ComponentModel.CancelEventHandler(this.TBEmail_Validating);
            // 
            // TBLastName
            // 
            this.TBLastName.Location = new System.Drawing.Point(499, 93);
            this.TBLastName.Name = "TBLastName";
            this.TBLastName.Size = new System.Drawing.Size(144, 20);
            this.TBLastName.TabIndex = 1;
            this.TBLastName.Validating += new System.ComponentModel.CancelEventHandler(this.ValidateEmptyTextBox);
            // 
            // TBPhone
            // 
            this.TBPhone.Location = new System.Drawing.Point(499, 229);
            this.TBPhone.Name = "TBPhone";
            this.TBPhone.Size = new System.Drawing.Size(144, 20);
            this.TBPhone.TabIndex = 6;
            this.TBPhone.Validating += new System.ComponentModel.CancelEventHandler(this.ValidateEmptyTextBox);
            // 
            // RBMale
            // 
            this.RBMale.AutoSize = true;
            this.RBMale.Checked = true;
            this.RBMale.Location = new System.Drawing.Point(133, 154);
            this.RBMale.Name = "RBMale";
            this.RBMale.Size = new System.Drawing.Size(47, 17);
            this.RBMale.TabIndex = 2;
            this.RBMale.TabStop = true;
            this.RBMale.Text = "Male";
            this.RBMale.UseVisualStyleBackColor = true;
            this.RBMale.Click += new System.EventHandler(this.RBMale_Click);
            // 
            // RBFemale
            // 
            this.RBFemale.AutoSize = true;
            this.RBFemale.Location = new System.Drawing.Point(202, 156);
            this.RBFemale.Name = "RBFemale";
            this.RBFemale.Size = new System.Drawing.Size(59, 17);
            this.RBFemale.TabIndex = 3;
            this.RBFemale.Text = "Female";
            this.RBFemale.UseVisualStyleBackColor = true;
            this.RBFemale.Click += new System.EventHandler(this.RBFemale_Click);
            // 
            // CBCountryName
            // 
            this.CBCountryName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CBCountryName.FormattingEnabled = true;
            this.CBCountryName.ItemHeight = 13;
            this.CBCountryName.Location = new System.Drawing.Point(499, 158);
            this.CBCountryName.Name = "CBCountryName";
            this.CBCountryName.Size = new System.Drawing.Size(144, 21);
            this.CBCountryName.TabIndex = 16;
            this.CBCountryName.Enter += new System.EventHandler(this.CBCountryName_Enter);
            // 
            // LabPersonID
            // 
            this.LabPersonID.AutoSize = true;
            this.LabPersonID.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabPersonID.Location = new System.Drawing.Point(180, 27);
            this.LabPersonID.Name = "LabPersonID";
            this.LabPersonID.Size = new System.Drawing.Size(36, 19);
            this.LabPersonID.TabIndex = 17;
            this.LabPersonID.Text = "???";
            // 
            // BtnNext
            // 
            this.BtnNext.BackColor = System.Drawing.Color.White;
            this.BtnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnNext.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnNext.Location = new System.Drawing.Point(742, 322);
            this.BtnNext.Name = "BtnNext";
            this.BtnNext.Size = new System.Drawing.Size(87, 32);
            this.BtnNext.TabIndex = 9;
            this.BtnNext.Text = "Next";
            this.BtnNext.UseVisualStyleBackColor = false;
            this.BtnNext.Click += new System.EventHandler(this.BtnNext_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.LinkRemoveIm);
            this.panel1.Controls.Add(this.PbPersonImage);
            this.panel1.Controls.Add(this.LinkImage);
            this.panel1.Controls.Add(this.CBCountryName);
            this.panel1.Controls.Add(this.LabPersonID);
            this.panel1.Controls.Add(this.TBPhone);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.TBLastName);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.RBFemale);
            this.panel1.Controls.Add(this.TBFirstName);
            this.panel1.Controls.Add(this.RBMale);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.TBEmail);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Location = new System.Drawing.Point(3, 21);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(876, 284);
            this.panel1.TabIndex = 19;
            // 
            // errorProvider1
            // 
            this.errorProvider1.BlinkRate = 1000;
            this.errorProvider1.ContainerControl = this;
            // 
            // AddPerson
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.BtnNext);
            this.Name = "AddPerson";
            this.Size = new System.Drawing.Size(882, 361);
            this.Load += new System.EventHandler(this.AddPerson_Load);
            ((System.ComponentModel.ISupportInitialize)(this.PbPersonImage)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.LinkLabel LinkImage;
        private System.Windows.Forms.LinkLabel LinkRemoveIm;
        private System.Windows.Forms.PictureBox PbPersonImage;
        private System.Windows.Forms.TextBox TBFirstName;
        private System.Windows.Forms.TextBox TBEmail;
        private System.Windows.Forms.TextBox TBLastName;
        private System.Windows.Forms.TextBox TBPhone;
        private System.Windows.Forms.RadioButton RBMale;
        private System.Windows.Forms.RadioButton RBFemale;
        private System.Windows.Forms.ComboBox CBCountryName;
        private System.Windows.Forms.Label LabPersonID;
        private System.Windows.Forms.Button BtnNext;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}

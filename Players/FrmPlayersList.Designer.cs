namespace Knowlage_Sword_Game.Players
{
    partial class FrmPlayersList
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
            this.label1 = new System.Windows.Forms.Label();
            this.DGVPlayersList = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.showPlayerCardToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.addNewPlayerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.updatePlayerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.changeLevelToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
            this.activePlayerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.blockPlayerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label2 = new System.Windows.Forms.Label();
            this.CBFilters = new System.Windows.Forms.ComboBox();
            this.TBFilter = new System.Windows.Forms.TextBox();
            this.BtnAddNew = new System.Windows.Forms.Button();
            this.BtnClose = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.LabRecord = new System.Windows.Forms.Label();
            this.CBIsActive = new System.Windows.Forms.ComboBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.DGVPlayersList)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.label1.Location = new System.Drawing.Point(345, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(303, 58);
            this.label1.TabIndex = 0;
            this.label1.Text = "Players List";
            // 
            // DGVPlayersList
            // 
            this.DGVPlayersList.BackgroundColor = System.Drawing.Color.White;
            this.DGVPlayersList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGVPlayersList.ContextMenuStrip = this.contextMenuStrip1;
            this.DGVPlayersList.Location = new System.Drawing.Point(12, 176);
            this.DGVPlayersList.Name = "DGVPlayersList";
            this.DGVPlayersList.Size = new System.Drawing.Size(981, 370);
            this.DGVPlayersList.TabIndex = 1;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.showPlayerCardToolStripMenuItem,
            this.toolStripMenuItem2,
            this.addNewPlayerToolStripMenuItem,
            this.updatePlayerToolStripMenuItem,
            this.toolStripMenuItem3,
            this.changeLevelToolStripMenuItem,
            this.toolStripMenuItem4,
            this.activePlayerToolStripMenuItem,
            this.blockPlayerToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(215, 202);
            this.contextMenuStrip1.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStrip1_Opening);
            // 
            // showPlayerCardToolStripMenuItem
            // 
            this.showPlayerCardToolStripMenuItem.Name = "showPlayerCardToolStripMenuItem";
            this.showPlayerCardToolStripMenuItem.Size = new System.Drawing.Size(214, 22);
            this.showPlayerCardToolStripMenuItem.Text = "Show Player Card ";
            this.showPlayerCardToolStripMenuItem.Click += new System.EventHandler(this.showPlayerCardToolStripMenuItem_Click);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(214, 22);
            this.toolStripMenuItem2.Text = "----------------------------";
            // 
            // addNewPlayerToolStripMenuItem
            // 
            this.addNewPlayerToolStripMenuItem.Name = "addNewPlayerToolStripMenuItem";
            this.addNewPlayerToolStripMenuItem.Size = new System.Drawing.Size(214, 22);
            this.addNewPlayerToolStripMenuItem.Text = "Add New Player ";
            this.addNewPlayerToolStripMenuItem.Click += new System.EventHandler(this.addNewPlayerToolStripMenuItem_Click);
            // 
            // updatePlayerToolStripMenuItem
            // 
            this.updatePlayerToolStripMenuItem.Name = "updatePlayerToolStripMenuItem";
            this.updatePlayerToolStripMenuItem.Size = new System.Drawing.Size(214, 22);
            this.updatePlayerToolStripMenuItem.Text = "Update Player ";
            this.updatePlayerToolStripMenuItem.Click += new System.EventHandler(this.updatePlayerToolStripMenuItem_Click);
            // 
            // toolStripMenuItem3
            // 
            this.toolStripMenuItem3.Name = "toolStripMenuItem3";
            this.toolStripMenuItem3.Size = new System.Drawing.Size(214, 22);
            this.toolStripMenuItem3.Text = "----------------------------";
            // 
            // changeLevelToolStripMenuItem
            // 
            this.changeLevelToolStripMenuItem.Name = "changeLevelToolStripMenuItem";
            this.changeLevelToolStripMenuItem.Size = new System.Drawing.Size(214, 22);
            this.changeLevelToolStripMenuItem.Text = "Change Level";
            this.changeLevelToolStripMenuItem.Click += new System.EventHandler(this.changeLevelToolStripMenuItem_Click);
            // 
            // toolStripMenuItem4
            // 
            this.toolStripMenuItem4.Name = "toolStripMenuItem4";
            this.toolStripMenuItem4.Size = new System.Drawing.Size(214, 22);
            this.toolStripMenuItem4.Text = "----------------------------";
            // 
            // activePlayerToolStripMenuItem
            // 
            this.activePlayerToolStripMenuItem.Name = "activePlayerToolStripMenuItem";
            this.activePlayerToolStripMenuItem.Size = new System.Drawing.Size(214, 22);
            this.activePlayerToolStripMenuItem.Text = "Active Player";
            this.activePlayerToolStripMenuItem.Click += new System.EventHandler(this.activePlayerToolStripMenuItem_Click);
            // 
            // blockPlayerToolStripMenuItem
            // 
            this.blockPlayerToolStripMenuItem.Name = "blockPlayerToolStripMenuItem";
            this.blockPlayerToolStripMenuItem.Size = new System.Drawing.Size(214, 22);
            this.blockPlayerToolStripMenuItem.Text = "Block Player ";
            this.blockPlayerToolStripMenuItem.Click += new System.EventHandler(this.blockPlayerToolStripMenuItem_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(41, 121);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 18);
            this.label2.TabIndex = 2;
            this.label2.Text = "Filter By : ";
            // 
            // CBFilters
            // 
            this.CBFilters.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CBFilters.FormattingEnabled = true;
            this.CBFilters.Items.AddRange(new object[] {
            "None",
            "Player ID",
            "Level",
            "Player Name",
            "Gendor",
            "Email",
            "Phone",
            "Is Active"});
            this.CBFilters.Location = new System.Drawing.Point(154, 121);
            this.CBFilters.Name = "CBFilters";
            this.CBFilters.Size = new System.Drawing.Size(159, 21);
            this.CBFilters.TabIndex = 3;
            this.CBFilters.TextChanged += new System.EventHandler(this.CBFilters_TextChanged);
            // 
            // TBFilter
            // 
            this.TBFilter.Location = new System.Drawing.Point(387, 121);
            this.TBFilter.Name = "TBFilter";
            this.TBFilter.Size = new System.Drawing.Size(178, 20);
            this.TBFilter.TabIndex = 4;
            this.TBFilter.Visible = false;
            this.TBFilter.TextChanged += new System.EventHandler(this.TBFilter_TextChanged);
            // 
            // BtnAddNew
            // 
            this.BtnAddNew.BackColor = System.Drawing.Color.White;
            this.BtnAddNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnAddNew.Location = new System.Drawing.Point(873, 107);
            this.BtnAddNew.Name = "BtnAddNew";
            this.BtnAddNew.Size = new System.Drawing.Size(103, 34);
            this.BtnAddNew.TabIndex = 5;
            this.BtnAddNew.Text = "Add New";
            this.BtnAddNew.UseVisualStyleBackColor = false;
            this.BtnAddNew.Click += new System.EventHandler(this.BtnAddNew_Click);
            // 
            // BtnClose
            // 
            this.BtnClose.BackColor = System.Drawing.Color.White;
            this.BtnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnClose.Location = new System.Drawing.Point(873, 552);
            this.BtnClose.Name = "BtnClose";
            this.BtnClose.Size = new System.Drawing.Size(103, 34);
            this.BtnClose.TabIndex = 6;
            this.BtnClose.Text = "Close";
            this.BtnClose.UseVisualStyleBackColor = false;
            this.BtnClose.Click += new System.EventHandler(this.BtnClose_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(41, 568);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(82, 18);
            this.label3.TabIndex = 7;
            this.label3.Text = "Records : ";
            // 
            // LabRecord
            // 
            this.LabRecord.AutoSize = true;
            this.LabRecord.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabRecord.Location = new System.Drawing.Point(151, 568);
            this.LabRecord.Name = "LabRecord";
            this.LabRecord.Size = new System.Drawing.Size(18, 18);
            this.LabRecord.TabIndex = 8;
            this.LabRecord.Text = "0";
            // 
            // CBIsActive
            // 
            this.CBIsActive.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CBIsActive.FormattingEnabled = true;
            this.CBIsActive.Items.AddRange(new object[] {
            "All",
            "Active",
            "Disactive"});
            this.CBIsActive.Location = new System.Drawing.Point(387, 122);
            this.CBIsActive.Name = "CBIsActive";
            this.CBIsActive.Size = new System.Drawing.Size(121, 21);
            this.CBIsActive.TabIndex = 9;
            this.CBIsActive.Visible = false;
            this.CBIsActive.TextChanged += new System.EventHandler(this.CBIsActive_TextChanged);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Knowlage_Sword_Game.Properties.Resources.Close_64;
            this.pictureBox1.Location = new System.Drawing.Point(876, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(100, 50);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 10;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // FrmPlayersList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1006, 591);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.CBIsActive);
            this.Controls.Add(this.LabRecord);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.BtnClose);
            this.Controls.Add(this.BtnAddNew);
            this.Controls.Add(this.TBFilter);
            this.Controls.Add(this.CBFilters);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.DGVPlayersList);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmPlayersList";
            this.Text = "FrmPlayersList";
            this.Load += new System.EventHandler(this.FrmPlayersList_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DGVPlayersList)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView DGVPlayersList;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox CBFilters;
        private System.Windows.Forms.TextBox TBFilter;
        private System.Windows.Forms.Button BtnAddNew;
        private System.Windows.Forms.Button BtnClose;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label LabRecord;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem showPlayerCardToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem addNewPlayerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem updatePlayerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem4;
        private System.Windows.Forms.ToolStripMenuItem activePlayerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem blockPlayerToolStripMenuItem;
        private System.Windows.Forms.ComboBox CBIsActive;
        private System.Windows.Forms.ToolStripMenuItem changeLevelToolStripMenuItem;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}
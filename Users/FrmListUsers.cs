using BussinessLayerGame;
using Knowlage_Sword_Game.clsGlobal;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Knowlage_Sword_Game
{
    public partial class FrmListUsers : Form
    {
        
        private static DataTable dtAllUser = ClsUser.GetAllUsers();
        private DataTable dtUser = dtAllUser.DefaultView.ToTable(false, "UserID", "UserName", "FirstName", "LastName","Email","Phone");

        public FrmListUsers()
        {
            InitializeComponent();
        }

        private void RefershData()
        {

            dtAllUser=ClsUser.GetAllUsers();
            dtUser= dtAllUser.DefaultView.ToTable(false, "UserID", "UserName", "FirstName", "LastName", "Email", "Phone");
            DGVUsers.DataSource=dtUser;
            CBFilters.SelectedIndex = 0;
            LabRecord.Text = DGVUsers.Rows.Count.ToString();

            FormateDataGridView();




        }

        private void FormateDataGridView()
        {
            if (DGVUsers.Rows.Count > 0)
            {

                DGVUsers.Columns[0].HeaderText = "User ID";
                DGVUsers.Columns[0].Width = 100;


                DGVUsers.Columns[1].HeaderText = "User Name";
                DGVUsers.Columns[1].Width = 120;

                DGVUsers.Columns[2].HeaderText = "First Name";
                DGVUsers.Columns[2].Width = 120;

                DGVUsers.Columns[3].HeaderText = "Last Name";
                DGVUsers.Columns[3].Width = 120;

                DGVUsers.Columns[4].HeaderText = "Email";
                DGVUsers.Columns[4].Width = 200;

                DGVUsers.Columns[5].HeaderText = "Phone";
                DGVUsers.Columns[5].Width = 110;


            }
        }

        private void FrmListUsers_Load(object sender, EventArgs e)
        {
            RefershData();

        }

        private void CBFilters_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (CBFilters.Text != "None")
            {
                TBFilter.Visible = true;
                TBFilter.Clear();
                TBFilter.Focus();
            }
            else
                TBFilter.Visible = false;



        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
            FrmUserHome frm= new FrmUserHome();
            frm.Show();
            
        }

        private void TBFilter_TextChanged(object sender, EventArgs e)
        {

            string FilterColumn = "";

            switch (CBFilters.Text)
            {
                case "User ID":FilterColumn = "UserID";break;

                case "User Name":FilterColumn = "UserName";break;
                case "First Name": FilterColumn = "FirstName"; break;
                case "Last Name": FilterColumn = "LastName"; break;
                case "Email": FilterColumn = "Email"; break;
                case "Phone": FilterColumn = "Phone"; break;
                default: FilterColumn = "";break;


            }


            if (CBFilters.Text == "None" || TBFilter.Text == "")
            {
                dtUser.DefaultView.RowFilter = "";
                LabRecord.Text = DGVUsers.Rows.Count.ToString();
                return;
            }

            else if (CBFilters.Text == "User ID")
            {
                dtUser.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, TBFilter.Text);
            }
            else
            {
                dtUser.DefaultView.RowFilter = string.Format("[{0}] like '{1}%'", FilterColumn, TBFilter.Text);

            }

            LabRecord.Text = DGVUsers.Rows.Count.ToString();

        }

        private void TBFilter_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (e.KeyChar == 13)
            {
                TBFilter_TextChanged(null, null);
            }

            if(CBFilters.Text=="User ID")
            {
                e.Handled=!char.IsDigit(e.KeyChar)&&!char.IsControl(e.KeyChar);
            }
        }

        private void BtnAddNew_Click(object sender, EventArgs e)
        {
            this.Close();
            FrmAddEditUser frmAdd=new FrmAddEditUser();
            frmAdd.FinshFromFounction += ()=>{ FrmListUsers frm1 = new FrmListUsers();frm1.Show(); };
            frmAdd.Show();
        }

        private void updateUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int UserID = Convert.ToInt32(DGVUsers.CurrentRow.Cells[0].Value);
            this.Close();
            FrmAddEditUser frmAdd = new FrmAddEditUser(UserID);
            frmAdd.FinshFromFounction += () => { FrmListUsers frm1 = new FrmListUsers(); frm1.Show(); };
            frmAdd.Show();
        }

        private void addNewUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
            FrmAddEditUser frmAdd = new FrmAddEditUser();
            frmAdd.FinshFromFounction += () => { FrmListUsers frm1 = new FrmListUsers(); frm1.Show(); };
            frmAdd.Show();
        }

        private void showUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int UserID = Convert.ToInt32(DGVUsers.CurrentRow.Cells[0].Value);
            FrmShowInfoUser frmShowInfoUser = new FrmShowInfoUser(UserID);
            FrmShowInfoUser.FinshFromForm += () => { FrmListUsers frm = new FrmListUsers();frm.Show(); };
            this.Close();
            frmShowInfoUser.Show();
            
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int UserID = Convert.ToInt32(DGVUsers.CurrentRow.Cells[0].Value);
            FrmChangePassword frmChangePassword = new FrmChangePassword(UserID);
            frmChangePassword.FinshFromForm += () => { FrmListUsers frm = new FrmListUsers(); frm.Show(); };
            this.Close();
            frmChangePassword.ShowDialog();
        }

        private void activeUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int UserID = Convert.ToInt32(DGVUsers.CurrentRow.Cells[0].Value);
            if (ClsUser.ChangeActiveUser(UserID, true))
            {
                LoginUser.AddNewUserLog($"Active user with id {UserID}");

                MessageBox.Show("Active User is done", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Active User is fail", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void blockUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int UserID = Convert.ToInt32(DGVUsers.CurrentRow.Cells[0].Value);
            if (ClsUser.ChangeActiveUser(UserID, false))
            {
                LoginUser.AddNewUserLog($"Block user with id {UserID}");
                MessageBox.Show("Block User is done", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Block User is fail", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            int UserID = Convert.ToInt32(DGVUsers.CurrentRow.Cells[0].Value);
            if (ClsUser.FindUserByUserID(UserID).IsActive)
            {
                activeUserToolStripMenuItem.Enabled = false;
                blockUserToolStripMenuItem.Enabled = true;

            }
            else
            {
                blockUserToolStripMenuItem.Enabled = false;
                activeUserToolStripMenuItem.Enabled = true;
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
            FrmUserHome frm = new FrmUserHome();
            frm.Show();
        }
    }
}

using BussinessLayerGame;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Knowlage_Sword_Game.Users
{
    public partial class FrmListUserLogs : Form
    {
        public delegate void FinshFromFormDelegate();
        public FinshFromFormDelegate FinshFromForm;

        private static DataTable _dtAllUserLogs;
        private static DataTable _dtUser;



        public void RefershData()
        {

            _dtAllUserLogs = ClsUserLogs.GetAllLogs();
            _dtUser = _dtAllUserLogs.DefaultView.ToTable(false, "LogID", "UserID", "UserName", "FirstName", "LastName", "Logs", "DateTime");
            DGVUserLogsList.DataSource = _dtUser;
            LabRecord.Text = _dtUser.Rows.Count.ToString();

            if (_dtUser.Rows.Count > 0)
            {

                DGVUserLogsList.Columns[0].HeaderText = "ID";
                DGVUserLogsList.Columns[0].Width = 70;

                DGVUserLogsList.Columns[1].HeaderText = "User ID";
                DGVUserLogsList.Columns[1].Width = 70;


                DGVUserLogsList.Columns[2].HeaderText = "User Name";
                DGVUserLogsList.Columns[2].Width = 120;

                DGVUserLogsList.Columns[3].HeaderText = "First Name";
                DGVUserLogsList.Columns[3].Width = 120;

                DGVUserLogsList.Columns[4].HeaderText = "Last Name";
                DGVUserLogsList.Columns[4].Width = 120;

                DGVUserLogsList.Columns[5].HeaderText = "Logs";
                DGVUserLogsList.Columns[5].Width = 250;

                DGVUserLogsList.Columns[6].HeaderText = "Data";
                DGVUserLogsList.Columns[6].Width = 180;

            }


        }


        public FrmListUserLogs()
        {
            InitializeComponent();
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();

            if (FinshFromForm != null)
            {

                FinshFromForm.Invoke();
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();

            if (FinshFromForm != null)
            {

                FinshFromForm.Invoke();
            }

        }

        private void FrmListUserLogs_Load(object sender, EventArgs e)
        {
            RefershData();
        }

        private void CBFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            TBFilter.Visible = CBFilter.Text != "None";

            if (TBFilter.Text == "None")
            {
                _dtUser.DefaultView.RowFilter = "";
                LabRecord.Text = _dtUser.Rows.Count.ToString();
            }
            else
            {
                TBFilter.Clear();
                TBFilter.Focus();
            }
        }

        private void TBFilter_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";

            switch (CBFilter.Text)
            {
                case "Log ID": FilterColumn = "ID"; break;
                case "User ID": FilterColumn = "UserID"; break;

                case "User Name": FilterColumn = "UserName"; break;
                case "First Name": FilterColumn = "FirstName"; break;
                case "Last Name": FilterColumn = "LastName"; break;
                case "Logs": FilterColumn = "Logs"; break;
                case "Date Time": FilterColumn = "Date Time"; break;

            }

            if (CBFilter.Text == "None" || TBFilter.Text == "")
            {
                _dtUser.DefaultView.RowFilter = "";
                LabRecord.Text = DGVUserLogsList.Rows.Count.ToString();
                return;
            }
            if (CBFilter.Text == "User ID" || CBFilter.Text == "Log ID")
            {
                _dtUser.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, TBFilter.Text);

            }
            else
            {
                _dtUser.DefaultView.RowFilter = string.Format("[{0}] like '{1}%'", FilterColumn, TBFilter.Text);

            }

            LabRecord.Text = DGVUserLogsList.Rows.Count.ToString();

        }

        private void TBFilter_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (e.KeyChar == 13)
            {
                TBFilter_TextChanged(null, null);
            }

            if (CBFilter.Text == "User ID" || CBFilter.Text == "Log ID")
            {
                e.Handled=!char.IsDigit(e.KeyChar)&&!char.IsControl(e.KeyChar);
            }
        }
    }
}

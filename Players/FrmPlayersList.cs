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

namespace Knowlage_Sword_Game.Players
{
    public partial class FrmPlayersList: Form
    {

        

        private static  DataTable dtAllPlayers=ClsPlayers.GetAllPlayers();
        private static DataTable dtPlayers = dtAllPlayers.DefaultView.ToTable(false, "PlayerID", "Level", "PlayerName", "Gendor", "Email", "Phone", "IsActive");


        public FrmPlayersList()
        {
            InitializeComponent();
        }

        private void RefershData()
        {
            dtAllPlayers = ClsPlayers.GetAllPlayers();
            dtPlayers = dtAllPlayers.DefaultView.ToTable(false, "PlayerID", "Level", "PlayerName", "Gendor", "Email", "Phone", "IsActive");
            DGVPlayersList.DataSource = dtPlayers;
            LabRecord.Text = dtPlayers.Rows.Count.ToString();

            if(dtPlayers.Rows.Count > 0)
            {
                DGVPlayersList.Columns[0].HeaderText = "Player ID";
                DGVPlayersList.Columns[0].Width = 110;
              

                DGVPlayersList.Columns[1].HeaderText = "Level";
                DGVPlayersList.Columns[1].Width = 80;


                DGVPlayersList.Columns[2].HeaderText = "Player Name";
                DGVPlayersList.Columns[2].Width = 180;



                DGVPlayersList.Columns[3].HeaderText = "Gendor";
                DGVPlayersList.Columns[3].Width = 100;



                DGVPlayersList.Columns[4].HeaderText = "Email";
                DGVPlayersList.Columns[4].Width = 220;

                DGVPlayersList.Columns[5].HeaderText = "Phone";
                DGVPlayersList.Columns[5].Width = 130;


                DGVPlayersList.Columns[6].HeaderText = "Is Active";
                DGVPlayersList.Columns[6].Width = 80;




            }




        }


        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
            FrmUserHome frm = new FrmUserHome();
            frm.Show();
        
        }

        private void BtnAddNew_Click(object sender, EventArgs e)
        {
            FrmAddEditPlayer frmAddEditPlayer = new FrmAddEditPlayer();
            frmAddEditPlayer.ShowDialog();
            RefershData();

        }

        private void addNewPlayerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmAddEditPlayer frmAddEditPlayer = new FrmAddEditPlayer();
            frmAddEditPlayer.ShowDialog();
            RefershData();

        }

        private void updatePlayerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PlayerID = Convert.ToInt32(DGVPlayersList.CurrentRow.Cells[0].Value);

            FrmAddEditPlayer frmAddEditPlayer = new FrmAddEditPlayer(PlayerID);
            frmAddEditPlayer.ShowDialog();
            RefershData();


        }

     
        private void activePlayerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PlayerID = Convert.ToInt32(DGVPlayersList.CurrentRow.Cells[0].Value);

            ClsPlayers.ChangeActivePlayer(PlayerID, true);
            RefershData();
        }

        private void blockPlayerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PlayerID = Convert.ToInt32(DGVPlayersList.CurrentRow.Cells[0].Value);

            ClsPlayers.ChangeActivePlayer(PlayerID, false);
            RefershData();

        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            int PlayerID = Convert.ToInt32(DGVPlayersList.CurrentRow.Cells[0].Value);
            ClsPlayers CurrentPlayer = ClsPlayers.FindPlayerByPlayerID(PlayerID);
            if (CurrentPlayer == null)
            {
                return;
            }

            if (CurrentPlayer.IsActive)
            {
                activePlayerToolStripMenuItem.Enabled=false;
                blockPlayerToolStripMenuItem.Enabled = true;
            }
            else
            {
                activePlayerToolStripMenuItem.Enabled = true;
                blockPlayerToolStripMenuItem.Enabled = false;
            }

        }

        private void FrmPlayersList_Load(object sender, EventArgs e)
        {
            RefershData();
        }

        private void CBFilters_TextChanged(object sender, EventArgs e)
        {
            TBFilter.Visible = !(CBFilters.Text == "None" || CBFilters.Text == "Is Active");
            CBIsActive.Visible = !(CBFilters.Text == "None" || CBFilters.Text != "Is Active"); ;
        }

        private void TBFilter_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";

            switch (CBFilters.Text)
            {

                case "Player ID":FilterColumn = "PlayerID"; break;
                case "Player Name": FilterColumn = "PlayerName"; break;
                default: FilterColumn = CBFilters.Text; break;

            }

            if (CBFilters.Text == "None" || string.IsNullOrEmpty(TBFilter.Text))
            {
                dtPlayers.DefaultView.RowFilter = "";
                LabRecord.Text = dtPlayers.Rows.Count.ToString();
                return;
            }
            else
            {
                if(CBFilters.Text=="Player ID" || CBFilters.Text == "Level")
                {
                    dtPlayers.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, TBFilter.Text);
                    LabRecord.Text = dtPlayers.Rows.Count.ToString();

                }
                else
                {
                    dtPlayers.DefaultView.RowFilter = string.Format("[{0}] like '{1}%'", FilterColumn, TBFilter.Text);
                    LabRecord.Text = dtPlayers.Rows.Count.ToString();

                }
            }

        }

        private void CBIsActive_TextChanged(object sender, EventArgs e)
        {
            if(CBIsActive.Text == "All")
            {

                dtPlayers.DefaultView.RowFilter = "";
                LabRecord.Text = dtPlayers.Rows.Count.ToString();
                return;

            }
            else if (CBIsActive.Text == "Active")
            {
                dtPlayers.DefaultView.RowFilter = string.Format("{0} = {1}", "IsActive", 1);
                LabRecord.Text = dtPlayers.Rows.Count.ToString();

            }
            else
            {
                dtPlayers.DefaultView.RowFilter = string.Format("{0} = {1}", "IsActive", 0);
                LabRecord.Text = dtPlayers.Rows.Count.ToString();

            }
        }

        private void changeLevelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PlayerID = Convert.ToInt32(DGVPlayersList.CurrentRow.Cells[0].Value);
            FrmChangeLevel frm = new FrmChangeLevel(PlayerID);
            frm.ShowDialog();
            RefershData();

        }

        private void showPlayerCardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PlayerID = Convert.ToInt32(DGVPlayersList.CurrentRow.Cells[0].Value);
            FrmPlayerDetails frmPlayerDetails = new FrmPlayerDetails(PlayerID);
            FrmPlayerDetails.FinshFromForm += () => { FrmPlayersList frm = new FrmPlayersList();
                frm.Show();
            };
            frmPlayerDetails.ShowDialog();
            
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
            FrmUserHome frm = new FrmUserHome();
            frm.Show();

        }
    }
}

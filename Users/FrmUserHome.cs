using BussinessLayerGame;
using Knowlage_Sword_Game.Players;
using Knowlage_Sword_Game.Users;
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
    public partial class FrmUserHome: Form
    {

        public delegate void CloseFormDelegate();
        public static CloseFormDelegate CloseForm;

        int _UserID;
        ClsUser _User;
        public FrmUserHome()
        {
            InitializeComponent();
            _UserID = ClsUserGlobal.UserGlobal.UserID??-1;
        }


        private void FrmUserHome_Load(object sender, EventArgs e)
        {
            _User = ClsUser.FindUserByUserID(_UserID);
            if (_User == null)
            {
                MessageBox.Show("User is not exit", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }

            userCardDetails1.OpenNewForm += () => { this.Close(); };
            userCardDetails1.CloseThisForm+= () => { FrmUserHome frm=new FrmUserHome();frm.Show(); };
            menuStrip1.Visible = false;
            userCardDetails1.LoadInfo(_UserID);
            HandlePermission();
        }

        private void showListUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
            FrmListUsers frm = new FrmListUsers();
            frm.Show();
        }

        private void addNewUserToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            this.Close();
            FrmAddEditUser frm = new FrmAddEditUser();
            frm.FinshFromFounction += () => { FrmUserHome frm1 = new FrmUserHome();  frm1.Show(); };
            frm.Show();
        }

        private void showPlayersListToolStripMenuItem_Click(object sender, EventArgs e)
        {

            this.Close();
            FrmPlayersList frm = new FrmPlayersList();
            frm.Show();
        }

        private void HandlePermission()
        {

            userToolStripMenuItem.Enabled = false;
            playerToolStripMenuItem1.Enabled = false;
            rewardToolStripMenuItem.Enabled = false;
            quationsToolStripMenuItem.Enabled=false;
            lawOfGameToolStripMenuItem.Enabled = false;
            userLogsToolStripMenuItem.Enabled = false;


            int Persmission = _User.Permission;

            if ((Persmission & 1) == 1)
            {
                userToolStripMenuItem.Enabled = true;
            }
            if ((Persmission & 2) == 2)
            {
                playerToolStripMenuItem1.Enabled = true;
            }
            if ((Persmission & 4) == 4)
            {
                rewardToolStripMenuItem.Enabled = true;
            }
            if ((Persmission & 8) == 8)
            {
                quationsToolStripMenuItem.Enabled = true;
            }
            if ((Persmission & 16) == 16)
            {
                lawOfGameToolStripMenuItem.Enabled = true;
            }
            if ((Persmission & 32) == 32)
            {
                userLogsToolStripMenuItem.Enabled = true;
            }

        }

        private void label1_Click(object sender, EventArgs e)
        {
            menuStrip1.Visible = !menuStrip1.Visible;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            menuStrip1.Visible = !menuStrip1.Visible;
            

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (CloseForm != null)
            {
                CloseForm.Invoke();
            }
            this.Close();
        }

        private void addNewPlayerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
            FrmAddEditPlayer frmAddEditPlayer = new FrmAddEditPlayer();
            frmAddEditPlayer.FinshFromForm += () => { FrmUserHome frm1 = new FrmUserHome(); frm1.Show(); };
            frmAddEditPlayer.Show();
        }

        private void userCardDetails1_Load(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {

        }

        private void userLogsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
            FrmListUserLogs frm=new FrmListUserLogs();
            frm.FinshFromForm = () => { FrmUserHome frm1 = new FrmUserHome(); frm1.Show(); };
                frm.Show();
        }

        private void lawOfGameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
            FrmAddLawOfGame frm = new FrmAddLawOfGame();
            frm.FinshForm += () => { FrmUserHome frm1 = new FrmUserHome(); frm1.Show(); };
            frm.Show();
        }
    }
}
    
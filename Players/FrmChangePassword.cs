using BussinessLayerGame;
using DVLD.Classes;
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
    public partial class FrmChangePassword : Form
    {
        ClsPlayers player = null;
        public FrmChangePassword(int PlayerID)
        {
            InitializeComponent();
            player = ClsPlayers.FindPlayerByPlayerID(PlayerID);
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string Password = TBNewPassword.Text;

            if(string.IsNullOrEmpty(Password))
            {
                MessageBox.Show("New password is empty", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (player.UpdatePlayerPassword(Password))
            {
                MessageBox.Show("Change Password is successfully", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Change Password is fail", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmChangePassword_Load(object sender, EventArgs e)
        {
            LabPlayerName.Text = player.PlayerName;
        }

        private void TBCurrentPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(TBCurrentPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(TBCurrentPassword, "You must fill current password");
            }else if(!player.CheckPassword(TBCurrentPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(TBCurrentPassword, "Current password is incorrect");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(TBCurrentPassword, null);
            }
        }

        private void TBNewPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(TBNewPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(TBNewPassword, "You must fill new password");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(TBNewPassword, null);
            }
        }

        private void TBConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(TBConfirmPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(TBConfirmPassword, "You must fill confirm password");
            }else if(!TBNewPassword.Text.Equals(TBConfirmPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(TBConfirmPassword, "Confirm password is not match with new password");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(TBConfirmPassword, null);
            }
        }
    }
}

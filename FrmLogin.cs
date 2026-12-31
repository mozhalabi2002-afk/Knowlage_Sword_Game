using BussinessLayerGame;
using Knowlage_Sword_Game.clsGlobal;
using Knowlage_Sword_Game.Players;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Knowlage_Sword_Game
{
    public partial class FrmLogin: Form
    {
        bool IsLeft = false;

        public FrmLogin()
        {
            InitializeComponent();
        }

        public void FillLabalTime()
        {
            labDate.Text = DateTime.Now.ToString("dddd   dd/MMM/yyyy ");
            LabTime.Text = DateTime.Now.ToString("h:m tt");

        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {
            TBUserName.Focus();
            FillLabalTime();

            string UserName = "", Password = "";
            if (ClsUserGlobal.GetStoredCredentialByRegistry(ref UserName, ref Password))
            {
                TBUserName.Text = UserName;
                TBPassword.Text = Password;
                ChBRememberMe.Checked = true;

            }
            else
            {
                ChBRememberMe.Checked = false;

            }

        }

        private void BtnLogin_MouseEnter(object sender, EventArgs e)
        {
            if (IsUserNameOrPasswordEmpty())
            {
                ButtonChase();
            }
            

        }

        private void ButtonChase()
        {

            if (!IsLeft)
            {
                BtnLogin.Location = new Point(730, 327);
                IsLeft = true;

            }
            else
            {
                BtnLogin.Location = new Point(430, 327);
                IsLeft = false;

            }
        }

        private bool IsUserNameOrPasswordEmpty()
        {
            return string.IsNullOrEmpty(TBUserName.Text) || string.IsNullOrEmpty(TBPassword.Text);
        }

        private void LogUserNameAndPasswordInLogs(string UserName,string Password)
        {
            if (ChBRememberMe.Checked)
            {
                ClsUserGlobal.RememberUsernameAndaPasswordByRegistry(UserName.Trim(), Password.Trim());
            }
            else
            {
                ClsUserGlobal.RememberUsernameAndaPasswordByRegistry("", "");

            }
        }

        private void BtnLogin_Enter(object sender, EventArgs e)
        {
            if (IsUserNameOrPasswordEmpty())
            {

                ButtonChase();
                BtnLogin.Enabled = false;
            }
          

        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string UserName = TBUserName.Text;
            string Password = TBPassword.Text;

            ClsUser User = ClsUser.FindUserByUserNameAndPassword(UserName,(Password));
                
            


            if (User != null)
            {
                if (User.IsActive)
                {
                    LogUserNameAndPasswordInLogs(UserName, Password);
                    this.Hide();
                    ClsUserGlobal.UserGlobal = User;
                    LoginUser.AddNewUserLog($"Login user with id {User.UserID}");
                    FrmUserHome frm = new FrmUserHome();
                    FrmUserHome.CloseForm += () => { this.Show(); };
                    frm.Show();
                }
                else
                {
                    MessageBox.Show("this account is not active ", "Account isn't active", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }


            }
            else
            {
                ClsPlayers player = ClsPlayers.FindPlayerByPlayerNameAndPassword(UserName,(Password));
                if (player != null)
                {
                    if (player.IsActive)
                    {
                        LogUserNameAndPasswordInLogs(UserName, Password);

                        this.Hide();
                        ClsPlayerGlobal.InitializePlayer(UserName,Password);
                        FrmPlayerHome frm = new FrmPlayerHome();
                        FrmPlayerHome.CloseForm += () => { this.Show(); };
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("this account is not active ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("User Name or Password is wrong,try again");
                }

            }

        }

        private void BtnLogin_Leave(object sender, EventArgs e)
        {
            BtnLogin.Enabled = true;
        }

        private void LinkSign_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            FrmAddEditPlayer frm=new FrmAddEditPlayer();
            frm.VisableLevelAndIsActive(false);
            frm.FinshFromForm += () => { this.Show(); };
            frm.Show();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
  
    }
}

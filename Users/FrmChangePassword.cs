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
    public partial class FrmChangePassword: Form
    {
        public delegate void FinshFromFormDelegate();
        public  FinshFromFormDelegate FinshFromForm;

        int _UserID = 0;
        ClsUser User;

        public FrmChangePassword(int UserID)
        {
            InitializeComponent();
            _UserID = UserID;
            User = ClsUser.FindUserByUserID(UserID);
        }

        private void FrmChangePassword_Load(object sender, EventArgs e)
        {
            userCardDetails1.LoadInfo(_UserID);
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
            if(FinshFromForm != null)
            {
                FinshFromForm.Invoke();
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                return;
            }


            if (User.ChangePassword(TBNPassword.Text))
            {
                LoginUser.AddNewUserLog($"Change Password for user with {User.UserID}");
                MessageBox.Show("Change Password is successfully");
                return;

            }
            else
            {
                MessageBox.Show("Change password is fail");
            }
        }

        private void TBCurrentPassword_Validating(object sender, CancelEventArgs e)
        {
            TextBox Password = (TextBox)sender;

            if (string.IsNullOrEmpty(Password.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(Password, "You must enter password");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(Password, null);

            }

            if (ClsUtil.HashingPassword(Password.Text)!=User.Password)
            {
                e.Cancel = true;
               errorProvider1.SetError(Password,"Password is wrong, try again");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(Password, null);

            }


        }

        private void TBNPassword_Validating(object sender, CancelEventArgs e)
        {
            TextBox Password = (TextBox)sender;

            if (string.IsNullOrEmpty(Password.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(Password, "You must enter password");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(Password, null);

            }
        }

        private void TBConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            TextBox Password = (TextBox)sender;

            if (string.IsNullOrEmpty(Password.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(Password, "You must enter password");
            }
            else if (Password.Text != TBNPassword.Text)
            {
                e.Cancel = true;
                errorProvider1.SetError(Password, "there is error,two password are not match");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(Password, null);
            }
        }
   
    }
}

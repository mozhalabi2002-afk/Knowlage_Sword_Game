using BussinessLayerGame;
using DVLD.Classes;
using Knowlage_Sword_Game.clsGlobal;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Forms;

namespace Knowlage_Sword_Game
{
    public partial class FrmAddEditUser: Form
    {

        public delegate void FinshFromFounctionDelegate();
        public FinshFromFounctionDelegate FinshFromFounction;
        


        enum eMode { AddNew=1,Edit=2 }
        eMode _Mode=eMode.AddNew;
        ClsPerson _Person;
        ClsUser _User;


        public FrmAddEditUser()
        {
            InitializeComponent();
            _Mode= eMode.AddNew;
            _User = new ClsUser();
        }

        public FrmAddEditUser(int UserID)
        {
            InitializeComponent();
            _Mode = eMode.Edit;
            _User = ClsUser.FindUserByUserID(UserID);
            
        }

        public bool IsUserNameExit(string UserName)
        {
            DataTable UsersnameTable = ClsUser.GetAllUsersName();
            DataTable PlayersnameTable = ClsPlayers.GetAllPlayersName();

            foreach (DataRow row in UsersnameTable.Rows)
            {

                return !(row[0].ToString() == UserName);
                
            }

            foreach (DataRow row in PlayersnameTable.Rows)
            {
                return !(row[0].ToString() == UserName);


            }

            return true;
        }
      
        private void HandlePermissionForLoadInfo(int Permission)
        {

            if (Permission == -1)
            {
                RbYes.Checked = true;
                PanelSubPersomission.Enabled = false;

                return;
            }

            else
            {
                RbNo.Checked = true;
                PanelSubPersomission.Enabled = true;

            }

            if ((Permission & Convert.ToUInt16(CHBUsers.Tag)) == Convert.ToUInt16(CHBUsers.Tag))
            {
                CHBUsers.Checked = true;
            }

            if ((Permission & Convert.ToUInt16(CHBPlayers.Tag)) == Convert.ToUInt16(CHBPlayers.Tag))
            {
                CHBPlayers.Checked = true;
            }

            if ((Permission & Convert.ToUInt16(CHBReward.Tag)) == Convert.ToUInt16(CHBReward.Tag))
            {
                CHBReward.Checked = true;
            }

            if ((Permission & Convert.ToUInt16(CHBQuastions.Tag)) == Convert.ToUInt16(CHBQuastions.Tag))
            {
                CHBQuastions.Checked = true;
            }

            if ((Permission & Convert.ToUInt16(CHBLaw.Tag)) == Convert.ToUInt16(CHBLaw.Tag))
            {
                CHBLaw.Checked = true;
            }

            if ((Permission & Convert.ToUInt16(CHBUserLog.Tag)) == Convert.ToUInt16(CHBUserLog.Tag))
            {
                CHBUserLog.Checked = true;
            }
        }

        public void LoadInfo()
        {
            addPerson1.LoadInfo(_User.PersonID ?? -1);
            
            LabUserID.Text = _User.UserID.ToString();
            
            TBUserName.Text = _User.Username;
            
            TBPassword.Text=_User.Password;
          
            if (_User.IsActive)
                RbActive.Checked = true;
            else
                RbDisactive.Checked = true;

            HandlePermissionForLoadInfo(_User.Permission);

        }

        private void PasswordEnableStatue()
        {
            TBPassword.Enabled = ClsUserGlobal.UserGlobal.UserID == _User.UserID;
        }


        private void FrmAddEditUser_Load(object sender, EventArgs e)
        {
          
            addPerson1.FinshFromFillPerson += () => {
                tabControl1.SelectedTab = tabControl1.TabPages["UserDetails"];
            };

            if (_Mode == eMode.AddNew)
            {
                LabAddress.Text = "Add New"; 

            }

            else if (_Mode == eMode.Edit)
            {
                LabAddress.Text = "Edit";
                _Person = ClsUser.FindPerson(_User.PersonID ?? -1);
                PasswordEnableStatue(); 

                if (_Person == null)
                {

                    MessageBox.Show("User is not found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                LoadInfo();
               
            }

        }

        private int HandlePermission()
        {
            int Permission = 0;
            
            if(RbYes.Checked==true)
            {
                return -1;
            }

            if (CHBUsers.Checked == true)
                Permission += Convert.ToInt16(CHBUsers.Tag);

            if (CHBPlayers.Checked == true)
                Permission += Convert.ToInt16(CHBPlayers.Tag);

            if (CHBReward.Checked == true)
                Permission += Convert.ToInt16(CHBReward.Tag);

            if (CHBQuastions.Checked == true)
                Permission += Convert.ToInt16(CHBQuastions.Tag);

            if (CHBLaw.Checked == true)
                Permission += Convert.ToInt16(CHBLaw.Tag);
            
            if (CHBUserLog.Checked == true)
                Permission += Convert.ToInt16(CHBUserLog.Tag);

            return Permission;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _User.FillPerson(addPerson1.Person);
            _User.Username = TBUserName.Text;
            _User.Password = (TBPassword.Text);
            _User.Permission = HandlePermission();

            _User.IsActive = RbActive.Checked;

            if (_User.Save())
            {
                if (_Mode == eMode.AddNew)
                {
                    LoginUser.AddNewUserLog($"Add New user with id {_User.UserID}");
                }
                else
                {
                    LoginUser.AddNewUserLog($"Edit user with id {_User.UserID}");

                }

                MessageBox.Show("Save is successfully", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadInfo();
                _Mode=eMode.Edit;


            }
            else
            {
                MessageBox.Show("Save is fail", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabControl1.TabPages["PersonDetails"];
        }

        private void RBAllow_Click(object sender, EventArgs e)
        {
            PanelSubPersomission.Enabled = false;
        }

        private void RBReject_Click(object sender, EventArgs e)
        {
            PanelSubPersomission.Enabled = true;

        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            if (FinshFromFounction != null)
            {
                FinshFromFounction.Invoke();
            }
            this.Close();
        }

        private void TBUserName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(TBUserName.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(TBUserName, "You must fill username");
            }
            
            else if (!clsValidatoin.ValidateUserName(TBUserName.Text)&&(_User.Username!=TBUserName.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(TBUserName, "Chose anthor user name");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(TBUserName, null);
            }



        }

        private void TBPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(TBPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(TBPassword, "You must fill password");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(TBPassword, null);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (FinshFromFounction != null)
            {
                FinshFromFounction.Invoke();
            }
            this.Close();
        }

        private void addPerson1_Load(object sender, EventArgs e)
        {

        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BussinessLayerGame;
using Knowlage_Sword_Game.Properties;

namespace Knowlage_Sword_Game
{
    public partial class UserCardDetails: UserControl
    {

        public delegate void OpenNewFormDelegate();
        public OpenNewFormDelegate OpenNewForm;
        public delegate void CloseThisFormDelegate();
        public CloseThisFormDelegate CloseThisForm;

        int _UserID = -1;
        public UserCardDetails()
        {
            InitializeComponent();
        }

        public void LoadInfo(int UserID)
        {
            _UserID=UserID;
            ClsUser User = ClsUser.FindUserByUserID(_UserID);
            if (User == null)
            {
                MessageBox.Show("No User with ID = " + _UserID, "User Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            LabPersonID.Text = User.PersonID.ToString();
            LabFirstName.Text = User.FirstName.ToString();
            LabLastName.Text = User.LastName.ToString();
            LabGendor.Text = User.Gendor.ToString();
            LabCounrty.Text = ClsCountry.GetCountryByID(User.CountryID).CountryName;
            LabEmail.Text = User.Email;
            LabPhone.Text = User.Phone;

            LabUserID.Text = User.UserID.ToString();
            LabUserName.Text = User.Username;
            LabIsActive.Text = User.IsActive.ToString();
           
            if (string.IsNullOrEmpty(User.ImagePath))
            {
                if (User.Gendor == "Male")
                {
                    PBPerson.Image = Resources.Male_512;
                }
                else
                {
                    PBPerson.Image = Resources.Female_512;

                }

            }
            else
                PBPerson.Load(User.ImagePath);

        }




        private void LinkPerson_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (OpenNewForm != null) {  OpenNewForm(); }
            FrmAddEditUser frmAddEditUser = new FrmAddEditUser(_UserID);
            frmAddEditUser.FinshFromFounction += () => { if(CloseThisForm!=null)CloseThisForm.Invoke(); };
            frmAddEditUser.ShowDialog();
            LoadInfo(_UserID);
        }

    }
}

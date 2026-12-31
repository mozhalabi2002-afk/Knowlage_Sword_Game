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
    public partial class FrmAddEditPlayer: Form
    {
        public delegate void FinshFromFormDelegate();
        public FinshFromFormDelegate FinshFromForm;

        enum eMode { eAddNew=1,eUpdate=2}
        eMode _Mode;
        ClsPerson _Person;


        ClsPlayers Player;

        public FrmAddEditPlayer()
        {
            InitializeComponent();
            _Mode = eMode.eAddNew;
            Player=new ClsPlayers();
        }

        public FrmAddEditPlayer(int PlayerID)
        {
            InitializeComponent();
            _Mode = eMode.eUpdate;
            Player = ClsPlayers.FindPlayerByPlayerID(PlayerID);
      
        }

        public void VisableLevelAndIsActive(bool Visable)
        {
            panel1.Visible=Visible;
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            if (FinshFromForm != null)
            {
                FinshFromForm.Invoke();
            }

            this.Close();
        }

        private void LoadInfo()
        {
            addPerson1.LoadInfo(Player.PersonID ?? -1);

            LabPlayerID.Text = Player.PlayerID.ToString();
            TBUserName.Text = Player.PlayerName;
            TBPassword.Text = Player.Password;
            NUPLevel.Value = Player.Level;
            
            if (Player.IsActive)
                RBTrue.Checked = true;
            else 
                RBFalse.Checked = false;
        
        }

        private void FrmAddEditPlayer_Load(object sender, EventArgs e)
        {
            if (_Mode == eMode.eAddNew)
            {
                LabAddress.Text = "Add New Player ";
                addPerson1.FinshFromFillPerson += () =>
                {
                    _Person = addPerson1.Person;
                    tabControl1.SelectedTab = tabControl1.TabPages["tabPage2"];
                };
            }
            else
            {
                LabAddress.Text = "Update Player ";
                panelPassword.Visible = false;
                addPerson1.FinshFromFillPerson += () =>
                {
                    tabControl1.SelectedTab = tabControl1.TabPages["tabPage2"];
                };
                _Person = ClsPerson.FindPerson(Player.PersonID ?? -1);
                LoadInfo();
            }
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabControl1.TabPages["tabPage1"];

        }

        private void BtnSave_Click(object sender, EventArgs e)
        {


            Player.FillPerson(_Person);
            Player.PlayerName = TBUserName.Text;
            Player.Password = TBPassword.Text;
            Player.Level = Convert.ToInt32(NUPLevel.Value);
            Player.IsActive=RBTrue.Checked;


            if (Player.Save())
            {
                MessageBox.Show("Save is successfully");
                LabPlayerID.Text = Player.PlayerID.ToString();
                addPerson1.LoadInfo(Player.PersonID ?? -1);
                return;
            }
            else
            {
                MessageBox.Show("Save is fail");
                return;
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

        private void TBUserName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(TBUserName.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(TBUserName, "You must fill username");
            }
            else if (!clsValidatoin.ValidateUserName(TBUserName.Text)&&(Player.PlayerName!=TBUserName.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(TBUserName, "Chose anther User name");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(TBUserName, null);
            }

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (FinshFromForm != null)
            {
                FinshFromForm.Invoke();
            }

            this.Close();
        }
    }
}

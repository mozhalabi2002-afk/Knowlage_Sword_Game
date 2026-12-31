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

namespace Knowlage_Sword_Game.Players
{
    public partial class PlayerCardInfo: UserControl
    {
        int _PlayerID = -1;
        ClsPlayers Player=new ClsPlayers();


        public PlayerCardInfo()
        {
            InitializeComponent();
        }

        public void LoadInfo(int PlayerID)
        {
            _PlayerID = PlayerID;
            Player = ClsPlayers.FindPlayerByPlayerID(PlayerID);
            if (Player == null)
            {
                MessageBox.Show("No Player with ID = " + _PlayerID, "Player Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            LabPersonID.Text = Player.PersonID.ToString();
            LabFirstName.Text = Player.FirstName.ToString();
            LabLastName.Text = Player.LastName.ToString();
            LabGendor.Text = Player.Gendor.ToString();
            LabCounrty.Text = ClsCountry.GetCountryByID(Player.CountryID).CountryName;
            LabEmail.Text = Player.Email;
            LabPhone.Text = Player.Phone;

            LabPlayerID.Text = Player.PlayerID.ToString();
            LabPlayerName.Text = Player.PlayerName;
            LabLevel.Text = Player.Level.ToString();
            LabIsActive.Text = Player.IsActive.ToString();

            if (string.IsNullOrEmpty(Player.ImagePath))
            {
                if (Player.Gendor == "Male")
                {
                    PBPerson.Image = Resources.Male_512;
                }
                else
                {
                    PBPerson.Image = Resources.Female_512;

                }

            }
            else
                PBPerson.Load(Player.ImagePath);



        }

        private void LinkUser_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FrmAddEditPlayer frm=new FrmAddEditPlayer(_PlayerID);
            frm.ShowDialog();
            LoadInfo(_PlayerID);
            
        }
    }
}

using BussinessLayerGame;
using Knowlage_Sword_Game.clsGlobal;
using Knowlage_Sword_Game.Properties;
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
    public partial class FrmPlayerHome: Form
    {
       public delegate void CloseFormDelegate();
       public static CloseFormDelegate CloseForm;

        public FrmPlayerHome()
        {
            InitializeComponent();
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
            if (CloseForm != null)
            {
                CloseForm.Invoke();
            }
        }

        private void LoadPlayerInfo()
        {
            if (ClsPlayerGlobal.PlayerGlobal == null)
                return;

            ClsPlayerGlobal.RefershPlayer();

            LabUserName.Text = ClsPlayerGlobal.PlayerGlobal.PlayerName;
            LabLevel.Text = ClsPlayerGlobal.PlayerGlobal.Level.ToString();
            LabGrade.Text = ClsPlayerGlobal.PlayerGlobal.Grade.ToString();

            if (ClsPlayerGlobal.PlayerGlobal.ImagePath == null || string.IsNullOrEmpty(ClsPlayerGlobal.PlayerGlobal.ImagePath))
            {

                if (ClsPlayerGlobal.PlayerGlobal.Gendor == "Male")
                {
                    PBPlayer.Image = Resources.Male_512;
                }
                else
                {
                    PBPlayer.Image = Resources.Female_512;

                }

            }
            else
            {


                PBPlayer.Load(ClsPlayerGlobal.PlayerGlobal.ImagePath);
            }
       
        
        }

        private void LoadDate()
        {
            LabDate.Text = DateTime.Now.ToString("ddd dd/MMM/yyyy");
            LabTime.Text = DateTime.Now.ToString("h:mm tt");
        }

        private void FrmPlayerHome_Load(object sender, EventArgs e)
        {
            LoadPlayerInfo();
            LoadDate();

        }



        private void LinkEditPlayer_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
            FrmAddEditPlayer frm=new FrmAddEditPlayer(ClsPlayerGlobal.PlayerGlobal.PlayerID??-1);
            frm.VisableLevelAndIsActive(false);
            frm.FinshFromForm += () => { FrmPlayerHome frm1 = new FrmPlayerHome(); frm1.Show(); };
            frm.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FrmGame frm=new FrmGame(FrmGame.eModeGame.New);
            frm.Show();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {

            FrmGame frm = new FrmGame(FrmGame.eModeGame.Old);
            frm.Show();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FrmChangePassword frm = new FrmChangePassword(ClsPlayerGlobal.PlayerGlobal.PlayerID ?? -1);
            frm.Show();
        }
    }
}

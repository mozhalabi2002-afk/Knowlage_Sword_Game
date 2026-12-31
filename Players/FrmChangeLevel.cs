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
    public partial class FrmChangeLevel: Form
    {
        public delegate void FinshFromFormDelegate();
        public FinshFromFormDelegate FinshFromForm;


        int _PlayerID = -1;

        ClsPlayers player = new ClsPlayers();

        public FrmChangeLevel(int PlayerID)
        {
            InitializeComponent();
            _PlayerID = PlayerID;
            player = ClsPlayers.FindPlayerByPlayerID(PlayerID);
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
            if(FinshFromForm!= null)
            {
                FinshFromForm.Invoke();
            }
        } 

        private void FrmChangeLevel_Load(object sender, EventArgs e)
        {
            playerCardInfo1.LoadInfo(_PlayerID);
            NUDLevel.Value = player.Level;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (player.ChangePlayerLevel(Convert.ToInt32(NUDLevel.Value))){

                MessageBox.Show("Change Level Player is successfully ");
                return;
            }
            else
            {
                MessageBox.Show("Change Level Player is fail ");
                return;
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
            if (FinshFromForm != null)
            {
                FinshFromForm.Invoke();
            }
        }
    }
}

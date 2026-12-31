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
    public partial class FrmPlayerDetails: Form
    {
        public delegate void FinshFromFormDelegate();
        public static FinshFromFormDelegate FinshFromForm;

        int _PlayerID = -1;

        public FrmPlayerDetails(int PlayerID)
        {
            InitializeComponent();
            _PlayerID= PlayerID;
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
            if (FinshFromForm != null)
            {
                FinshFromForm.Invoke();
            }
        }

        private void FrmPlayerDetails_Load(object sender, EventArgs e)
        {
            playerCardInfo1.LoadInfo(_PlayerID);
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

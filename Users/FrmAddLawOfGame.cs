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

namespace Knowlage_Sword_Game.Users
{
    public partial class FrmAddLawOfGame: Form
    {

        public delegate void FinshFormDelegate();
        public FinshFormDelegate FinshForm;


        ClsLaw Law=new ClsLaw();

        public FrmAddLawOfGame()
        {
            InitializeComponent();
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
            if(FinshForm!= null)
            {
                FinshForm.Invoke();
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
            if (FinshForm != null)
            {
                FinshForm.Invoke();
            }
        }

        private void NUDClassB_ValueChanged(object sender, EventArgs e)
        {

        }

        private void NUDClassC_Validating(object sender, CancelEventArgs e)
        {
            if (NUDClassC.Value == 0)
            {
                return;
            }
            NUDClassB.Maximum = NUDClassC.Value - 1;
        }

        private void NUDClassD_Validating(object sender, CancelEventArgs e)
        {
            if (NUDClassD.Value == 0)
            {
                return;
            }
            NUDClassC.Maximum = NUDClassD.Value - 1;
        }

        private void NUDClassB_Validating(object sender, CancelEventArgs e)
        {
            NUDClassA.Maximum = NUDClassB.Value - 1;
            if (string.IsNullOrEmpty(NUDClassB.Value.ToString()) || NUDClassB.Value == 0)
            {
                e.Cancel = true;
                errorProvider1.SetError(NUDClassB, "You must enter ClassB value");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(NUDClassB, null);

            }

        }

        private void NUDClassA_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(NUDClassA.Value.ToString()) || NUDClassA.Value == 0)
            {
                e.Cancel = true;
                errorProvider1.SetError(NUDClassA, "You must enter ClassA value");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(NUDClassA, null);

            }
        }

        private void NUDReward_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(NUDReward.Value.ToString()) || NUDReward.Value == 0)
            {
                e.Cancel = true;
                errorProvider1.SetError(NUDReward, "You must enter Reward value");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(NUDReward, null);

            }
        }

        private void LoadNewestLaw()
        {
            Law = ClsLaw.GetLaw();
            if (Law != null)
            {
                NUDNumberOfRound.Value = Law.NumberOfRounds;
                NUDNumberOfQuastionForEachRound.Value = Law.NumberOfQuastionForEachRound;
                NUDTimeForEachQuastion.Value = Convert.ToDecimal(Law.TimeForEachQuastion);
                NUDReward.Value = Law.Reward;
                NUDClassB.Value = Law.ClassB;
                NUDClassA.Value = Law.ClassA;
                if (Law.ClassD == null)
                {
                    NUDClassD.Value = 0;
                }
                else
                {
                    NUDClassD.Value = Law.ClassD ?? 0;
                }
                if (Law.ClassC == null)
                {
                    NUDClassC.Value = 0;
                }
                else
                {
                    NUDClassC.Value = Law.ClassC ?? 0;
                }
            }
        }
        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                return;
            }

            Law.NumberOfRounds = Convert.ToInt32(NUDNumberOfRound.Value);
            Law.NumberOfQuastionForEachRound = Convert.ToInt32(NUDNumberOfQuastionForEachRound.Value);
            Law.TimeForEachQuastion = Convert.ToInt32(NUDTimeForEachQuastion.Value);
            Law.Reward = Convert.ToInt32(NUDReward.Value);
            Law.ClassB = Convert.ToInt32(NUDClassB.Value);
            Law.ClassA = Convert.ToInt32(NUDClassA.Value);
    
            if (NUDClassD.Value == 0)
            {
                Law.ClassD = null;
            }
            else
            {
                Law.ClassD = Convert.ToInt32(NUDClassD.Value);

            }
            if (NUDClassC.Value == 0)
            {
                Law.ClassC = null;
            }
            else
            {
                Law.ClassC = Convert.ToInt32(NUDClassC.Value);

            }

            if (Law.AddNewLaw())
            {
                LoginUser.AddNewUserLog($"Update Law and Law's name : {Law.SettingID}");
                MessageBox.Show("Update Law is successfully", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Update Law is fail", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }

        private void FrmAddLawOfGame_Load(object sender, EventArgs e)
        {
            LoadNewestLaw();
        }
    }
}

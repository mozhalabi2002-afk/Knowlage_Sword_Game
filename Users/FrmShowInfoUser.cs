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

namespace Knowlage_Sword_Game
{
    public partial class FrmShowInfoUser : Form
    {

        public delegate  void FinshFromFormDelegate();  
        public  static  FinshFromFormDelegate FinshFromForm;


        int _UserID = 0;



        public FrmShowInfoUser(int UserID)
        {
            InitializeComponent();
            _UserID= UserID;
        }


        private void FrmShowInfoUser_Load(object sender, EventArgs e)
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
    }
}

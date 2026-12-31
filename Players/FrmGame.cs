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
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static BussinessLayerGame.ClsGame;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Knowlage_Sword_Game.Players
{
    public partial class FrmGame: Form
    {
        ClsGame game;

        public enum eModeGame { Old=1,New=2}
        public eModeGame Mode = eModeGame.New;

        public FrmGame(eModeGame mode)
        {
            InitializeComponent();
            if (mode == eModeGame.Old)
            {
                game = ClsGame.ContinueGame();
                if (game == null)
                {
                    this.Close();
                }
            }
            else
            {
                game = new ClsGame(ClsGame.eGameLevel.Medium, ClsPlayerGlobal.PlayerGlobal.PlayerID ?? 0, eMode.SinglePlayer);
            }
           
            Mode = mode;
        }

        


         
        ClsQuastion CurrentQuestion = new ClsQuastion();
        int TimeerOfQuestion = 0;
        int Reward = 0;
        private List<Point> LocationList = new List<Point>();
        private int[] PreviousllyNumbers = { 0, 0, 0,0 };
        private int Counter=0;

        int Player1Reward = 0, Player2Reward = 0, Player3Reward = 0, Player4Reward = 0;

        private void HandleImage(PictureBox picture,ClsPlayers Player)
        {
            if (Player.ImagePath == null||string.IsNullOrEmpty(Player.ImagePath))
            {
                if (Player.Gendor == "Male")
                {
                    picture.Image = Resources.Male_512;
                }
                else
                {
                    picture.Image = Resources.Female_512;

                }

            }
            else
            {
                picture.Load(Player.ImagePath);


            }
        }

        private void FillLocation()
        {
            LocationList.Add(panelPlayer1.Location);
            LocationList.Add(panelPlayer2.Location);
            LocationList.Add(panelPlayer3.Location);
            LocationList.Add(panelPlayer4.Location);


        }

        private void ClearArray()
        {
            
            PreviousllyNumbers[0] = 0;
            PreviousllyNumbers[1] = 0;
            PreviousllyNumbers[2] = 0;
            PreviousllyNumbers[3] = 0;
            Counter = 0;
            
        }

        private int SearchNumber(int Number)
        {
            foreach(int i in PreviousllyNumbers)
            {
                if (Number == i) Number++;

            }
            return Number;
        }

        private Point PlayerLocation(int Number)
        {
            Number = SearchNumber(Number);
            PreviousllyNumbers[Counter]=Number;
            Counter++;

            switch (Number)
            {
                
                case 1:return LocationList[0]; 
                case 2: return LocationList[1];
                case 3: return LocationList[2];
                case 4: return LocationList[3];
                default: return panel2.Location;

            }


        }

        private void SortPlayers()
        {

            panelPlayer1.Location = PlayerLocation(game.Player1.Grade);
            panelPlayer2.Location = PlayerLocation(game.Player2.Grade);
            panelPlayer3.Location = PlayerLocation(game.Player3.Grade);
            panelPlayer4.Location = PlayerLocation(game.Player4.Grade);
            ClearArray();
        }

        private void HandleImages()
        {
            HandleImage(PBPlayer1, game.Player1.Player);
            HandleImage(PBPlayer2, game.Player2.Player);
            HandleImage(PBPlayer3, game.Player3.Player);
            HandleImage(PBPlayer4, game.Player4.Player);

        }

        private void SubscribeReward()
        {
            game.Player1.RefershReward += (int Reward) => { LabRewardPlayer1.Text = Reward.ToString(); };
            game.Player2.RefershReward += (int Reward) => { LabRewardPlayer2.Text = Reward.ToString(); };
            game.Player3.RefershReward += (int Reward) => { LabRewardPlayer3.Text = Reward.ToString(); };
            game.Player4.RefershReward += (int Reward) => { LabRewardPlayer4.Text = Reward.ToString(); };
        }

        private void UnSubscribeReward()
        {
            game.Player1.RefershReward = null;
            game.Player2.RefershReward = null;
            game.Player3.RefershReward = null;
            game.Player4.RefershReward = null;
        }

        private void SubsceribeGrade()
        {
            game.RefershGrade += SortPlayers;
        }

        private void UnSubscribeGrade()
        {
            game.RefershGrade = null;
        }

        private void FillPlayersInfo()
        {
            LabPlayer1Name.Text = game.Player1.Player.PlayerName;
            LabPlayer2Name.Text = game.Player2.Player.PlayerName;
            LabPlayer3Name.Text = game.Player3.Player. PlayerName;
            LabPlayer4Name.Text = game.Player4.Player.PlayerName;

            LabRewardPlayer1.Text = Player1Reward.ToString();
            LabRewardPlayer2.Text = Player2Reward.ToString();
            LabRewardPlayer3.Text = Player3Reward.ToString();
            LabRewardPlayer4.Text = Player4Reward.ToString();
            HandleImages();
        }

        private void FillPlayerReward()
        {
            LabRewardPlayer1.Text = game.Player1.TotalReward.ToString();
            LabRewardPlayer2.Text = game.Player2.TotalReward.ToString();
            LabRewardPlayer3.Text = game.Player3.TotalReward.ToString();
            LabRewardPlayer4.Text = game.Player4.TotalReward.ToString();
        }

        private void FrmGame_Load(object sender, EventArgs e)
        {


            FillLocation();
            timer1.Enabled=true;
            FillPlayersInfo();
            SubscribeReward();
            SubsceribeGrade();
            if (Mode == eModeGame.Old)
            {
                FillPlayerReward();
                SortPlayers();
            }
           
            ShowQuation();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private ClsQuastion.eOptions ConvertOption(Label lab)
        {
            string Result = "";

            if (lab == null)
                return (ClsQuastion.eOptions.Null);

            switch (lab.Tag.ToString())
            {
                case "A":return (ClsQuastion.eOptions.A); 
                case "B": return (ClsQuastion.eOptions.B);
                case "C":return (ClsQuastion.eOptions.C);
                case "D":return (ClsQuastion.eOptions.D);
                default: return (ClsQuastion.eOptions.Null);
            }


        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (TimeerOfQuestion <= 10)
            {
                LabTimer.ForeColor = Color.Red;
            }
            else
            {
                LabTimer.ForeColor = Color.Black;
            }

            TimeerOfQuestion--;
            LabTimer.Text=TimeerOfQuestion.ToString();
            if (TimeerOfQuestion == 0)
            {
                if (CurrentQuestion.QuastionType == 2)
                {
                    TBAnswer.Text = "0";
                    CheckAnswerForNumer(null);
                }
                else
                {
                    CheckAnswerForOption(null,ClsQuastion.eOptions.Null);
                }

                ShowQuation();
            }

        }
    
        private void LabOption_Click(object sender, EventArgs e)
        {
            CheckAnswerForOption((Label)sender,ConvertOption((Label)sender));
            ShowQuation();
            DisableScreen();

        }

        private void CheckAnswerForNumer(int? Answer)
        {

            game.CheckAnswerForNumer(Answer, TimeerOfQuestion);

        }

        private void CheckAnswerForOption(Label lab,ClsQuastion.eOptions Option)
        {

            game.CheckAnswerForOption(ConvertOption(lab), TimeerOfQuestion);
  ;

        }

        private bool IsTextBoxVaild()
        {

            if (string.IsNullOrEmpty(TBAnswer.Text))
            {
                return false;
            }
            else
            {
                return true;
            }


        }

        private void DisableScreen()
        {
            if (game.Locking)
            {
                panelOption.Enabled = false;
                panel2.Enabled = false;
                timer1.Enabled = false;
                TimeerOfQuestion = 0;
                LabTimer.Text = "00";
                MessageBox.Show("Game is locked because one of the players has reached the maximum reward", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
   
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            int Num = 1;
        }

        private void TBAnswer_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled=!char.IsDigit(e.KeyChar)&&!char.IsControl(e.KeyChar);
        }

        private void BtnPause_Click(object sender, EventArgs e)
        {
            UnSubscribeGrade();
            UnSubscribeReward();
            game.StopGame();
            this.Close();
        }

        private void BtnEnter_Click(object sender, EventArgs e)
        {
            if (!IsTextBoxVaild()|| CurrentQuestion.QuastionType == 1)
            {
                return;
            }

            CheckAnswerForNumer(Convert.ToInt32(TBAnswer.Text));
            TBAnswer.Clear();
            ShowQuation();
            DisableScreen();
        }

        private void FillOptions()
        {
            LabOptionA.Text = CurrentQuestion.OptionA;
            LabOptionB.Text = CurrentQuestion.OptionB;
            LabOptionC.Text = CurrentQuestion.OptionC;
            LabOptionD.Text = CurrentQuestion.OptionD;

        }

        private void ShowQuation()
        {
            LabRound.Text = (game.NumberOfRound + 1).ToString();
            LabQuestion.Text = (game.NumberOfQuestion + 1).ToString();
                
            CurrentQuestion = game.CurrentQuestion;

            LabQuastion.Text = CurrentQuestion.QuastionName;

            TimeerOfQuestion = game.Law.TimeForEachQuastion;
            LabTimer.Text=TimeerOfQuestion.ToString();

            if (CurrentQuestion.QuastionType == 2)
            {
                panelOption.Visible = false;
                panel2.Visible = true;
                this.AcceptButton = BtnEnter;
                TBAnswer.Focus();
            }
            else
            {
                panelOption.Visible = true;

                panel2.Visible = false;
                FillOptions();
            }
        }

    }
}

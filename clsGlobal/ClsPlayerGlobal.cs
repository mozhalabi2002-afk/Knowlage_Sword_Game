using BussinessLayerGame;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using static BussinessLayerGame.ClsGame;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Knowlage_Sword_Game.clsGlobal
{
    public class ClsPlayerGlobal
    {
        public static ClsPlayers PlayerGlobal;

        public static bool InitializePlayer(string UserName,string Password)
        {
            ClsPlayerGlobal.PlayerGlobal = ClsPlayers.FindPlayerByPlayerNameAndPassword(UserName, (Password));


            if (PlayerGlobal != null) {

                ClsPlayers.RefershPlayer += RefershPlayer;
                return true;
            }
            else return false;
        }

        public static void RefershPlayer()
        {
            ClsPlayerGlobal.PlayerGlobal = ClsPlayers.FindPlayerByPlayerID(PlayerGlobal.PlayerID??0);

        }


    }


}

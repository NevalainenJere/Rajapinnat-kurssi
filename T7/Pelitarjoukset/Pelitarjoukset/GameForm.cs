using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Pelitarjoukset
{
    public partial class GameForm : Form
    {
        public GameForm(Properties gameInfo, int gameId)
        {
            InitializeComponent();
            GameInfoRetrieve(gameInfo, gameId);

        }
        public void GameInfoRetrieve(Properties gameInfo, int gameId)
        {
            pictureBoxGame.ImageLocation = gameInfo.Thumb;

            label1.Text = gameInfo.External + " ('External') ";
            label2.Text = gameInfo.Cheapest + " ('Cheapest') ";
            label3.Text = gameInfo.CheapestDealID + " ('CheapestDealID') ";
            label4.Text = gameInfo.GameID + " ('GameID') ";
            label5.Text = gameInfo.SteamAppID + " ('SteamAppID') ";
            label6.Text = gameInfo.InternalName + " ('InternalName') ";



        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace Pelitarjoukset
{
    public partial class GameForm : Form
    {
        Deal[] gameLookupInfo;
        Deal gameLookupInfoSpecific;
        Properties gameInfo;
        int gameId;
        public GameForm(Properties gameInfo, int gameId)
        {
            InitializeComponent();
            GameInfoRetrieve(gameInfo, gameId);

        }
        public async void GameLookupRequest()
        {
            var endpoint = "https://www.cheapshark.com/api/1.0/games?id=" + gameId.ToString();
            var client = new HttpClient();
            var request = await client.GetAsync(endpoint);
            var response = await request.Content.ReadAsStringAsync();
            gameLookupInfo = JsonSerializer.Deserialize<Deal[]>(response);

            foreach (var deal in gameLookupInfo)
            {
                if (deal.dealID == gameInfo.CheapestDealID) ;
                {
                    gameLookupInfoSpecific = deal;
                }
            }

        }
        public void GameInfoRetrieve(Properties gameInfo, int gameId)
        {
            pictureBoxGame.ImageLocation = gameInfo.Thumb;

            label1.Text = gameInfo.External + " ('External') ";
            label2.Text = gameInfo.Cheapest + " ('Cheapest') ";
            label3.Text = gameInfo.CheapestDealID + " ('CheapestDealID') ";
            label4.Text = gameInfo.GameID + " ('GameID') ";
            label5.Text = gameInfo.SteamAppID + " ('SteamAppID') ";
            label6.Text = gameInfo.InternalName + " ('InternalName') " + gameLookupInfoSpecific.storeID;



        }
    }
}

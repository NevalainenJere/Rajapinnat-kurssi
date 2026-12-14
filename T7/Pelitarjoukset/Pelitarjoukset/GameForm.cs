using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;
using static System.Net.WebRequestMethods;

namespace Pelitarjoukset
{
    public partial class GameForm : Form
    {
        GameLookupInfo gameLookupInfo;
        Store[] storeLookupInfo;
        Deal gameLookupInfoSpecific;
        Properties gameInfo;
        //int gameId;
        string storeName;
        private static readonly HttpClient client = new();
        public GameForm(Properties gameInfo, int gameId)
        {
            InitializeComponent();

            client.DefaultRequestHeaders.UserAgent.ParseAdd("Pelitarjoukset/1.0");

            Load += async (_, _) =>
            {
                await GameLookupRequest(gameId);
                GameInfoRetrieve(gameInfo, gameId);
            };
        }

        public async Task GameLookupRequest(int gameId)
        {
            var endpoint = "https://www.cheapshark.com/api/1.0/games?id=" + gameId.ToString();
            var request = await client.GetAsync(endpoint);
            var response = await request.Content.ReadAsStringAsync();
            gameLookupInfo = JsonSerializer.Deserialize<GameLookupInfo>(response);

            await StoreLookupRequest(gameId);
        }

        public async Task StoreLookupRequest(int gameId)
        {
            var endpoint = "https://www.cheapshark.com/api/1.0/stores";
            var request = await client.GetAsync(endpoint);
            var response = await request.Content.ReadAsStringAsync();
            storeLookupInfo = JsonSerializer.Deserialize<Store[]>(response);


            foreach (var store in storeLookupInfo)
            {
                if (store.storeID == gameLookupInfo.deals[0].storeID)
                {
                    storeName = store.storeName;
                }
            }

        }
        public void GameInfoRetrieve(Properties gameInfo, int gameId)
        {
            pictureBoxGame.ImageLocation = gameInfo.Thumb;

            label1.Text = "Game name: " + gameInfo.External;
            label2.Text = "Cheapest price: " + gameInfo.Cheapest;
            label3.Text = "Store with cheapest price: " + storeName; ;
            label4.Text = "Game id: " + gameInfo.GameID;
            label5.Text = "SteamAppId: " + gameInfo.SteamAppID;
            //label6.Text = gameInfo.InternalName + " ('InternalName') " + gameLookupInfoSpecific.storeID;



        }
    }
}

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
        DealInfo dealLookupInfo;
        //int gameId;
        string storeName;
        string storeImageLocation;
        string cheapestPriceEver;
        string cheapestPriceEverDate;
        private static readonly HttpClient client = new();
        public GameForm(Properties gameInfo, int gameId)
        {
            InitializeComponent();
            LabelTextInitializer();

            client.DefaultRequestHeaders.UserAgent.ParseAdd("Pelitarjoukset/1.0");

            Load += async (_, _) =>
            {
                await GameLookupRequest(gameId);
                GameInfoRetrieve(gameInfo, gameId);
            };
        }

        public async Task GameLookupRequest(int gameId)
        {
            var endpoint = "https://www.cheapshark.com/api/1.0/games?id=" + gameId;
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
                    storeImageLocation = "https://www.cheapshark.com" + store.images.logo;
                }
            }
            await DealLookupRequest();
        }
        public async Task DealLookupRequest()
        {
            var endpoint = "https://www.cheapshark.com/api/1.0/deals?id=" + gameLookupInfo.deals[0].dealID;
            var request = await client.GetAsync(endpoint);
            var response = await request.Content.ReadAsStringAsync();
            dealLookupInfo = JsonSerializer.Deserialize<DealInfo>(response);

            cheapestPriceEver = dealLookupInfo.CheapestPrice.Price;
            cheapestPriceEverDate = dealLookupInfo.CheapestPrice.Date.ToString();
        }
        public void GameInfoRetrieve(Properties gameInfo, int gameId)
        {
            pictureBoxGame.ImageLocation = gameInfo.Thumb;

            label1.Text = "Game name: " + gameInfo.External;
            label2.Text = "Retail price: " + gameLookupInfo.deals[0].retailPrice;
            label3.Text = "Cheapest price: " + gameInfo.Cheapest;
            label4.Text = "Store with cheapest price: " + storeName;
            label5.Text = "Cheapest price ever: " + cheapestPriceEver;
            label6.Text = "Game ID: " + gameInfo.GameID;
        }
        public void LabelTextInitializer()
        {
            label1.Text = null;
            label2.Text = null;
            label3.Text = null;
            label4.Text = null;
            label5.Text = null;
            label6.Text = null;
        }
    }
}

using System.Collections.Immutable;
using System.ComponentModel;
using System.Text.Json;

namespace Pelitarjoukset
{
    public partial class MainMenu : Form
    {
        public MainMenu()
        {
            InitializeComponent();
        }

        private async void buttonSearch_Click(object sender, EventArgs e)
        {
            var endpoint = "https://www.cheapshark.com/api/1.0/games?title=" + textBoxSearch.Text.ToLower();
            using var client = new HttpClient();
            using var response = await client.GetAsync(endpoint);
            var json = await response.Content.ReadAsStringAsync();
            var gameInfo = JsonSerializer.Deserialize<GameInfo>(json);

            var gameInfoString = gameInfo?.ToString();

            //label1.Text = gameInfo.Property[0].SteamAppID;
            //label2.Text = gameInfo.Property[1].SteamAppID.ToString();
            label3.Text = gameInfo.Property[1].InternalName.ToString();
        }
    }
}
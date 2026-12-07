using System.Collections.Immutable;
using System.ComponentModel;
using System.Text.Json;

namespace Pelitarjoukset
{
    public partial class MainMenu : Form
    {
        private static readonly HttpClient client = new();
        public MainMenu()
        {
            InitializeComponent();
            client.DefaultRequestHeaders.UserAgent.ParseAdd("Pelitarjoukset/1.0");
        }

        private async void buttonSearch_Click(object sender, EventArgs e)
        {
            string search = textBoxSearch.Text.ToLower();

            var endpoint = new Uri("https://www.cheapshark.com/api/1.0/games?title=" + textBoxSearch.Text.ToLower());
            using var response = await client.GetAsync(endpoint);
            var json = await response.Content.ReadAsStringAsync();
            var gameInfo = JsonSerializer.Deserialize<Properties[]>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            var gameInfoString = gameInfo?.ToString();

            foreach (var property in gameInfo)
            {
                label1.Text += property.InternalName;
            }

            //label1.Text = gameInfo?[0].SteamAppID;

            //var search = textBoxSearch.Text.Trim();
            //var title = Uri.EscapeDataString(search);
            //var endpoint = new Uri(
            //    $"https://www.cheapshark.com/api/1.0/games?title={title}");

            //using var response = await client.GetAsync(endpoint);
            //var body = await response.Content.ReadAsStringAsync();

            //MessageBox.Show(
            //    $"Requested URL: {response.RequestMessage?.RequestUri}\n" +
            //    $"Status: {(int)response.StatusCode} {response.StatusCode}\n" +
            //    $"Response body: {body}");

            //if (!response.IsSuccessStatusCode)
            //    return;

            // Deserialize body only after confirming the request succeeded.

        }
    }
}
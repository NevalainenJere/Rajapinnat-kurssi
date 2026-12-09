using System.Collections.Immutable;
using System.ComponentModel;
using System.Net;
using System.Text.Json;

namespace Pelitarjoukset
{
    public partial class MainMenu : Form
    {
        private static readonly HttpClient client = new();
        Properties[] gameInfo;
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
            gameInfo = JsonSerializer.Deserialize<Properties[]>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            var gameInfoString = gameInfo?.ToString();

            UpdateGameList();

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
        private void UpdateGameList()
        {
            for (int i = 0; i < gameInfo.Count(); i++)
            {
                // create panel
                Panel panel;
                panel = new Panel();
                panel.Name = String.Format("PnlGame{0}", gameInfo[i].GameID);
                panel.BackColor = Color.White;
                panel.Size = new Size(125, 205);
                panel.Margin = new Padding(10);
                panel.Tag = gameInfo[i].GameID;
                // plus label for each panel
                Label label;
                label = new Label();
                label.Name = String.Format("LblGame{0}", gameInfo[i].InternalName);
                label.Text = gameInfo[i].External;
                label.Size = new Size(100, 100);
                label.Location = new Point(14, 12);

                flowLayoutPanel1.Controls.Add(panel);
                flowLayoutPanel1.Controls.Add(label);

                // create picturebox
                PictureBox picBox;
                picBox = new PictureBox();
                picBox.Name = String.Format("PbGameImage{0}", gameInfo[i].GameID);
                picBox.Size = new Size(100, 148);
                picBox.Location = new Point(12, 10);
                picBox.SizeMode = PictureBoxSizeMode.Zoom;

                picBox.ImageLocation = gameInfo[i].Thumb;
                panel.Controls.Add(picBox);

                picBox.Tag = gameInfo[i].GameID;
            }
        }
    }
}
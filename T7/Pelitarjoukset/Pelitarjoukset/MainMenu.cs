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
            AcceptButton = buttonSearch;

            // rajapinta ilmeisesti vaatii ns. request headerin? se luodaan tässä
            client.DefaultRequestHeaders.UserAgent.ParseAdd("Pelitarjoukset/1.0");
        }

        private async void buttonSearch_Click(object sender, EventArgs e)
        {
            string search = textBoxSearch.Text.ToLower();
            var endpoint = new Uri("https://www.cheapshark.com/api/1.0/games?title=" + textBoxSearch.Text.ToLower());
            using var request = await client.GetAsync(endpoint);
            var response = await request.Content.ReadAsStringAsync();
            gameInfo = JsonSerializer.Deserialize<Properties[]>(response, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            var gameInfoString = gameInfo?.ToString();

            UpdateGameList(); // alustaa ja luo pelien kuvia ja nimiä varten kokoelman paneeleja
        }
        private void UpdateGameList()
        {
            while (flowLayoutPanel1.Controls.Count > 0)
            {
                var oldControl = flowLayoutPanel1.Controls[0];
                flowLayoutPanel1.Controls.RemoveAt(0);
                oldControl.Dispose();
            }

            for (int i = 0; i < gameInfo.Count(); i++)
            {
                // luo paneeli
                Panel panel;
                panel = new Panel();
                panel.Name = String.Format("PnlGame{0}", gameInfo[i].GameID);
                panel.BackColor = Color.White;
                panel.Size = new Size(125, 205);
                panel.Margin = new Padding(10);
                panel.Tag = gameInfo[i].GameID;
                // plus label jokaiselle paneelille
                Label label;
                label = new Label();
                label.Name = String.Format("LblGame{0}", gameInfo[i].InternalName);
                label.Text = gameInfo[i].External;
                label.Size = new Size(100, 100);
                label.Location = new Point(14, 12);

                flowLayoutPanel1.Controls.Add(panel);
                flowLayoutPanel1.Controls.Add(label);

                // luo picturebox
                PictureBox picBox;
                picBox = new PictureBox();
                picBox.Name = String.Format("PbGameImage{0}", gameInfo[i].GameID);
                picBox.Size = new Size(100, 148);
                picBox.Location = new Point(12, 10);
                picBox.SizeMode = PictureBoxSizeMode.Zoom;

                picBox.Tag = gameInfo[i].GameID;

                picBox.Click += pictureBox_Click;

                picBox.ImageLocation = gameInfo[i].Thumb;
                panel.Controls.Add(picBox);
            }
        }
        private void pictureBox_Click(object sender, EventArgs e)
        {
            if (sender is PictureBox pictureBox && pictureBox.Tag is string gameIdString) // jos MOLEMMAT ehdot pitävät paikkansa
            {
                Properties? gameInfoSend = null; // yksittäinen properties, ei luettelo ([])
                int gameId = Convert.ToInt32(gameIdString);

                foreach (var game in gameInfo)
                {
                    if (game.GameID == gameIdString)
                    {
                        gameInfoSend = game;
                        break;
                    }
                }

                if (gameInfoSend is not null)
                {
                    GameForm gForm = new(gameInfoSend, gameId);
                    gForm.Show();
                }
            }
        }
    }
}
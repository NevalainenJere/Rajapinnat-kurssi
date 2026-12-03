namespace Pelitarjoukset
{
    public partial class MainMenu : Form
    {
        public MainMenu()
        {
            InitializeComponent();
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            var endpoint = "https://www.cheapshark.com/api/1.0/games?title=" + textBoxSearch.Text;
            
        }
    }
}

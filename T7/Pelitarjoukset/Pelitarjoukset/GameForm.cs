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
        public GameForm(Properties[] gameInfo, int gameId)
        {
            InitializeComponent();
            GameInfoRetrieve(gameId);

        }
        public void GameInfoRetrieve(int gameId)
        {
      
        }
    }
}

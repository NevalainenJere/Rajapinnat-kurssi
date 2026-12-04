using System;
using System.Collections.Generic;
using System.Text;

namespace Pelitarjoukset
{
        public class GameInfo
        {
            public Properties[] Property { get; set; }
        }

        public class Properties
        {
            public string? GameID { get; set; }
            public string? SteamAppID { get; set; }
            public string? Cheapest { get; set; }
            public string? CheapestDealID { get; set; }
            public string? External { get; set; }
            public string? InternalName { get; set; }
            public string? Thumb { get; set; }
        }
}

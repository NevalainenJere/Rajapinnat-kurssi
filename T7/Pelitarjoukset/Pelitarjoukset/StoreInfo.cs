using System;
using System.Collections.Generic;
using System.Text;

namespace Pelitarjoukset
{

    public class StoreInfo
    {
        public Store[] Store { get; set; }
    }

    public class Store
    {
        public string storeID { get; set; }
        public string storeName { get; set; }
        public int isActive { get; set; }
        public Images images { get; set; }
    }

    public class Images
    {
        public string banner { get; set; }
        public string logo { get; set; }
        public string icon { get; set; }
    }

}

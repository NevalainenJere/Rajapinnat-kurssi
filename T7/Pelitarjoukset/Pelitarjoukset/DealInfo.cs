using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Pelitarjoukset
{
    public class DealInfo
    {
        [JsonPropertyName("cheapestPrice")]
        public CheapestPrice? CheapestPrice { get; set; }
    }

    public class CheapestPrice
    {
        [JsonPropertyName("price")]
        public string? Price { get; set; }

        [JsonPropertyName("date")]
        public long Date { get; set; }
    }
}

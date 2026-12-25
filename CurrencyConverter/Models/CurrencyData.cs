using System.Collections.Generic;

namespace CurrencyConverter.Models
{
    public class CurrencyData
    {
        public string Date { get; set; }

        public string Base { get; set; }

        public Dictionary<string, decimal> Rates { get; set; }
    }
}

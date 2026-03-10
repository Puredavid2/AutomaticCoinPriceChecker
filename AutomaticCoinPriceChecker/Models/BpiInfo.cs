using System;

namespace AutomaticCoinPriceChecker.Models
{
    public class BpiInfo
    {
        public CurrencyInfo USD { get; set; }
        public CurrencyInfo EUR { get; set; }
    }
    public class CurrencyInfo
    {
        public string code { get; set; }
        public string rate { get; set; }
        public string description { get; set; }
        public decimal rate_float { get; set; }
    }
}

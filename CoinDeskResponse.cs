using System;
namespace AutomaticCoinPriceChecker.Models
{ 
	public class CoinDeskResponse
	{
		public CoinDeskResponse()
		{
			public TimeInfo time { get; set; }
			public BpiInfo bpi { get; set; }
		}
	}
}
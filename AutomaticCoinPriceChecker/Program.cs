using System;
using AutomaticCoinPriceChecker.Models;
using AutomaticCoinPriceChecker.Services;

Console.WriteLine("Bitcoin price from the web");

// let him live
BitcoinService bitcoinService = new BitcoinService();

CoinDeskResponse responseData = await bitcoinService.GetCurrentPriceAsync();

decimal currentPrice = responseData.bpi.EUR.rate_float;

Console.WriteLine("\n------------------------------------------------");  
Console.WriteLine($"The price now: {currentPrice} EUR.");
Console.WriteLine($"Actualised: {responseData.time.updated}");
Console.WriteLine("------------------------------------------------\n");

Console.WriteLine("Hit Enter to close...");
Console.ReadLine();
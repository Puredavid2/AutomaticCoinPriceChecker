using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using AutomaticCoinPriceChecker.Models; // Ezzel érjük el a tegnap megírt osztályaidat!

namespace AutomaticCoinPriceChecker.Services
{
    public class BitcoinService
    {
        // A "böngészőnk" a kódban, ami a weblapokat/API-kat hívja
        private readonly HttpClient _httpClient = new HttpClient();

        // Aszinkron függvény, mert időbe telik, amíg a szerver válaszol
        public async Task<CoinDeskResponse> GetCurrentPriceAsync()
        {
            string url = "";

            // Kiküldjük a kérést, és megvárjuk (await) a választ
            HttpResponseMessage response = await _httpClient.GetAsync(url);

            // Ha hiba van (pl. nincs net), itt megáll
            response.EnsureSuccessStatusCode();

            // Kiolvassuk a választ egy hosszú stringként
            string jsonString = await response.Content.ReadAsStringAsync();

            // A JSON szöveget átalakítjuk a te Models mappádban lévő C# osztályokká
            CoinDeskResponse data = JsonSerializer.Deserialize<CoinDeskResponse>(jsonString);

            return data;
        }
    }
}
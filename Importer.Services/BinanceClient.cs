using Importer.Core.Entities;
using Importer.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace Importer.Services;

public class BinanceClient : IExchangeClient
{
    private readonly IHttpClientFactory _httpClientFactory;
    private const string BaseApiUrl = "https://api.binance.com/api/v3/";

    public string Name => "Binance";

    public BinanceClient(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public Task<IEnumerable<Candle>> GetDailyCandlesAsync(string symbol)
    {
        return GetCandlesInternalAsync(symbol, "1d");
    }

    public Task<IEnumerable<Candle>> GetMonthlyCandlesAsync(string symbol)
    {
        return GetCandlesInternalAsync(symbol, "1M");
    }

    private async Task<IEnumerable<Candle>> GetCandlesInternalAsync(string symbol, string interval, int limit = 1000)
    {
        var client = _httpClientFactory.CreateClient();
        var requestUrl = $"{BaseApiUrl}klines?symbol={symbol.ToUpper()}&interval={interval}&limit={limit}";

        var response = await client.GetFromJsonAsync<object[][]>(requestUrl);

        if (response is null)
        {
            return Enumerable.Empty<Candle>();
        }

        var candles = response.Select(klineData =>
        {
            var timestampElement = (JsonElement)klineData[0];
            var openElement = (JsonElement)klineData[1];
            var highElement = (JsonElement)klineData[2];
            var lowElement = (JsonElement)klineData[3];
            var closeElement = (JsonElement)klineData[4];

            return new Candle
            {
                Symbol = symbol,
                Exchange = Name,
                Timestamp = DateTimeOffset.FromUnixTimeMilliseconds(timestampElement.GetInt64()).UtcDateTime,
                Open = decimal.Parse(openElement.GetString()!, CultureInfo.InvariantCulture),
                High = decimal.Parse(highElement.GetString()!, CultureInfo.InvariantCulture),
                Low = decimal.Parse(lowElement.GetString()!, CultureInfo.InvariantCulture),
                Close = decimal.Parse(closeElement.GetString()!, CultureInfo.InvariantCulture)
            };
        });

        foreach (var ca in candles)
        {
            Console.WriteLine($"{ca.Timestamp}: O={ca.Open}, H={ca.High}, L={ca.Low}, C={ca.Close}");
        }

        return candles;
    }
}
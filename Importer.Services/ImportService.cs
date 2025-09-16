using Hangfire;
using Importer.Core.Entities;
using Importer.Core.Interfaces;
using Importer.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace Importer.Services;

public class ImportService : IImportService
{
    private readonly IBackgroundJobClient _backgroundJobClient;
    private readonly ICandleRepository _candleRepository;
    private readonly IEnumerable<IExchangeClient> _exchangeClients;

    public ImportService(
        IBackgroundJobClient backgroundJobClient,
        ICandleRepository candleRepository,
        IEnumerable<IExchangeClient> exchangeClients)
    {
        _backgroundJobClient = backgroundJobClient;
        _candleRepository = candleRepository;
        _exchangeClients = exchangeClients;
    }

    public Task TriggerDailyImportAsync(string exchangeName, string symbol)
    {
        _backgroundJobClient.Enqueue<ImportService>(service =>
            service.PerformImportAsync(exchangeName, symbol, "Daily"));

        return Task.CompletedTask;
    }

    public Task TriggerMonthlyImportAsync(string exchangeName, string symbol)
    {
        _backgroundJobClient.Enqueue<ImportService>(service =>
            service.PerformImportAsync(exchangeName, symbol, "Monthly"));

        return Task.CompletedTask;
    }

    [DisplayName("Import candles for {0} [{2}] - {1}")]
    public async Task PerformImportAsync(string exchangeName, string symbol, string period)
    {
        var client = _exchangeClients.FirstOrDefault(c =>
            c.Name.Equals(exchangeName, StringComparison.OrdinalIgnoreCase));

        if (client is null)
        {
            throw new ArgumentException($"Client for exchange '{exchangeName}' not found.", nameof(exchangeName));
        }

        IEnumerable<Candle> candles;
        if (period == "Daily")
        {
            candles = await client.GetDailyCandlesAsync(symbol);
        }
        else
        {
            candles = await client.GetMonthlyCandlesAsync(symbol);
        }

        if (candles.Any())
        {
            await _candleRepository.SaveCandlesAsync(candles);
        }
    }
}
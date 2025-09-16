using Importer.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Importer.Core.Interfaces;

public interface IExchangeClient
{
    /// <summary>
    /// Уникальное имя биржи
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Получает дневные свечи.
    /// </summary>
    Task<IEnumerable<Candle>> GetDailyCandlesAsync(string symbol);

    /// <summary>
    /// Получает месячные свечи.
    /// </summary>
    Task<IEnumerable<Candle>> GetMonthlyCandlesAsync(string symbol);
}
using Importer.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Importer.Core.Interfaces
{
    public interface ICandleRepository
    {
        /// <summary>
        /// Сохраняет коллекцию свечей в хранилище.
        /// </summary>
        /// <param name="candles">Коллекция свечей для сохранения.</param>
        Task SaveCandlesAsync(IEnumerable<Candle> candles);
    }
}

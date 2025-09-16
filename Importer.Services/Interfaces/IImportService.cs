using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Importer.Services.Interfaces
{
    public interface IImportService
    {
        /// <summary>
        /// Запускает фоновую задачу для импорта дневных данных.
        /// </summary>
        /// <param name="exchangeName">Название биржи.</param>
        /// <param name="symbol">Символ инструмента.</param>
        Task TriggerDailyImportAsync(string exchangeName, string symbol);

        /// <summary>
        /// Запускает фоновую задачу для импорта месячных данных.
        /// </summary>
        /// <param name="exchangeName">Название биржи.</param>
        /// <param name="symbol">Символ инструмента.</param>
        Task TriggerMonthlyImportAsync(string exchangeName, string symbol);
    }
}

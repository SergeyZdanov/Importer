using Importer.Core.Entities;
using Importer.Core.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Importer.Db;

public class CandleRepository : ICandleRepository
{
    private readonly ImporterDbContext _context;

    public CandleRepository(ImporterDbContext context)
    {
        _context = context;
    }

    public async Task SaveCandlesAsync(IEnumerable<Candle> candles)
    {
        await _context.Candles.AddRangeAsync(candles);
        await _context.SaveChangesAsync();
    }
}
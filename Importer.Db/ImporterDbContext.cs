using Importer.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Importer.Db;

public class ImporterDbContext : DbContext
{
    public ImporterDbContext(DbContextOptions<ImporterDbContext> options) : base(options)
    {
    }

    public DbSet<Candle> Candles { get; set; }
}
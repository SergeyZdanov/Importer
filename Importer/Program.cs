using Hangfire;
using Hangfire.PostgreSql;
using Importer.Core.Interfaces;
using Importer.Db;
using Importer.Services;
using Importer.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ImporterDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<ICandleRepository, CandleRepository>();
builder.Services.AddScoped<IImportService, ImportService>();
builder.Services.AddScoped<IExchangeClient, BinanceClient>();
builder.Services.AddHttpClient();

builder.Services.AddHangfire(config => config
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UsePostgreSqlStorage(c => c.UseNpgsqlConnection(connectionString)));

builder.Services.AddHangfireServer();


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.UseHangfireDashboard();

app.MapControllers();

app.Run();
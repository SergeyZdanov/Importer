using Importer.Services;
using Microsoft.AspNetCore.Mvc;
using Importer.Services.Interfaces;

namespace Importer.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ImportController : ControllerBase
{
    private readonly IImportService _importService;

    public ImportController(IImportService importService)
    {
        _importService = importService;
    }

    [HttpPost("daily")]
    public async Task<IActionResult> EnqueueDailyImport(string exchange, string symbol)
    {
        await _importService.TriggerDailyImportAsync(exchange, symbol);
        return Accepted($"Job to import daily data for {symbol} from {exchange} has been enqueued.");
    }

    [HttpPost("monthly")]
    public async Task<IActionResult> EnqueueMonthlyImport(string exchange, string symbol)
    {
        await _importService.TriggerMonthlyImportAsync(exchange, symbol);
        return Accepted($"Job to import monthly data for {symbol} from {exchange} has been enqueued.");
    }
}
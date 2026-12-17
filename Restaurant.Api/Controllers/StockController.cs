using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using Restaurant.Api.Entities;

namespace Restaurant.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StockController : ControllerBase
{
    private readonly ISqlSugarClient _db;

    public StockController(ISqlSugarClient db)
    {
        _db = db;
    }

    // GET /api/stock — все остатки
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var stocks = await _db.Queryable<Stock>()
            .OrderBy(s => s.ExpiryDate)
            .ToListAsync();
        return Ok(stocks);
    }

    // GET /api/stock/expiring — партии с истекающим сроком (≤ 3 дней)
    [HttpGet("expiring")]
    public async Task<IActionResult> GetExpiring()
    {
        var threshold = DateTime.UtcNow.Date.AddDays(3);
        var stocks = await _db.Queryable<Stock>()
            .Where(s => s.ExpiryDate != null && s.ExpiryDate <= threshold)
            .OrderBy(s => s.ExpiryDate)
            .ToListAsync();
        return Ok(stocks);
    }

    // GET /api/stock/writeoffs — история списаний
    [HttpGet("writeoffs")]
    public async Task<IActionResult> GetWriteOffs()
    {
        var writeOffs = await _db.Queryable<WriteOff>()
            .OrderByDescending(w => w.Date)
            .ToListAsync();
        return Ok(writeOffs);
    }

    // POST /api/stock/writeoff — ручное списание
    [HttpPost("writeoff")]
    public async Task<IActionResult> ManualWriteOff([FromBody] WriteOff writeOff)
    {
        // Проверка: ингредиент существует
        var ingredient = await _db.Queryable<Ingredient>().InSingleAsync(writeOff.IngredientId);
        if (ingredient == null) return BadRequest("Ингредиент не найден");

        // Проверка: достаточно остатков
        var stocks = await _db.Queryable<Stock>()
            .Where(s => s.IngredientId == writeOff.IngredientId && s.Qty > 0)
            .OrderBy(s => s.ExpiryDate)
            .ToListAsync();

        var totalAvailable = stocks.Sum(s => s.Qty);
        if (totalAvailable < writeOff.Qty)
            return BadRequest($"Недостаточно остатков: доступно {totalAvailable}, нужно {writeOff.Qty}");

        // Списание с ближайших по сроку партий
        var remaining = writeOff.Qty;
        foreach (var s in stocks)
        {
            if (remaining <= 0) break;
            var take = Math.Min(s.Qty, remaining);
            s.Qty -= take;
            remaining -= take;
            await _db.Updateable(s).ExecuteCommandAsync();
        }

        // Запись в writeoffs
        writeOff.Date = DateTime.UtcNow.Date;
        var id = await _db.Insertable(writeOff).ExecuteReturnIdentityAsync();
        writeOff.Id = id;

        return Ok(writeOff);
    }
}
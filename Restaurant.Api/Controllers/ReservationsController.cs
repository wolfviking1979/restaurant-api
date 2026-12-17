using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using Restaurant.Api.Entities;

namespace Restaurant.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    private readonly ISqlSugarClient _db;

    public ReservationsController(ISqlSugarClient db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var list = await _db.Queryable<Reservation>().ToListAsync();
        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _db.Queryable<Reservation>().InSingleAsync(id);
        if (item == null) return NotFound();
        return Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Reservation reservation)
    {
        // Проверка: свободен ли столик на это время
        var conflict = await _db.Queryable<Reservation>()
            .Where(r => r.TableId == reservation.TableId
                        && r.Status != "cancelled"
                        && r.Datetime == reservation.Datetime)
            .AnyAsync();

        if (conflict)
            return Conflict("Столик уже забронирован на это время");

        reservation.Status = "new";
        var id = await _db.Insertable(reservation).ExecuteReturnIdentityAsync();
        reservation.Id = id;
        return CreatedAtAction(nameof(GetById), new { id }, reservation);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Reservation reservation)
    {
        reservation.Id = id;
        var ok = await _db.Updateable(reservation).ExecuteCommandAsync();
        return ok > 0 ? Ok(reservation) : NotFound();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Cancel(int id)
    {
        var reservation = await _db.Queryable<Reservation>().InSingleAsync(id);
        if (reservation == null) return NotFound();

        reservation.Status = "cancelled";
        await _db.Updateable(reservation).ExecuteCommandAsync();
        return NoContent();
    }
}
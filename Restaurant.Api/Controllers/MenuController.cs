using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using Restaurant.Api.Entities;

namespace Restaurant.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MenuController : ControllerBase
{
    private readonly ISqlSugarClient _db;

    public MenuController(ISqlSugarClient db)
    {
        _db = db;
    }

    // GET /api/menu — список всех блюд
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var items = await _db.Queryable<MenuItem>().ToListAsync();
        return Ok(items);
    }

    // GET /api/menu/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _db.Queryable<MenuItem>().InSingleAsync(id);
        if (item == null) return NotFound();
        return Ok(item);
    }

    // GET /api/menu/categories — список категорий
    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories()
    {
        var categories = await _db.Queryable<MenuCategory>().ToListAsync();
        return Ok(categories);
    }

    // POST /api/menu — создать блюдо
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] MenuItem item)
    {
        // Проверка: категория существует
        var categoryExists = await _db.Queryable<MenuCategory>()
            .Where(c => c.Id == item.CategoryId)
            .AnyAsync();
        if (!categoryExists)
            return BadRequest("Категория не найдена");

        var id = await _db.Insertable(item).ExecuteReturnIdentityAsync();
        item.Id = id;
        return CreatedAtAction(nameof(GetById), new { id }, item);
    }

    // PUT /api/menu/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] MenuItem item)
    {
        item.Id = id;
        var ok = await _db.Updateable(item).ExecuteCommandAsync();
        return ok > 0 ? Ok(item) : NotFound();
    }

    // DELETE /api/menu/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var ok = await _db.Deleteable<MenuItem>().Where(i => i.Id == id).ExecuteCommandAsync();
        return ok > 0 ? NoContent() : NotFound();
    }

    // PUT /api/menu/{id}/stop-list — добавить/убрать из стоп-листа
    [HttpPut("{id:int}/stop-list")]
    public async Task<IActionResult> ToggleStopList(int id)
    {
        var item = await _db.Queryable<MenuItem>().InSingleAsync(id);
        if (item == null) return NotFound();

        item.IsStopList = !item.IsStopList;
        await _db.Updateable(item).ExecuteCommandAsync();
        return Ok(item);
    }
}
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using Restaurant.Api.Entities;

namespace Restaurant.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly ISqlSugarClient _db;

    public OrdersController(ISqlSugarClient db)
    {
        _db = db;
    }

    // GET /api/orders
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var orders = await _db.Queryable<Order>()
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
        return Ok(orders);
    }

    // GET /api/orders/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var order = await _db.Queryable<Order>().InSingleAsync(id);
        if (order == null) return NotFound();

        var items = await _db.Queryable<OrderItem>()
            .Where(i => i.OrderId == id)
            .ToListAsync();

        return Ok(new { order, items });
    }

    // POST /api/orders
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Order order)
    {
        order.Status = "open";
        order.CreatedAt = DateTime.UtcNow;
        var id = await _db.Insertable(order).ExecuteReturnIdentityAsync();
        order.Id = id;

        // Кухонный тикет
        var ticket = new KitchenTicket { OrderId = id, Status = "accepted" };
        await _db.Insertable(ticket).ExecuteReturnIdentityAsync();

        return CreatedAtAction(nameof(GetById), new { id }, order);
    }

    // POST /api/orders/{id}/items
    [HttpPost("{id:int}/items")]
    public async Task<IActionResult> AddItem(int id, [FromBody] OrderItem item)
    {
        var order = await _db.Queryable<Order>().InSingleAsync(id);
        if (order == null) return NotFound("Заказ не найден");
        if (order.Status == "closed") return BadRequest("Заказ уже закрыт");

        // Проверка стоп-листа
        var menuItem = await _db.Queryable<MenuItem>().InSingleAsync(item.MenuItemId);
        if (menuItem == null) return BadRequest("Блюдо не найдено");
        if (menuItem.IsStopList) return BadRequest("Блюдо в стоп-листе");

        // Проверка остатков по техкартам
        var techCards = await _db.Queryable<TechCard>()
            .Where(t => t.ItemId == item.MenuItemId)
            .ToListAsync();

        foreach (var tc in techCards)
        {
            var need = tc.Qty * item.Qty;
            var stock = await _db.Queryable<Stock>()
                .Where(s => s.IngredientId == tc.IngredientId)
                .OrderBy(s => s.ExpiryDate)
                .FirstAsync();

            if (stock == null || stock.Qty < need)
                return BadRequest($"Недостаточно ингредиента id={tc.IngredientId} (нужно {need})");
        }

        item.OrderId = id;
        item.Price = menuItem.Price;
        var itemId = await _db.Insertable(item).ExecuteReturnIdentityAsync();
        item.Id = itemId;

        return Ok(item);
    }

    // POST /api/orders/{id}/close — закрытие заказа с автосписанием
    [HttpPost("{id:int}/close")]
    public async Task<IActionResult> Close(int id)
    {
        var order = await _db.Queryable<Order>().InSingleAsync(id);
        if (order == null) return NotFound("Заказ не найден");
        if (order.Status == "closed") return BadRequest("Заказ уже закрыт");

        var items = await _db.Queryable<OrderItem>()
            .Where(i => i.OrderId == id)
            .ToListAsync();

        if (items.Count == 0) return BadRequest("В заказе нет позиций");

        // Автосписание по техкартам
        foreach (var item in items)
        {
            var techCards = await _db.Queryable<TechCard>()
                .Where(t => t.ItemId == item.MenuItemId)
                .ToListAsync();

            foreach (var tc in techCards)
            {
                var writeQty = tc.Qty * item.Qty;

                // Списываем с ближайших по сроку партий
                var stocks = await _db.Queryable<Stock>()
                    .Where(s => s.IngredientId == tc.IngredientId && s.Qty > 0)
                    .OrderBy(s => s.ExpiryDate)
                    .ToListAsync();

                var remaining = writeQty;
                foreach (var s in stocks)
                {
                    if (remaining <= 0) break;
                    var take = Math.Min(s.Qty, remaining);
                    s.Qty -= take;
                    remaining -= take;
                    await _db.Updateable(s).ExecuteCommandAsync();
                }

                // Запись в writeoffs
                var writeOff = new WriteOff
                {
                    OrderId = id,
                    IngredientId = tc.IngredientId,
                    Qty = writeQty,
                    Reason = "продажа",
                    Date = DateTime.UtcNow.Date
                };
                await _db.Insertable(writeOff).ExecuteReturnIdentityAsync();
            }
        }

        // Итоговая сумма
        var total = items.Sum(i => i.Price * i.Qty);

        // Платёж
        var payment = new Payment
        {
            OrderId = id,
            Method = "card",
            Amount = total,
            FiscalReceiptNo = $"FN-{id:D6}"
        };
        await _db.Insertable(payment).ExecuteReturnIdentityAsync();

        // Закрываем заказ
        order.Status = "closed";
        order.ClosedAt = DateTime.UtcNow;
        await _db.Updateable(order).ExecuteCommandAsync();

        return Ok(new { order, total, itemsCount = items.Count });
    }
}
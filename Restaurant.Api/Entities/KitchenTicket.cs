using SqlSugar;

namespace Restaurant.Api.Entities;

[SugarTable("kitchen_tickets")]
public class KitchenTicket
{
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "id")]
    public int Id { get; set; }

    [SugarColumn(ColumnName = "order_id")]
    public int OrderId { get; set; }

    [SugarColumn(ColumnName = "status")]
    public string Status { get; set; } = "accepted";

    [SugarColumn(ColumnName = "sent_at")]
    public DateTime SentAt { get; set; } = DateTime.UtcNow;

    [SugarColumn(ColumnName = "ready_at", IsNullable = true)]
    public DateTime? ReadyAt { get; set; }
}
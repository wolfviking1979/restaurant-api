using SqlSugar;

namespace Restaurant.Api.Entities;

[SugarTable("orders")]
public class Order
{
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "id")]
    public int Id { get; set; }

    [SugarColumn(ColumnName = "reservation_id")]
    public int? ReservationId { get; set; }

    [SugarColumn(ColumnName = "table_id")]
    public int? TableId { get; set; }

    [SugarColumn(ColumnName = "channel")]
    public string Channel { get; set; } = "hall";

    [SugarColumn(ColumnName = "status")]
    public string Status { get; set; } = "open";

    [SugarColumn(ColumnName = "created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [SugarColumn(ColumnName = "closed_at", IsNullable = true)]
    public DateTime? ClosedAt { get; set; }
}
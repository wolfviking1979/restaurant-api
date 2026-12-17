using SqlSugar;

namespace Restaurant.Api.Entities;

[SugarTable("writeoffs")]
public class WriteOff
{
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "id")]
    public int Id { get; set; }

    [SugarColumn(ColumnName = "order_id", IsNullable = true)]
    public int? OrderId { get; set; }

    [SugarColumn(ColumnName = "ingredient_id")]
    public int IngredientId { get; set; }

    [SugarColumn(ColumnName = "qty")]
    public decimal Qty { get; set; }

    [SugarColumn(ColumnName = "reason")]
    public string Reason { get; set; } = "продажа";

    [SugarColumn(ColumnName = "date")]
    public DateTime Date { get; set; } = DateTime.UtcNow.Date;
}
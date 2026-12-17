using SqlSugar;

namespace Restaurant.Api.Entities;

[SugarTable("stock")]
public class Stock
{
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "id")]
    public int Id { get; set; }

    [SugarColumn(ColumnName = "ingredient_id")]
    public int IngredientId { get; set; }

    [SugarColumn(ColumnName = "qty")]
    public decimal Qty { get; set; }

    [SugarColumn(ColumnName = "unit")]
    public string Unit { get; set; } = "кг";

    [SugarColumn(ColumnName = "expiry_date", IsNullable = true)]
    public DateTime? ExpiryDate { get; set; }

    [SugarColumn(ColumnName = "batch", IsNullable = true)]
    public string? Batch { get; set; }
}
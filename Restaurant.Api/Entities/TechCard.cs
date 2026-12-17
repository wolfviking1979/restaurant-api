using SqlSugar;

namespace Restaurant.Api.Entities;

[SugarTable("tech_cards")]
public class TechCard
{
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "id")]
    public int Id { get; set; }

    [SugarColumn(ColumnName = "item_id")]
    public int ItemId { get; set; }

    [SugarColumn(ColumnName = "ingredient_id")]
    public int IngredientId { get; set; }

    [SugarColumn(ColumnName = "qty")]
    public decimal Qty { get; set; }
}
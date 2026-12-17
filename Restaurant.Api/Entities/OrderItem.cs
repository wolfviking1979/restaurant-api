using SqlSugar;

namespace Restaurant.Api.Entities;

[SugarTable("order_items")]
public class OrderItem
{
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "id")]
    public int Id { get; set; }

    [SugarColumn(ColumnName = "order_id")]
    public int OrderId { get; set; }

    [SugarColumn(ColumnName = "menu_item_id")]
    public int MenuItemId { get; set; }

    [SugarColumn(ColumnName = "qty")]
    public int Qty { get; set; }

    [SugarColumn(ColumnName = "price")]
    public decimal Price { get; set; }

    [SugarColumn(ColumnName = "modifiers", IsNullable = true)]
    public string? Modifiers { get; set; }

    [SugarColumn(ColumnName = "comment", IsNullable = true)]
    public string? Comment { get; set; }
}
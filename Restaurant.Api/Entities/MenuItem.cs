using SqlSugar;

namespace Restaurant.Api.Entities;

[SugarTable("menu_items")]
public class MenuItem
{
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "id")]
    public int Id { get; set; }

    [SugarColumn(ColumnName = "category_id")]
    public int CategoryId { get; set; }

    [SugarColumn(ColumnName = "name")]
    public string Name { get; set; } = "";

    [SugarColumn(ColumnName = "price")]
    public decimal Price { get; set; }

    [SugarColumn(ColumnName = "cost")]
    public decimal Cost { get; set; }

    [SugarColumn(ColumnName = "is_stop_list")]
    public bool IsStopList { get; set; }
}
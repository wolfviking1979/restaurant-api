using SqlSugar;

namespace Restaurant.Api.Entities;

[SugarTable("menu_categories")]
public class MenuCategory
{
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "id")]
    public int Id { get; set; }

    [SugarColumn(ColumnName = "name")]
    public string Name { get; set; } = "";
}
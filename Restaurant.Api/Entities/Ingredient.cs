using SqlSugar;

namespace Restaurant.Api.Entities;

[SugarTable("ingredients")]
public class Ingredient
{
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "id")]
    public int Id { get; set; }

    [SugarColumn(ColumnName = "name")]
    public string Name { get; set; } = "";

    [SugarColumn(ColumnName = "unit")]
    public string Unit { get; set; } = "кг";
}
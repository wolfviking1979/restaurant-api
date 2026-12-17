using SqlSugar;

namespace Restaurant.Api.Entities;

[SugarTable("tables")]
public class Table
{
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "id")]
    public int Id { get; set; }
    
    [SugarColumn(ColumnName = "number")]
    public int Number { get; set; }
    [SugarColumn(ColumnName = "seats")]
    public int Seats { get; set; }
    [SugarColumn(ColumnName = "zone")]
    public string? Zone { get; set; }
    [SugarColumn(ColumnName = "status")]
    public string Status { get; set; } = "free";
}
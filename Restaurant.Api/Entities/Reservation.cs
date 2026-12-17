using SqlSugar;

namespace Restaurant.Api.Entities;

[SugarTable("reservations")]
public class Reservation
{
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "id")]
    public int Id { get; set; }

    [SugarColumn(ColumnName = "table_id")]
    public int TableId { get; set; }

    [SugarColumn(ColumnName = "guest_name")]
    public string GuestName { get; set; } = "";

    [SugarColumn(ColumnName = "phone")]
    public string? Phone { get; set; }

    [SugarColumn(ColumnName = "datetime")]
    public DateTime Datetime { get; set; }

    [SugarColumn(ColumnName = "guests_count")]
    public int GuestsCount { get; set; }

    [SugarColumn(ColumnName = "deposit")]
    public decimal Deposit { get; set; }

    [SugarColumn(ColumnName = "status")]
    public string Status { get; set; } = "new";
}
using SqlSugar;

namespace Restaurant.Api.Entities;

[SugarTable("payments")]
public class Payment
{
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "id")]
    public int Id { get; set; }

    [SugarColumn(ColumnName = "order_id")]
    public int OrderId { get; set; }

    [SugarColumn(ColumnName = "method")]
    public string Method { get; set; } = "cash";

    [SugarColumn(ColumnName = "amount")]
    public decimal Amount { get; set; }

    [SugarColumn(ColumnName = "fiscal_receipt_no", IsNullable = true)]
    public string? FiscalReceiptNo { get; set; }
}
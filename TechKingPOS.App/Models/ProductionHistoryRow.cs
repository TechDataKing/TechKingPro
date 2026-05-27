
public class ProductionHistoryRow
{
    public string BatchNo { get; set; }
    public string Product { get; set; }

    public decimal PlannedQty { get; set; }
    public decimal ActualQty { get; set; }

    public DateTime OrderDate { get; set; }
    public string Status { get; set; }
}

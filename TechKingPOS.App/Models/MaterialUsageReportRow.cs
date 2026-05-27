public class MaterialUsageReportRow
{
    public string Material { get; set; }
    public string Unit { get; set; }

    public decimal PlannedQty { get; set; }
    public decimal ActualQty { get; set; }

    public decimal Variance => PlannedQty - ActualQty;

    public decimal VariancePercent =>
        PlannedQty == 0 ? 0 : (Variance / PlannedQty) * 100;
}


public class WastageRow
{
    public string Material { get; set; }
    public string Unit { get; set; }

    public decimal TotalPlanned { get; set; }
    public decimal TotalActual { get; set; }

    public decimal TotalVariance => TotalPlanned - TotalActual;

    public decimal VariancePercent =>
        TotalPlanned == 0 ? 0 : (TotalVariance / TotalPlanned) * 100;

    public string Status =>
        VariancePercent > 10 ? "HIGH" : "OK";
}

public class CostPerProductRow
{
    public string Product { get; set; }
    public decimal TotalProduced { get; set; }
    public decimal TotalMaterialCost { get; set; }

    public decimal CostPerUnit =>
        TotalProduced == 0 ? 0 : TotalMaterialCost / TotalProduced;
}

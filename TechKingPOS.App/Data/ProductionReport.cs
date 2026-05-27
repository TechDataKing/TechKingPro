using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using TechKingPOS.App.Models;
using TechKingPOS.App.Services;
using TechKingPOS.App.Security;

namespace TechKingPOS.App.Data
{
    public static class ProductionReport
    {
public static List<MaterialUsageReportRow> GetMaterialUsage(DateTime? from, DateTime? to, string product)
{
    var list = new List<MaterialUsageReportRow>();

    using var conn = DbService.GetConnection();
    conn.Open();

    using var cmd = conn.CreateCommand();

    cmd.CommandText = @"
SELECT 
    i.Material,
    i.Unit,
    i.PlannedQty,
    i.ActualQty
FROM ProductionOrderItems i
INNER JOIN ProductionOrders o ON o.Id = i.ProductionOrderId
WHERE (@from IS NULL OR o.OrderDate >= @from)
AND (@to IS NULL OR o.OrderDate <= @to)
AND (@product IS NULL OR o.ProductName = @product);
";

    cmd.Parameters.AddWithValue("@from", (object?)from ?? DBNull.Value);
    cmd.Parameters.AddWithValue("@to", (object?)to ?? DBNull.Value);
    cmd.Parameters.AddWithValue("@product", string.IsNullOrEmpty(product) ? DBNull.Value : product);

    using var reader = cmd.ExecuteReader();

    while (reader.Read())
    {
        list.Add(new MaterialUsageReportRow
        {
            Material = reader["Material"].ToString(),
            Unit = reader["Unit"].ToString(),
            PlannedQty = Convert.ToDecimal(reader["PlannedQty"]),
            ActualQty = Convert.ToDecimal(reader["ActualQty"])
        });
    }

    return list;
}
public static List<ProductionHistoryRow> GetProductionHistory()
{
    var list = new List<ProductionHistoryRow>();

    using var conn = DbService.GetConnection();
    conn.Open();

    using var cmd = conn.CreateCommand();

    cmd.CommandText = @"
SELECT 
    o.OrderNo,
    o.ProductName,
    o.PlannedQty,
    o.ActualQty,
    o.OrderDate,
    o.Status
FROM ProductionOrders o
ORDER BY o.Id DESC;
";

    using var reader = cmd.ExecuteReader();

    while (reader.Read())
    {
        list.Add(new ProductionHistoryRow
        {
            BatchNo = reader["OrderNo"].ToString(),
            Product = reader["ProductName"].ToString(),
            PlannedQty = Convert.ToDecimal(reader["PlannedQty"]),
            ActualQty = Convert.ToDecimal(reader["ActualQty"]),
            OrderDate = Convert.ToDateTime(reader["OrderDate"]),
            Status = reader["Status"].ToString()
        });
    }

    return list;
}
public static List<CostPerProductRow> GetCostPerProduct()
{
    var list = new List<CostPerProductRow>();

    using var conn = DbService.GetConnection();
    conn.Open();

    using var cmd = conn.CreateCommand();

    cmd.CommandText = @"
SELECT 
    o.ProductName,
    i.ActualQty,
    i.Cost,
    (i.ActualQty * i.Cost) AS LineCost
FROM ProductionOrderItems i
INNER JOIN ProductionOrders o ON o.Id = i.ProductionOrderId;
";

    using var reader = cmd.ExecuteReader();

    while (reader.Read())
    {
        list.Add(new CostPerProductRow
        {
            Product = reader["ProductName"].ToString(),
            TotalProduced = Convert.ToDecimal(reader["ActualQty"]),
            TotalMaterialCost = Convert.ToDecimal(reader["LineCost"])
        });
    }

    return list;
}
public static List<WastageRow> GetWastage()
{
    var list = new List<WastageRow>();

    using var conn = DbService.GetConnection();
    conn.Open();

    using var cmd = conn.CreateCommand();

    cmd.CommandText = @"
SELECT 
    Material,
    Unit,
    SUM(PlannedQty) AS Planned,
    SUM(ActualQty) AS Actual
FROM ProductionOrderItems
GROUP BY Material, Unit;
";

    using var reader = cmd.ExecuteReader();

    while (reader.Read())
    {
        list.Add(new WastageRow
        {
            Material = reader["Material"].ToString(),
            Unit = reader["Unit"].ToString(),
            TotalPlanned = Convert.ToDecimal(reader["Planned"]),
            TotalActual = Convert.ToDecimal(reader["Actual"])
        });
    }

    return list;
}

    }
}
using System;
using Microsoft.Data.SqlClient;
using System.Collections.ObjectModel;
using TechKingPOS.App.Data;
using TechKingPOS.App.Models;
using TechKingPOS.App.Security;

namespace TechKingPOS.App.Services
{
    public static class BatchService
    {

    public static string GenerateBatchNumber()
    {
        using var conn = DbService.GetConnection();
        conn.Open();

        string prefix = $"BAT-{DateTime.Today:yyyyMMdd}-";

        using var cmd = conn.CreateCommand();

        cmd.CommandText = @"
SELECT ISNULL(MAX(CAST(RIGHT(BatchNo, 4) AS INT)), 0)
FROM ProductionBatches
WHERE BatchNo LIKE @prefix + '%';
";

        cmd.Parameters.AddWithValue("@prefix", prefix);

        int lastNumber = Convert.ToInt32(cmd.ExecuteScalar());

        return prefix + (lastNumber + 1).ToString("D4");
    }

    public static int CreateParentBatch(
        string orderNo,
        string batchNo,
        decimal plannedQty,
        string unit
        )
    {
        using var conn = DbService.GetConnection();
        conn.Open();

        using var cmd = conn.CreateCommand();

        cmd.CommandText = @"
INSERT INTO ProductionBatches
(OrderNo, BatchNo, BatchDate, PlannedQty, Unit, Status, CreatedAt, CreatedBy)
OUTPUT INSERTED.Id
VALUES
(@OrderNo, @BatchNo, @BatchDate, @PlannedQty, @Unit, 'Planned', GETDATE(), @CreatedBy);
";

        cmd.Parameters.AddWithValue("@OrderNo", orderNo);
        cmd.Parameters.AddWithValue("@BatchNo", batchNo);
        cmd.Parameters.AddWithValue("@BatchDate", DateTime.Today);
        cmd.Parameters.AddWithValue("@PlannedQty", plannedQty);
        cmd.Parameters.AddWithValue("@Unit", unit);
        cmd.Parameters.AddWithValue("@CreatedBy", SessionContext.CurrentUserName);

        return (int)cmd.ExecuteScalar();
    }
public static void SaveBatchMaterials(int batchId, List<BOMItem> materials)
{
    using var conn = DbService.GetConnection();
    conn.Open();

    foreach (var item in materials)
    {
        using var cmd = conn.CreateCommand();

        cmd.CommandText = @"
INSERT INTO ProductionOrderItems
(
    ProductionOrderId,
    ItemId,
    Material,
    Unit,
    PlannedQty,
    ActualQty,
    Tolerance,
    MinQty,
    MaxQty,
    Cost
)
VALUES
(
    @batchId,
    @itemId,
    @material,
    @unit,
    @plannedQty,
    0,
    @tolerance,
    @min,
    @max,
    @cost
);
";

        cmd.Parameters.AddWithValue("@batchId", batchId);
        cmd.Parameters.AddWithValue("@itemId",item.ItemId);
        cmd.Parameters.AddWithValue("@material", item.Material);
        cmd.Parameters.AddWithValue("@unit", item.Unit);
        cmd.Parameters.AddWithValue("@plannedQty", item.Qty ?? 0);
        cmd.Parameters.AddWithValue("@tolerance", item.Tolerance ?? 0);
        cmd.Parameters.AddWithValue("@min", item.Min ?? 0);
        cmd.Parameters.AddWithValue("@max", item.Max ?? 0);
        cmd.Parameters.AddWithValue("@cost", item.Cost ?? 0);

        cmd.ExecuteNonQuery();
    }
}
public static void SaveActualMaterials(int batchId, ObservableCollection<ActualMaterialRow> rows)
{
    using var conn = DbService.GetConnection();
    conn.Open();

    foreach (var r in rows)
    {
        using var cmd = conn.CreateCommand();

        cmd.CommandText = @"
UPDATE ProductionOrderItems
SET ActualQty = @actualQty
WHERE ProductionOrderId = @batchId
AND Material = @material;
";

        cmd.Parameters.AddWithValue("@batchId", batchId);
        cmd.Parameters.AddWithValue("@material", r.Material);
        cmd.Parameters.AddWithValue("@actualQty", r.Qty);

        cmd.ExecuteNonQuery();
    }
}
public static void UpdateBatchStatus(int batchId, string status)
{
    using var conn = DbService.GetConnection();
    conn.Open();

    using var cmd = conn.CreateCommand();

    cmd.CommandText = @"
UPDATE ProductionBatches
SET Status = @status
WHERE Id = @id;
";

    cmd.Parameters.AddWithValue("@id", batchId);
    cmd.Parameters.AddWithValue("@status", status);

    cmd.ExecuteNonQuery();
}
public static void SaveProductionOrder(
    string orderNo,
    DateTime orderDate,
    int bomId,
    string productName,
    decimal plannedQty,
    decimal actualQty,
    string unit,
    string warehouse,
    string status,
    string remarks)
{
    using var conn = DbService.GetConnection();

    conn.Open();

    using var cmd = conn.CreateCommand();

    cmd.CommandText = @"
INSERT INTO ProductionOrders
(
    BranchId,
    OrderNo,
    OrderDate,
    BOMId,
    ProductName,
    PlannedQty,
    ActualQty,
    Unit,
    Warehouse,
    Status,
    Remarks,
    CreatedBy,
    CreatedAt
)
VALUES
(
    @BranchId,
    @OrderNo,
    @OrderDate,
    @BOMId,
    @ProductName,
    @PlannedQty,
    @ActualQty,
    @Unit,
    @Warehouse,
    @Status,
    @Remarks,
    @CreatedBy,
    GETDATE()
)";
    
    cmd.Parameters.AddWithValue("@BranchId", SessionContext.EffectiveBranchId);

    cmd.Parameters.AddWithValue("@OrderNo", orderNo);

    cmd.Parameters.AddWithValue("@OrderDate", orderDate);

    cmd.Parameters.AddWithValue("@BOMId", bomId);

    cmd.Parameters.AddWithValue("@ProductName", productName);

    cmd.Parameters.AddWithValue("@PlannedQty", plannedQty);

    cmd.Parameters.AddWithValue("@ActualQty", actualQty);

    cmd.Parameters.AddWithValue("@Unit", unit);

    cmd.Parameters.AddWithValue("@Warehouse", warehouse);

    cmd.Parameters.AddWithValue("@Status", status);

    cmd.Parameters.AddWithValue("@Remarks", remarks);

    cmd.Parameters.AddWithValue(
        "@CreatedBy",
        SessionContext.CurrentUserName);

    cmd.ExecuteNonQuery();
}
public static ProductionOrderModel? GetProductionOrder(string orderNo)
{
    using var conn = DbService.GetConnection();

    conn.Open();

    using var cmd = conn.CreateCommand();

    cmd.CommandText = @"
SELECT TOP 1 *
FROM ProductionOrders
WHERE OrderNo = @OrderNo";

    cmd.Parameters.AddWithValue("@OrderNo", orderNo);

    using var reader = cmd.ExecuteReader();

    if (!reader.Read())
        return null;

    return new ProductionOrderModel
    {
        Id = Convert.ToInt32(reader["Id"]),
        OrderNo = reader["OrderNo"].ToString() ?? "",
        ProductName = reader["ProductName"].ToString() ?? "",
        PlannedQty = Convert.ToDecimal(reader["PlannedQty"]),
        ActualQty = Convert.ToDecimal(reader["ActualQty"]),
        Unit = reader["Unit"].ToString() ?? "",
        Warehouse = reader["Warehouse"].ToString() ?? "",
        Status = reader["Status"].ToString() ?? "",
        Remarks = reader["Remarks"].ToString() ?? "",
        BOMId = Convert.ToInt32(reader["BOMId"]),
        OrderDate = Convert.ToDateTime(reader["OrderDate"])
    };
}
public static List<ProductionOrderLookup> SearchOrders(string text)
{
    var list = new List<ProductionOrderLookup>();

    using var conn = DbService.GetConnection();

    conn.Open();

    using var cmd = conn.CreateCommand();

    cmd.CommandText = @"
SELECT TOP 20
    Id,
    OrderNo,
    ProductName,
    Status
FROM ProductionOrders
WHERE OrderNo LIKE @text
ORDER BY Id DESC";

    cmd.Parameters.AddWithValue(
        "@text",
        "%" + text + "%");

    using var reader = cmd.ExecuteReader();

    while (reader.Read())
    {
        list.Add(new ProductionOrderLookup
        {
            Id = Convert.ToInt32(reader["Id"]),
            OrderNo = reader["OrderNo"].ToString() ?? "",
            ProductName = reader["ProductName"].ToString() ?? "",
            Status = reader["Status"].ToString() ?? ""
        });
    }

    return list;
}
public static ObservableCollection<ActualMaterialRow>
    GetActualMaterials(int productionOrderId)
{
    var list =
        new ObservableCollection<ActualMaterialRow>();

    using var conn = DbService.GetConnection();

    conn.Open();

    using var cmd = conn.CreateCommand();

    cmd.CommandText = @"
SELECT
    Material,
    Unit,
    ActualQty,
    Cost
FROM ProductionOrderItems
WHERE ProductionOrderId = @id";

    cmd.Parameters.AddWithValue(
        "@id",
        productionOrderId);

    using var reader = cmd.ExecuteReader();

    while (reader.Read())
    {
        list.Add(new ActualMaterialRow
        {
            Material =
                reader["Material"].ToString() ?? "",

            Unit =
                reader["Unit"].ToString() ?? "",

            Qty =
                Convert.ToDecimal(reader["ActualQty"]),

            Cost =
                Convert.ToDecimal(reader["Cost"])
        });
    }

    return list;
}
public static BatchInfoModel? GetBatchInfo(
    string orderNo)
{
    using var conn = DbService.GetConnection();

    conn.Open();

    using var cmd = conn.CreateCommand();

    cmd.CommandText = @"
SELECT TOP 1 *
FROM ProductionBatches
WHERE OrderNo = @OrderNo
ORDER BY Id DESC";

    cmd.Parameters.AddWithValue(
        "@OrderNo",
        orderNo);

    using var reader = cmd.ExecuteReader();

    if (!reader.Read())
        return null;

    return new BatchInfoModel
    {
        Id =
            Convert.ToInt32(reader["Id"]),

        BatchNo =
            reader["BatchNo"].ToString() ?? "",

        BatchDate =
            Convert.ToDateTime(reader["BatchDate"]),

        PlannedQty =
            Convert.ToDecimal(reader["PlannedQty"]),

        Unit =
            reader["Unit"].ToString() ?? "",

        Status =
            reader["Status"].ToString() ?? ""
    };
}
}
    }

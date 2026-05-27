using System.Collections.Generic;
using Microsoft.Data.SqlClient;

using TechKingPOS.App.Models;
using TechKingPOS.App.Services;
using TechKingPOS.App.Security;
using TechKingPOS.App.Data;
using TechKingPOS.App.Infrastructure;

namespace TechKingPOS.App.Data
{      
public static class FinishedProductRepository
{
    public static int Save(FinishedProductModel model)
    {
        using var conn = DbService.GetConnection();
        conn.Open();

        using var tx = conn.BeginTransaction();

        try
        {
            int id;

            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;

                cmd.CommandText = @"
INSERT INTO FinishedProducts
(
    BranchId,
    ProductName,
    BatchNo,
    TotalQty,
    Unit,
    TotalCost,
    CostPerUnit,
    RetailPrice,
    WholesalePrice,
    IsSplit,
    CreatedBy,
    CreatedAt
)
VALUES
(
    @branchId,
    @name,
    @batch,
    @qty,
    @unit,
    @cost,
    @cpu,
    @retail,
    @wholesale,
    @split,
    @createdBy,
    @createdAt
);

SELECT CAST(SCOPE_IDENTITY() AS INT);
";

                cmd.Parameters.AddWithValue("@branchId", SessionContext.EffectiveBranchId);
                cmd.Parameters.AddWithValue("@name", model.ProductName);
                cmd.Parameters.AddWithValue("@batch", model.BatchNo);
                cmd.Parameters.AddWithValue("@qty", model.TotalQty);
                cmd.Parameters.AddWithValue("@unit", model.Unit);
                cmd.Parameters.AddWithValue("@cost", model.TotalCost);
                cmd.Parameters.AddWithValue("@cpu", model.CostPerUnit);
                cmd.Parameters.AddWithValue("@retail", model.RetailPrice);
                cmd.Parameters.AddWithValue("@wholesale",  model.WholesalePrice ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@split", model.IsSplit);
                cmd.Parameters.AddWithValue("@createdBy", model.CreatedBy);
                cmd.Parameters.AddWithValue("@createdAt", DateTime.Now);

                id = Convert.ToInt32(cmd.ExecuteScalar());
            }

            // ================= SPLIT ITEMS =================
            foreach (var row in model.SplitItems)
            {
                using var cmd = conn.CreateCommand();
                cmd.Transaction = tx;

                cmd.CommandText = @"
INSERT INTO FinishedProductSplits
(
    FinishedProductId,
    SplitName,
    Qty,
    Unit,
    CostPerUnit,
    RetailPrice,
    WholesalePrice
)
VALUES
(
    @id,
    @name,
    @qty,
    @unit,
    @cpu,
    @retail,
    @wholesale
);
";

                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@name", row.SplitName ?? "");
                cmd.Parameters.AddWithValue("@qty", row.Qty);
                cmd.Parameters.AddWithValue("@unit", row.Unit ?? "");
                cmd.Parameters.AddWithValue("@cpu", row.CostPerUnit);
                cmd.Parameters.AddWithValue("@retail", row.RetailPrice);
                cmd.Parameters.AddWithValue("@wholesale",   row.WholesalePrice ?? (object)DBNull.Value);

                cmd.ExecuteNonQuery();
            }

            tx.Commit();
            return id;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }
    
        public static List<FinishedProductModel> GetAll()
        {
            var list = new List<FinishedProductModel>();

            using var con = DbService.GetConnection();

            con.Open();

            string sql = @"
SELECT
    *
FROM FinishedProducts
WHERE BranchId = @BranchId
ORDER BY ProductName";

            using var cmd = new SqlCommand(sql, con);

            cmd.Parameters.AddWithValue(
                "@BranchId",
                SessionContext.EffectiveBranchId
            );

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new FinishedProductModel
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    BranchId = reader.GetInt32(reader.GetOrdinal("BranchId")),

                    ProductName = reader["ProductName"].ToString(),
                    BatchNo = reader["BatchNo"].ToString(),

                    TotalQty = reader.GetDecimal(reader.GetOrdinal("TotalQty")),
                    Unit = reader["Unit"].ToString(),

                    TotalCost = reader.GetDecimal(reader.GetOrdinal("TotalCost")),
                    CostPerUnit = reader.GetDecimal(reader.GetOrdinal("CostPerUnit")),

                    RetailPrice = reader.GetDecimal(reader.GetOrdinal("RetailPrice")),

                    WholesalePrice =
                        reader["WholesalePrice"] == DBNull.Value
                        ? null
                        : reader.GetDecimal(reader.GetOrdinal("WholesalePrice")),

                    IsSplit = (bool)reader["IsSplit"],

                    CreatedBy = reader["CreatedBy"].ToString(),
                    CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
                });
            }

            return list;
        }
    
}
}
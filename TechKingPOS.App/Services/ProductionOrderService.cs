using System;
using Microsoft.Data.SqlClient;
using TechKingPOS.App.Data;
using TechKingPOS.App.Security;

namespace TechKingPOS.App.Services
{
    public static class ProductionOrderService
    {
        public static string GenerateOrderNumber()
        {
            using var conn = DbService.GetConnection();

            conn.Open();

            using var cmd = conn.CreateCommand();

            cmd.CommandText = @"
SELECT COUNT(*)
FROM ProductionOrders
WHERE YEAR(CreatedAt) = @year
AND BranchId = @branchId;
";

            cmd.Parameters.AddWithValue(
                "@year",
                DateTime.Now.Year);

            cmd.Parameters.AddWithValue(
                "@branchId",
                SessionContext.EffectiveBranchId);

            int next =
                Convert.ToInt32(cmd.ExecuteScalar()) + 1;

            return
                $"PO-{DateTime.Now.Year}-{next:D5}";
        }
    }
}
using Microsoft.Data.SqlClient;
using TechKingPOS.App.Models;
using TechKingPOS.App.Security;

namespace TechKingPOS.App.Data
{
    public static class BOMRepository
    {
        public static int Save(BOMModel bom)
        {
            using var conn = DbService.GetConnection();

            conn.Open();

            using var tx = conn.BeginTransaction();

            try
            {
                int bomId;

                // ================= HEADER =================
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tx;

                    cmd.CommandText = @"
INSERT INTO BOMs
(
    BranchId,
    ProductName,
    Description,
    OutputUnit,
    OutputQuantity,
    Version,
    EffectiveDate,
    Status,
    Notes,
    AttachmentPath,
    TotalCost,
    CreatedBy,
    CreatedAt
)
VALUES
(
    @branchId,
    @product,
    @description,
    @unit,
    @outputQty,
    @version,
    @effectiveDate,
    @status,
    @notes,
    @attachment,
    @totalCost,
    @createdBy,
    @createdAt
);

SELECT CAST(SCOPE_IDENTITY() AS INT);
";

                    cmd.Parameters.AddWithValue("@branchId", SessionContext.EffectiveBranchId);
                    cmd.Parameters.AddWithValue("@product", bom.ProductName);
                    cmd.Parameters.AddWithValue("@description",
                        string.IsNullOrWhiteSpace(bom.Description)
                            ? DBNull.Value
                            : bom.Description);

                    cmd.Parameters.AddWithValue("@unit", bom.OutputUnit);
                    cmd.Parameters.AddWithValue("@outputQty", bom.OutputQuantity);

                    cmd.Parameters.AddWithValue("@version", bom.Version);
                    cmd.Parameters.AddWithValue("@effectiveDate", bom.EffectiveDate);

                    cmd.Parameters.AddWithValue("@status", bom.Status);

                    cmd.Parameters.AddWithValue("@notes",
                        string.IsNullOrWhiteSpace(bom.Notes)
                            ? DBNull.Value
                            : bom.Notes);

                    cmd.Parameters.AddWithValue("@attachment",
                        string.IsNullOrWhiteSpace(bom.AttachmentPath)
                            ? DBNull.Value
                            : bom.AttachmentPath);

                    cmd.Parameters.AddWithValue("@totalCost", bom.TotalCost);

                    cmd.Parameters.AddWithValue("@createdBy",
                        SessionContext.CurrentUserName);

                    cmd.Parameters.AddWithValue("@createdAt",
                        DateTime.Now);

                    bomId = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // ================= ITEMS =================
                foreach (var item in bom.Materials)
                {
                    using var cmd = conn.CreateCommand();

                    cmd.Transaction = tx;

                    cmd.CommandText = @"
INSERT INTO BOMItems
(
    BOMId,
    ItemId,
    Material,
    Unit,
    Qty,
    Tolerance,
    ToleranceUnit,
    MinQty,
    MaxQty,
    Cost
)
VALUES
(
    @bomId,
    @itemId,
    @material,
    @unit,
    @qty,
    @tolerance,
    @toleranceUnit,
    @min,
    @max,
    @cost
)
";

                    cmd.Parameters.AddWithValue("@bomId", bomId);

                    cmd.Parameters.AddWithValue("@itemId",
                        item.ItemId);

                    cmd.Parameters.AddWithValue("@material",
                        item.Material);

                    cmd.Parameters.AddWithValue("@unit",
                        item.Unit);

                    cmd.Parameters.AddWithValue("@qty",
                        item.Qty ?? 0);

                    cmd.Parameters.AddWithValue("@tolerance",
                        item.Tolerance ?? (object)DBNull.Value);

                    cmd.Parameters.AddWithValue("@toleranceUnit",
                        string.IsNullOrWhiteSpace(item.ToleranceUnit)
                            ? DBNull.Value
                            : item.ToleranceUnit);

                    cmd.Parameters.AddWithValue("@min",
                        item.Min ?? (object)DBNull.Value);

                    cmd.Parameters.AddWithValue("@max",
                        item.Max ?? (object)DBNull.Value);

                    cmd.Parameters.AddWithValue("@cost",
                        item.Cost ?? 0);

                    cmd.ExecuteNonQuery();
                }

                tx.Commit();
                return bomId;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

public static List<BOMLookup> Search(string text)
{
    var list = new List<BOMLookup>();

    using var conn = DbService.GetConnection();
    conn.Open();

    using var cmd = conn.CreateCommand();

    cmd.CommandText = @"
        SELECT Id, ProductName
        FROM BOMs
        WHERE BranchId = @branchId
        AND ProductName LIKE @q
        ORDER BY ProductName;
    ";

    cmd.Parameters.AddWithValue(
        "@branchId",
        SessionContext.EffectiveBranchId);

    cmd.Parameters.AddWithValue(
        "@q",
        $"%{text}%");

    using var reader = cmd.ExecuteReader();

    while (reader.Read())
    {
        list.Add(new BOMLookup
        {
            Id = reader.GetInt32(0),
            ProductName = reader.GetString(1)
        });
    }

    return list;
}
public static BOMModel? GetById(int id)
{
    using var conn = DbService.GetConnection();

    conn.Open();

    BOMModel? bom = null;

    // ================= HEADER =================
    using (var cmd = conn.CreateCommand())
    {
        cmd.CommandText = @"
SELECT
    Id,
    ProductName,
    Description,
    OutputUnit,
    OutputQuantity,
    Version,
    EffectiveDate,
    Status,
    Notes,
    AttachmentPath,
    TotalCost
FROM BOMs
WHERE Id = @id
AND BranchId = @branchId;
";

        cmd.Parameters.AddWithValue("@id", id);

        cmd.Parameters.AddWithValue(
            "@branchId",
            SessionContext.EffectiveBranchId);

        using var reader = cmd.ExecuteReader();

        if (!reader.Read())
            return null;

        bom = new BOMModel
        {
            Id = reader.GetInt32(0),

            ProductName = reader.GetString(1),

            Description = reader.IsDBNull(2)
                ? ""
                : reader.GetString(2),

            OutputUnit = reader.GetString(3),

            OutputQuantity = reader.GetDecimal(4),

            Version = reader.GetString(5),

            EffectiveDate = reader.GetDateTime(6),

            Status = reader.GetString(7),

            Notes = reader.IsDBNull(8)
                ? ""
                : reader.GetString(8),

            AttachmentPath = reader.IsDBNull(9)
                ? ""
                : reader.GetString(9),

            TotalCost = reader.GetDecimal(10),

            Materials = new List<BOMItem>()
        };
    }

    // ================= ITEMS =================
    using (var cmd = conn.CreateCommand())
    {
        cmd.CommandText = @"
SELECT
    ItemId,
    Material,
    Unit,
    Qty,
    Tolerance,
    ToleranceUnit,
    MinQty,
    MaxQty,
    Cost
FROM BOMItems
WHERE BOMId = @bomId;
";

        cmd.Parameters.AddWithValue(
            "@bomId",
            bom.Id);

        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            bom.Materials.Add(new BOMItem
            {
                ItemId = reader.IsDBNull(0)
                    ? 0
                    : reader.GetInt32(0),

                Material = reader.GetString(1),

                Unit = reader.GetString(2),

                Qty = reader.IsDBNull(3)
                    ? 0
                    : reader.GetDecimal(3),

                Tolerance = reader.IsDBNull(4)
                    ? 0
                    : Convert.ToDecimal(reader.GetValue(4)),

                ToleranceUnit = reader.IsDBNull(5)
                    ? ""
                    : reader.GetString(5),

                Min = reader.IsDBNull(6)
                    ? 0
                    : Convert.ToDecimal(reader.GetValue(6)),

                Max = reader.IsDBNull(7)
                    ? 0
                    : Convert.ToDecimal(reader.GetValue(7)),

                Cost = reader.IsDBNull(8)
                    ? 0
                    : reader.GetDecimal(8)
            });
        }
    }

    return bom;
} 
public static void Update(BOMModel bom)
{
    using var conn = DbService.GetConnection();

    conn.Open();

    using var tx = conn.BeginTransaction();

    try
    {
        // ================= UPDATE HEADER =================
        using (var cmd = conn.CreateCommand())
        {
            cmd.Transaction = tx;

            cmd.CommandText = @"
UPDATE BOMs
SET
    ProductName = @product,
    Description = @description,
    OutputUnit = @unit,
    OutputQuantity = @outputQty,
    Version = @version,
    EffectiveDate = @effectiveDate,
    Status = @status,
    Notes = @notes,
    AttachmentPath = @attachment,
    TotalCost = @totalCost
WHERE Id = @id
AND BranchId = @branchId;
";

            cmd.Parameters.AddWithValue("@id", bom.Id);

            cmd.Parameters.AddWithValue(
                "@branchId",
                SessionContext.EffectiveBranchId);

            cmd.Parameters.AddWithValue(
                "@product",
                bom.ProductName);

            cmd.Parameters.AddWithValue(
                "@description",
                string.IsNullOrWhiteSpace(bom.Description)
                    ? DBNull.Value
                    : bom.Description);

            cmd.Parameters.AddWithValue(
                "@unit",
                bom.OutputUnit);

            cmd.Parameters.AddWithValue(
                "@outputQty",
                bom.OutputQuantity);

            cmd.Parameters.AddWithValue(
                "@version",
                bom.Version);

            cmd.Parameters.AddWithValue(
                "@effectiveDate",
                bom.EffectiveDate);

            cmd.Parameters.AddWithValue(
                "@status",
                bom.Status);

            cmd.Parameters.AddWithValue(
                "@notes",
                string.IsNullOrWhiteSpace(bom.Notes)
                    ? DBNull.Value
                    : bom.Notes);

            cmd.Parameters.AddWithValue(
                "@attachment",
                string.IsNullOrWhiteSpace(bom.AttachmentPath)
                    ? DBNull.Value
                    : bom.AttachmentPath);

            cmd.Parameters.AddWithValue(
                "@totalCost",
                bom.TotalCost);

            cmd.ExecuteNonQuery();
        }

        // ================= DELETE OLD ITEMS =================
        using (var cmd = conn.CreateCommand())
        {
            cmd.Transaction = tx;

            cmd.CommandText = @"
DELETE FROM BOMItems
WHERE BOMId = @bomId;
";

            cmd.Parameters.AddWithValue(
                "@bomId",
                bom.Id);

            cmd.ExecuteNonQuery();
        }

        // ================= INSERT NEW ITEMS =================
        foreach (var item in bom.Materials)
        {
            using var cmd = conn.CreateCommand();

            cmd.Transaction = tx;

            cmd.CommandText = @"
INSERT INTO BOMItems
(
    BOMId,
    ItemId,
    Material,
    Unit,
    Qty,
    Tolerance,
    ToleranceUnit,
    MinQty,
    MaxQty,
    Cost
)
VALUES
(
    @bomId,
    @itemId,
    @material,
    @unit,
    @qty,
    @tolerance,
    @toleranceUnit,
    @min,
    @max,
    @cost
)
";

            cmd.Parameters.AddWithValue(
                "@bomId",
                bom.Id);

            cmd.Parameters.AddWithValue(
                "@itemId",
                item.ItemId);

            cmd.Parameters.AddWithValue(
                "@material",
                item.Material);

            cmd.Parameters.AddWithValue(
                "@unit",
                item.Unit);

            cmd.Parameters.AddWithValue(
                "@qty",
                item.Qty ?? 0);

            cmd.Parameters.AddWithValue(
                "@tolerance",
                item.Tolerance ?? (object)DBNull.Value);

            cmd.Parameters.AddWithValue(
                "@toleranceUnit",
                string.IsNullOrWhiteSpace(item.ToleranceUnit)
                    ? DBNull.Value
                    : item.ToleranceUnit);

            cmd.Parameters.AddWithValue(
                "@min",
                item.Min ?? (object)DBNull.Value);

            cmd.Parameters.AddWithValue(
                "@max",
                item.Max ?? (object)DBNull.Value);

            cmd.Parameters.AddWithValue(
                "@cost",
                item.Cost ?? 0);

            cmd.ExecuteNonQuery();
        }

        tx.Commit();
    }
    catch
    {
        tx.Rollback();
        throw;
    }
}
public static void DeleteItem(int bomId, int itemId)
{
    using var conn = DbService.GetConnection();
    conn.Open();

    using var cmd = conn.CreateCommand();

    cmd.CommandText = @"
        DELETE FROM BOMItems
        WHERE BOMId = @bomId
        AND ItemId = @itemId;
    ";

    cmd.Parameters.AddWithValue("@bomId", bomId);
    cmd.Parameters.AddWithValue("@itemId", itemId);

    cmd.ExecuteNonQuery();
}
public static void SaveAttachments(int bomId, List<BOMAttachment> files)
{
    using var conn = DbService.GetConnection();
    conn.Open();

    using var tx = conn.BeginTransaction();

    try
    {
        foreach (var file in files)
        {
            using var cmd = conn.CreateCommand();
            cmd.Transaction = tx;

            cmd.CommandText = @"
INSERT INTO BOMAttachments
(BOMId, FileName, FileType, FileData)
VALUES
(@bomId, @name, @type, @data);
";

            cmd.Parameters.AddWithValue("@bomId", bomId);
            cmd.Parameters.AddWithValue("@name", file.FileName);
            cmd.Parameters.AddWithValue("@type", file.FileType);
            cmd.Parameters.AddWithValue("@data", file.FileData);

            cmd.ExecuteNonQuery();
        }

        tx.Commit();
    }
    catch
    {
        tx.Rollback();
        throw;
    }
}
public static List<BOMAttachment> GetAttachments(int bomId)
{
    var list = new List<BOMAttachment>();

    using var conn = DbService.GetConnection();
    conn.Open();

    using var cmd = conn.CreateCommand();

    cmd.CommandText = @"
SELECT Id, FileName, FileType, FileData
FROM BOMAttachments
WHERE BOMId = @bomId;
";

    cmd.Parameters.AddWithValue("@bomId", bomId);

    using var reader = cmd.ExecuteReader();

    while (reader.Read())
    {
        list.Add(new BOMAttachment
        {
            Id = reader.GetInt32(0),
            FileName = reader.GetString(1),
            FileType = reader.GetString(2),
            FileData = (byte[])reader["FileData"]
        });
    }

    return list;
}
public static void DeleteAttachment(int id)
{
    using var conn = DbService.GetConnection();
    conn.Open();

    using var cmd = conn.CreateCommand();

    cmd.CommandText = @"
DELETE FROM BOMAttachments
WHERE BOMId = @id;
";

    cmd.Parameters.AddWithValue("@id", id);

    cmd.ExecuteNonQuery();
}
public static void DeleteAllAttachments(int bomId)
{
    using var conn = DbService.GetConnection();
    conn.Open();

    using var cmd = conn.CreateCommand();

    cmd.CommandText = @"
DELETE FROM BOMAttachments
WHERE BOMId = @bomId;
";

    cmd.Parameters.AddWithValue("@bomId", bomId);

    cmd.ExecuteNonQuery();
}
    }
}
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using TechKingPOS.App.Models;

namespace TechKingPOS.App.Data
{
    public static class ItemAnchorRepository
    {
        // =====================================================
        // INSERT
        // =====================================================
        public static void InsertAnchor(ItemAnchor anchor)
        {
            using SqlConnection con =
                DbService.GetConnection();

            con.Open();

            string sql = @"
INSERT INTO ItemAnchors
(
    BranchId,
    ItemId,
    InventoryUnit,
    ConsumptionUnit,
    ConsumptionType,
    QtyPerInventoryUnit,

    Length,
    Width,
    Height,

    LengthUnit,
    WidthUnit,
    HeightUnit,

    Notes,
    CreatedBy
)
VALUES
(
    @BranchId,
    @ItemId,
    @InventoryUnit,
    @ConsumptionUnit,
    @ConsumptionType,
    @QtyPerInventoryUnit,

    @Length,
    @Width,
    @Height,

    @LengthUnit,
    @WidthUnit,
    @HeightUnit,

    @Notes,
    @CreatedBy
)";

            using SqlCommand cmd =
                new SqlCommand(sql, con);

            cmd.Parameters.AddWithValue(
                "@BranchId",
                anchor.BranchId);

            cmd.Parameters.AddWithValue(
                "@ItemId",
                anchor.ItemId);

            cmd.Parameters.AddWithValue(
                "@InventoryUnit",
                anchor.InventoryUnit);

            cmd.Parameters.AddWithValue(
                "@ConsumptionUnit",
                anchor.ConsumptionUnit);

            cmd.Parameters.AddWithValue(
                "@ConsumptionType",
                (int)anchor.ConsumptionType);

            cmd.Parameters.AddWithValue(
                "@QtyPerInventoryUnit",
                anchor.QtyPerInventoryUnit);

            cmd.Parameters.AddWithValue(
                "@Length",
                (object?)anchor.Length ?? DBNull.Value);

            cmd.Parameters.AddWithValue(
                "@Width",
                (object?)anchor.Width ?? DBNull.Value);

            cmd.Parameters.AddWithValue(
                "@Height",
                (object?)anchor.Height ?? DBNull.Value);

            cmd.Parameters.AddWithValue(
                "@LengthUnit",
                (object?)anchor.LengthUnit ?? DBNull.Value);

            cmd.Parameters.AddWithValue(
                "@WidthUnit",
                (object?)anchor.WidthUnit ?? DBNull.Value);

            cmd.Parameters.AddWithValue(
                "@HeightUnit",
                (object?)anchor.HeightUnit ?? DBNull.Value);

            cmd.Parameters.AddWithValue(
                "@Notes",
                (object?)anchor.Notes ?? DBNull.Value);
            cmd.Parameters.AddWithValue(
                "@CreatedBy",
                (object?)anchor.CreatedBy?? DBNull.Value);

            cmd.ExecuteNonQuery();
        }

        // =====================================================
        // UPDATE
        // =====================================================
        public static void UpdateAnchor(ItemAnchor anchor)
        {
            using SqlConnection con =
                DbService.GetConnection();

            con.Open();

            string sql = @"
UPDATE ItemAnchors
SET
    InventoryUnit = @InventoryUnit,
    ConsumptionUnit = @ConsumptionUnit,
    ConsumptionType = @ConsumptionType,
    QtyPerInventoryUnit = @QtyPerInventoryUnit,

    Length = @Length,
    Width = @Width,
    Height = @Height,

    LengthUnit = @LengthUnit,
    WidthUnit = @WidthUnit,
    HeightUnit = @HeightUnit,

    Notes = @Notes,
    CreatedBy = @CreatedBy
WHERE Id = @Id";

            using SqlCommand cmd =
                new SqlCommand(sql, con);

            cmd.Parameters.AddWithValue("@Id", anchor.Id);

            cmd.Parameters.AddWithValue(
                "@InventoryUnit",
                anchor.InventoryUnit);

            cmd.Parameters.AddWithValue(
                "@ConsumptionUnit",
                anchor.ConsumptionUnit);

            cmd.Parameters.AddWithValue(
                "@ConsumptionType",
                (int)anchor.ConsumptionType);

            cmd.Parameters.AddWithValue(
                "@QtyPerInventoryUnit",
                anchor.QtyPerInventoryUnit);

            cmd.Parameters.AddWithValue(
                "@Length",
                (object?)anchor.Length ?? DBNull.Value);

            cmd.Parameters.AddWithValue(
                "@Width",
                (object?)anchor.Width ?? DBNull.Value);

            cmd.Parameters.AddWithValue(
                "@Height",
                (object?)anchor.Height ?? DBNull.Value);

            cmd.Parameters.AddWithValue(
                "@LengthUnit",
                (object?)anchor.LengthUnit ?? DBNull.Value);

            cmd.Parameters.AddWithValue(
                "@WidthUnit",
                (object?)anchor.WidthUnit ?? DBNull.Value);

            cmd.Parameters.AddWithValue(
                "@HeightUnit",
                (object?)anchor.HeightUnit ?? DBNull.Value);

            cmd.Parameters.AddWithValue(
                "@Notes",
                (object?)anchor.Notes ?? DBNull.Value);
             cmd.Parameters.AddWithValue(
                "@CreatedBy",
                (object?)anchor.CreatedBy ?? DBNull.Value);   

            cmd.ExecuteNonQuery();
        }

        // =====================================================
        // DELETE
        // =====================================================
        public static void DeleteAnchor(int id)
        {
            using SqlConnection con =
                DbService.GetConnection();

            con.Open();

            string sql =
                "DELETE FROM ItemAnchors WHERE Id = @Id";

            using SqlCommand cmd =
                new SqlCommand(sql, con);

            cmd.Parameters.AddWithValue("@Id", id);

            cmd.ExecuteNonQuery();
        }

        // =====================================================
        // GET BY ITEM ID
        // =====================================================
        public static ItemAnchor? GetByItemId(int itemId)
        {
            using SqlConnection con =
                DbService.GetConnection();

            con.Open();

            string sql = @"
SELECT TOP 1 *
FROM ItemAnchors
WHERE ItemId = @ItemId";

            using SqlCommand cmd =
                new SqlCommand(sql, con);

            cmd.Parameters.AddWithValue(
                "@ItemId",
                itemId);

            using SqlDataReader reader =
                cmd.ExecuteReader();

            if (!reader.Read())
                return null;

            return new ItemAnchor
            {
                Id = Convert.ToInt32(reader["Id"]),
                BranchId = Convert.ToInt32(reader["BranchId"]),
                ItemId = Convert.ToInt32(reader["ItemId"]),

                InventoryUnit =
                    reader["InventoryUnit"].ToString() ?? "",

                ConsumptionUnit =
                    reader["ConsumptionUnit"].ToString() ?? "",

                ConsumptionType =
                    (ConsumptionType)
                    Convert.ToInt32(reader["ConsumptionType"]),

                QtyPerInventoryUnit =
                    Convert.ToDecimal(reader["QtyPerInventoryUnit"]),

                Length =
                    reader["Length"] == DBNull.Value
                    ? null
                    : Convert.ToDecimal(reader["Length"]),

                Width =
                    reader["Width"] == DBNull.Value
                    ? null
                    : Convert.ToDecimal(reader["Width"]),

                Height =
                    reader["Height"] == DBNull.Value
                    ? null
                    : Convert.ToDecimal(reader["Height"]),

                LengthUnit =
                    reader["LengthUnit"] == DBNull.Value
                    ? null
                    : reader["LengthUnit"].ToString(),

                WidthUnit =
                    reader["WidthUnit"] == DBNull.Value
                    ? null
                    : reader["WidthUnit"].ToString(),

                HeightUnit =
                    reader["HeightUnit"] == DBNull.Value
                    ? null
                    : reader["HeightUnit"].ToString(),

                Notes =
                    reader["Notes"] == DBNull.Value
                    ? null
                    : reader["Notes"].ToString(),
                CreatedBy =
                    reader["CreatedBy"] == DBNull.Value
                    ? null
                    : reader["CreatedBy"].ToString(),

                CreatedAt =
                    Convert.ToDateTime(reader["CreatedAt"])
            };
        }
    }
}
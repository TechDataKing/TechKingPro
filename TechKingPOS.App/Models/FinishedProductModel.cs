using System;
using System.Collections.Generic;

namespace TechKingPOS.App.Models
{
    public class FinishedProductModel
    {
        public int Id { get; set; }
        public int BranchId { get; set; }

        public string ProductName { get; set; }
        public string BatchNo { get; set; }

        public decimal TotalQty { get; set; }
        public string Unit { get; set; }

        public decimal TotalCost { get; set; }
        public decimal CostPerUnit { get; set; }

        // 🔥 NEW REQUIRED PRICES
        public decimal RetailPrice { get; set; }
        public decimal? WholesalePrice { get; set; }

        public bool IsSplit { get; set; }

        public string CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public List<SplitRowModel> SplitItems { get; set; }
            = new List<SplitRowModel>();
    }
}
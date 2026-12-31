using System;

namespace StockEase
{
    // Namespace ini diseragamkan ke StockEase agar konsisten dengan RootNamespace project.
    public class InventoryReportItem
    {
        public string ProductName { get; set; }
        public string Barcode { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string StockStatus { get; set; }
    }

    // Class ini berisi logika utama untuk StockMutationReportItem.

    public class StockMutationReportItem
    {
        public DateTime MutationDate { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string Category { get; set; }
        public string MovementType { get; set; }
        public int Quantity { get; set; }
    }

    // Class ini berisi logika utama untuk DashboardSummaryReportItem.

    public class DashboardSummaryReportItem
    {
        public string ReportTitle { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalStock { get; set; }
        public int TotalIn { get; set; }
        public int TotalOut { get; set; }
        public int NetMovement { get; set; }
    }
}

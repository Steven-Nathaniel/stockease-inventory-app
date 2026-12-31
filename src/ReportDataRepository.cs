using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace StockEase
{
    // Namespace ini diseragamkan ke StockEase agar konsisten dengan RootNamespace project.
    internal class ReportDataRepository
    {
        // Connection string menunjuk ke database utama StockEase_Part1.
        // Nilai ini digunakan oleh method repository setiap kali membuka koneksi SQL Server.
        private readonly string connectionString =
            @"Server=localhost\SQLEXPRESS;Database=StockEase_Part1;Trusted_Connection=True;TrustServerCertificate=True;";

        // Mengambil item inventory dari tabel produk dan stok untuk kebutuhan laporan inventory.

        public List<InventoryReportItem> GetInventoryReportItems()
        {
            // Mengambil data inventory yang dibutuhkan oleh report dari tabel produk dan stok.
            // LEFT JOIN dipakai agar produk tetap muncul walaupun belum memiliki record stok.

            List<InventoryReportItem> items = new List<InventoryReportItem>();

            string query = @"
                SELECT
                    p.productName AS ProductName,
                    ISNULL(p.Barcode, '') AS Barcode,
                    ISNULL(CAST(p.categoryId AS NVARCHAR(100)), '') AS Category,
                    ISNULL(p.sellingPrice, 0) AS Price,
                    ISNULL(s.quantity, 0) AS Quantity,
                    CASE
                        WHEN ISNULL(s.quantity, 0) <= 10 THEN 'Low Stock'
                        ELSE 'Available'
                    END AS StockStatus
                FROM Products p
                LEFT JOIN Stock s ON p.productId = s.productId
                WHERE ISNULL(p.isActive, 1) = 1
                ORDER BY p.productName;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new InventoryReportItem
                        {
                            ProductName = reader["ProductName"].ToString(),
                            Barcode = reader["Barcode"].ToString(),
                            Category = reader["Category"].ToString(),
                            Price = Convert.ToDecimal(reader["Price"]),
                            Quantity = Convert.ToInt32(reader["Quantity"]),
                            StockStatus = reader["StockStatus"].ToString()
                        });
                    }
                }
            }

            return items;
        }

        public DataTable GetMutationReportTable(DateTime start, DateTime endExclusive, string movementType)
        {
            // Method ini menyiapkan data laporan dari database.
            // Struktur hasil dibuat sesuai kebutuhan Crystal Report atau preview export.

            const string query = @"
                SELECT
                    CAST(sm.createdDate AS DATE) AS MutationDate,
                    ISNULL(p.productCode, '') AS ProductCode,
                    ISNULL(p.productName, '') AS ProductName,
                    ISNULL(CAST(p.categoryId AS NVARCHAR(100)), '') AS Category,
                    sm.movementType AS MovementType,
                    ISNULL(sm.quantity, 0) AS Quantity
                FROM StockMutation sm
                LEFT JOIN Products p ON sm.productId = p.productId
                WHERE sm.createdDate >= @start
                  AND sm.createdDate < @end
                  AND (@movementType = 'ALL' OR sm.movementType = @movementType)
                ORDER BY sm.createdDate DESC, p.productName ASC;";

            using (SqlCommand cmd = new SqlCommand(query))
            {
                cmd.Parameters.Add("@start", SqlDbType.DateTime).Value = start;
                cmd.Parameters.Add("@end", SqlDbType.DateTime).Value = endExclusive;
                cmd.Parameters.Add("@movementType", SqlDbType.VarChar, 10).Value = NormalizeMovementType(movementType);

                DataTable table = FillTable(cmd);
                table.TableName = "StockMutationReport";
                return table;
            }
        }

        // Mengambil data ringkasan dashboard dalam bentuk DataTable untuk laporan dashboard.

        public DataTable GetDashboardSummaryReportTable(DateTime start, DateTime endExclusive)
        {
            // Method ini menyiapkan data laporan dari database.
            // Struktur hasil dibuat sesuai kebutuhan Crystal Report atau preview export.

            const string query = @"
                SELECT
                    'Dashboard Summary Report' AS ReportTitle,
                    @start AS StartDate,
                    @end AS EndDate,
                    (SELECT ISNULL(SUM(quantity), 0) FROM Stock) AS TotalStock,
                    (SELECT ISNULL(SUM(quantity), 0)
                     FROM StockMutation
                     WHERE movementType = 'IN'
                       AND createdDate >= @start
                       AND createdDate < @end) AS TotalIn,
                    (SELECT ISNULL(SUM(quantity), 0)
                     FROM StockMutation
                     WHERE movementType = 'OUT'
                       AND createdDate >= @start
                       AND createdDate < @end) AS TotalOut,
                    ((SELECT ISNULL(SUM(quantity), 0)
                      FROM StockMutation
                      WHERE movementType = 'IN'
                        AND createdDate >= @start
                        AND createdDate < @end)
                    -
                     (SELECT ISNULL(SUM(quantity), 0)
                      FROM StockMutation
                      WHERE movementType = 'OUT'
                        AND createdDate >= @start
                        AND createdDate < @end)) AS NetMovement;";

            using (SqlCommand cmd = new SqlCommand(query))
            {
                cmd.Parameters.Add("@start", SqlDbType.DateTime).Value = start;
                cmd.Parameters.Add("@end", SqlDbType.DateTime).Value = endExclusive;

                DataTable table = FillTable(cmd);
                table.TableName = "DashboardSummaryReport";
                return table;
            }
        }

        // Mengambil data chart pergerakan stok masuk dan keluar untuk laporan dashboard.

        public DataTable GetDashboardMovementChartTable(DateTime start, DateTime endExclusive)
        {
            // Method ini menyiapkan data laporan dari database.
            // Struktur hasil dibuat sesuai kebutuhan Crystal Report atau preview export.

            const string query = @"
                SELECT
                    CAST(createdDate AS DATE) AS MutationDate,
                    SUM(CASE WHEN movementType = 'IN' THEN quantity ELSE 0 END) AS TotalIn,
                    SUM(CASE WHEN movementType = 'OUT' THEN quantity ELSE 0 END) AS TotalOut,
                    SUM(CASE WHEN movementType = 'IN' THEN quantity ELSE 0 END)
                    - SUM(CASE WHEN movementType = 'OUT' THEN quantity ELSE 0 END) AS NetMovement
                FROM StockMutation
                WHERE createdDate >= @start
                  AND createdDate < @end
                GROUP BY CAST(createdDate AS DATE)
                ORDER BY MutationDate;";

            using (SqlCommand cmd = new SqlCommand(query))
            {
                cmd.Parameters.Add("@start", SqlDbType.DateTime).Value = start;
                cmd.Parameters.Add("@end", SqlDbType.DateTime).Value = endExclusive;

                DataTable table = FillTable(cmd);
                table.TableName = "DashboardMovementChart";
                return table;
            }
        }

        // Mengambil distribusi status stok produk untuk chart dashboard.

        public DataTable GetDashboardStockStatusChartTable()
        {
            // Method ini menyiapkan data laporan dari database.
            // Struktur hasil dibuat sesuai kebutuhan Crystal Report atau preview export.

            const string query = @"
                SELECT
                    StockStatus,
                    COUNT(*) AS TotalProducts
                FROM
                (
                    SELECT
                        CASE
                            WHEN ISNULL(s.quantity, 0) <= 100 THEN 'Critical'
                            WHEN ISNULL(s.quantity, 0) <= 300 THEN 'Warning'
                            WHEN ISNULL(s.quantity, 0) <= 500 THEN 'Low'
                            ELSE 'Safe'
                        END AS StockStatus
                    FROM Products p
                    LEFT JOIN Stock s ON p.productId = s.productId
                    WHERE ISNULL(p.isActive, 1) = 1
                ) x
                GROUP BY StockStatus
                ORDER BY
                    CASE StockStatus
                        WHEN 'Critical' THEN 1
                        WHEN 'Warning' THEN 2
                        WHEN 'Low' THEN 3
                        ELSE 4
                    END;";

            using (SqlCommand cmd = new SqlCommand(query))
            {
                DataTable table = FillTable(cmd);
                table.TableName = "DashboardStockStatusChart";
                return table;
            }
        }

        // Mengambil daftar produk kritis dengan jumlah stok paling rendah untuk dashboard.

        public DataTable GetDashboardCriticalProductsTable()
        {
            // Method ini menyiapkan data laporan dari database.
            // Struktur hasil dibuat sesuai kebutuhan Crystal Report atau preview export.

            const string query = @"
                SELECT TOP 5
                    p.productId AS ID,
                    ISNULL(p.productCode, '') AS Code,
                    p.productName AS Product,
                    ISNULL(s.quantity, 0) AS Stock
                FROM Products p
                LEFT JOIN Stock s ON p.productId = s.productId
                WHERE ISNULL(p.isActive, 1) = 1
                ORDER BY ISNULL(s.quantity, 0) ASC, p.productName ASC;";

            using (SqlCommand cmd = new SqlCommand(query))
            {
                DataTable table = FillTable(cmd);
                table.TableName = "DashboardCriticalProducts";
                return table;
            }
        }

        // Menggabungkan tabel summary, movement chart, status stok, dan produk kritis ke satu DataSet.

        public DataSet BuildDashboardReportDataSet(DateTime start, DateTime endExclusive)
        {
            // Menggabungkan beberapa DataTable dashboard ke dalam satu DataSet.
            // DataSet ini sesuai untuk Crystal Report dashboard yang membutuhkan lebih dari satu sumber tabel.

            DataSet dataSet = new DataSet("InventoryReportDataset");
            dataSet.Tables.Add(GetDashboardSummaryReportTable(start, endExclusive));
            dataSet.Tables.Add(GetDashboardMovementChartTable(start, endExclusive));
            dataSet.Tables.Add(GetDashboardStockStatusChartTable());
            dataSet.Tables.Add(GetDashboardCriticalProductsTable());
            return dataSet;
        }

        // Menormalkan pilihan tipe mutasi agar sesuai dengan nilai yang digunakan pada query database.

        private string NormalizeMovementType(string movementType)
        {
            // Method ini menyiapkan data laporan dari database.
            // Struktur hasil dibuat sesuai kebutuhan Crystal Report atau preview export.

            if (string.IsNullOrWhiteSpace(movementType))
            {
                return "ALL";
            }

            movementType = movementType.Trim().ToUpper();
            return movementType == "IN" || movementType == "OUT" ? movementType : "ALL";
        }

        // Menjalankan query dan mengisi hasilnya ke DataTable.

        private DataTable FillTable(SqlCommand cmd)
        {
            // Menjalankan SqlCommand yang sudah berisi query dan parameter.
            // Data hasil query dimasukkan ke DataTable agar mudah digunakan oleh form dan Crystal Report.

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                cmd.Connection = conn;

                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    return table;
                }
            }
        }
    }
}

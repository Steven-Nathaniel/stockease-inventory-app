using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace StockEase
{
	internal class DashboardSummary
	{
		public int TotalStock { get; set; }
		public int TotalIn { get; set; }
		public int TotalOut { get; set; }
		public int NetMovement => TotalIn - TotalOut;
	}

	// Class ini menangani akses data untuk modul Dashboard.

	internal class DashboardRepository
	{
		// Connection string menunjuk ke database utama StockEase_Part1.
		// Nilai ini digunakan oleh method repository setiap kali membuka koneksi SQL Server.
		private readonly string connectionString =
			@"Server=localhost\SQLEXPRESS;Database=StockEase_Part1;Trusted_Connection=True;TrustServerCertificate=True;";

		// Mengambil nilai ringkasan utama dashboard dari database.

		public DashboardSummary GetSummary(DateTime start, DateTime end)
		{
		    // Method repository ini menjadi penghubung antara aplikasi dan database.
		    // Query dan parameter diproses di sini agar form tidak berisi detail akses data.

			const string query = @"
				SELECT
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
					 AND createdDate < @end) AS TotalOut;";

			using (SqlConnection conn = new SqlConnection(connectionString))
			using (SqlCommand cmd = new SqlCommand(query, conn))
			{
				cmd.Parameters.Add("@start", SqlDbType.DateTime).Value = start;
				cmd.Parameters.Add("@end", SqlDbType.DateTime).Value = end;

				conn.Open();
				using (SqlDataReader reader = cmd.ExecuteReader())
				{
					if (!reader.Read())
					{
						return new DashboardSummary();
					}

					return new DashboardSummary
					{
						TotalStock = Convert.ToInt32(reader["TotalStock"]),
						TotalIn = Convert.ToInt32(reader["TotalIn"]),
						TotalOut = Convert.ToInt32(reader["TotalOut"])
					};
				}
			}
		}

		// Mengambil data mutasi stok untuk chart dashboard.

		public DataTable GetMovementData(DateTime start, DateTime end)
		{
		    // Method repository ini menjadi penghubung antara aplikasi dan database.
		    // Query dan parameter diproses di sini agar form tidak berisi detail akses data.

			const string query = @"
				SELECT
					CAST(createdDate AS DATE) AS MutationDate,
					SUM(CASE WHEN movementType = 'IN' THEN quantity ELSE 0 END) AS TotalIn,
					SUM(CASE WHEN movementType = 'OUT' THEN quantity ELSE 0 END) AS TotalOut
				FROM StockMutation
				WHERE createdDate >= @start
				  AND createdDate < @end
				GROUP BY CAST(createdDate AS DATE)
				ORDER BY MutationDate;";

			using (SqlCommand cmd = new SqlCommand(query))
			{
				cmd.Parameters.Add("@start", SqlDbType.DateTime).Value = start;
				cmd.Parameters.Add("@end", SqlDbType.DateTime).Value = end;
				return FillTable(cmd);
			}
		}

		// Mengambil produk yang berada pada status stok rendah.

		public DataTable GetLowStockProducts()
		{
		    // Method repository ini menjadi penghubung antara aplikasi dan database.
		    // Query dan parameter diproses di sini agar form tidak berisi detail akses data.

			const string query = @"
				SELECT TOP 20
					p.productId AS ID,
					p.productCode AS Code,
					p.productName AS Product,
					ISNULL(s.quantity, 0) AS Stock,
					p.unit AS Unit,
					CASE
						WHEN ISNULL(s.quantity, 0) <= 100 THEN 'Critical'
						WHEN ISNULL(s.quantity, 0) <= 300 THEN 'Warning'
						ELSE 'Low'
					END AS Status
				FROM Products p
				LEFT JOIN Stock s ON p.productId = s.productId
				WHERE ISNULL(s.quantity, 0) <= 500
				ORDER BY ISNULL(s.quantity, 0) ASC, p.productName ASC;";

			using (SqlCommand cmd = new SqlCommand(query))
			{
				return FillTable(cmd);
			}
		}

		// Mengambil jumlah produk berdasarkan status stok.

		public DataTable GetStockStatus()
		{
		    // Method repository ini menjadi penghubung antara aplikasi dan database.
		    // Query dan parameter diproses di sini agar form tidak berisi detail akses data.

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
				return FillTable(cmd);
			}
		}

		// Mengambil produk paling kritis untuk ditampilkan di dashboard.

		public DataTable GetTopCriticalProducts()
		{
		    // Method repository ini menjadi penghubung antara aplikasi dan database.
		    // Query dan parameter diproses di sini agar form tidak berisi detail akses data.

			const string query = @"
				SELECT TOP 5
					p.productId AS ID,
					p.productCode AS Code,
					p.productName AS Product,
					ISNULL(s.quantity, 0) AS Stock
				FROM Products p
				LEFT JOIN Stock s ON p.productId = s.productId
				ORDER BY ISNULL(s.quantity, 0) ASC, p.productName ASC;";

			using (SqlCommand cmd = new SqlCommand(query))
			{
				return FillTable(cmd);
			}
		}

		// Menjalankan query dan mengisi hasilnya ke DataTable.

		private DataTable FillTable(SqlCommand cmd)
		{
		    // Method repository ini menjadi penghubung antara aplikasi dan database.
		    // Query dan parameter diproses di sini agar form tidak berisi detail akses data.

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

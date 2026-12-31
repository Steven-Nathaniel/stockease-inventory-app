using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace StockEase
{
    //Class ini befungsi untuk menangani data stock
	internal class StockRepository
	{
		// Connection string menunjuk ke database utama StockEase_Part1.
		// Nilai ini digunakan oleh method repository setiap kali membuka koneksi SQL Server.
		private readonly string connectionString =
			@"Server=localhost\SQLEXPRESS;Database=StockEase_Part1;Trusted_Connection=True;TrustServerCertificate=True;";

		// Menyimpan transaksi mutasi stok dan memperbarui stok akhir.

		public void AddStockMutation(StockMutation newMutation)
		{
		    // Mencatat mutasi stok sekaligus memperbarui jumlah stok akhir produk.
		    // Operasi database dijalankan dalam transaksi agar data stok dan histori mutasi tetap konsisten.

			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				conn.Open();
				SqlTransaction transaction = conn.BeginTransaction();

				try
				{
					const string insertQuery = @"INSERT INTO StockMutation
						(ProductId, MovementType, Quantity, BeforeStock, AfterStock, Reference, Notes, CreatedDate)
						VALUES
						(@productId, @movementType, @quantity, @beforeStock, @afterStock, @reference, @notes, @createdDate)";

					using (SqlCommand cmd = new SqlCommand(insertQuery, conn, transaction))
					{
						cmd.Parameters.AddWithValue("@productId", newMutation.ProductId);
						cmd.Parameters.AddWithValue("@movementType", newMutation.MovementType);
						cmd.Parameters.AddWithValue("@quantity", newMutation.Quantity);
						cmd.Parameters.AddWithValue("@beforeStock", newMutation.BeforeStock);
						cmd.Parameters.AddWithValue("@afterStock", newMutation.AfterStock);
						cmd.Parameters.AddWithValue("@reference", (object)newMutation.Reference ?? DBNull.Value);
						cmd.Parameters.AddWithValue("@notes", (object)newMutation.Notes ?? DBNull.Value);
						cmd.Parameters.AddWithValue("@createdDate", newMutation.CreatedDate);
						cmd.ExecuteNonQuery();
					}

					const string updateStockQuery = @"UPDATE Stock SET quantity = @afterStock WHERE productId = @productId";

					using (SqlCommand updateCmd = new SqlCommand(updateStockQuery, conn, transaction))
					{
						updateCmd.Parameters.AddWithValue("@afterStock", newMutation.AfterStock);
						updateCmd.Parameters.AddWithValue("@productId", newMutation.ProductId);
						updateCmd.ExecuteNonQuery();
					}

					transaction.Commit();
					MessageBox.Show("Stock mutation saved and product stock updated!");
				}
				catch (Exception ex)
				{
					transaction.Rollback();
					MessageBox.Show("Transaction failed: " + ex.Message);
				}
			}
		}

		// Mengambil stok produk saat ini berdasarkan productId.
		internal int GetCurrentStockByProductId(int productId)
		{
		    // Mengambil stok terkini berdasarkan productId.
		    // Jika belum ada data stok, nilai default 0 dikembalikan agar proses mutasi tetap dapat divalidasi.

			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				conn.Open();

				const string query = "SELECT quantity FROM Stock WHERE productId = @productId";

				using (SqlCommand cmd = new SqlCommand(query, conn))
				{
					cmd.Parameters.AddWithValue("@productId", productId);
					object result = cmd.ExecuteScalar();
					return result != null ? Convert.ToInt32(result) : 0;
				}
			}
		}
	}
}

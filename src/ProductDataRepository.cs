using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.Data;


namespace StockEase
{
    // Namespace ini diseragamkan ke StockEase agar konsisten dengan RootNamespace project.
	internal class ProductDataRepository
	{
        // Class ini berisi logika utama untuk ProductLookupResult.
        public class ProductLookupResult
        {
            public int ProductId { get; set; }
            public string ProductName { get; set; }
        }

        // Menyimpan data produk baru ke database.

        public void AddProduct(Product newProduct, int initialStock)
		{
            // Menyimpan data produk baru dan stok awal dalam satu alur database.
            // Setelah produk berhasil dibuat, productId baru dipakai untuk membuat record stok dan mutasi awal.

			string connectionString = @"Server=localhost\SQLEXPRESS;Database=StockEase_Part1;Trusted_Connection=True;TrustServerCertificate=True;";

			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				conn.Open();
				SqlTransaction transaction = conn.BeginTransaction();

				try
				{
					// 1. Insert ke Products + ambil productId
					string query = @" INSERT INTO Products (productCode, productName, categoryId, costPrice, sellingPrice, unit, description, isActive, createdDate, 
					modifiedDate, Barcode) VALUES (@productCode, @productName, @categoryId, @costPrice, @sellingPrice, @unit, @description, @isActive, @createdDate, 
					@modifiedDate, @Barcode); SELECT SCOPE_IDENTITY(); ";

					int productId;

					using (SqlCommand cmd = new SqlCommand(query, conn, transaction))
					{
						cmd.Parameters.Add("@productCode", SqlDbType.VarChar).Value = newProduct.ProductCode;
						cmd.Parameters.Add("@productName", SqlDbType.VarChar).Value = newProduct.ProductName;
						cmd.Parameters.Add("@categoryId", SqlDbType.VarChar).Value = newProduct.CategoryId;
						cmd.Parameters.Add("@costPrice", SqlDbType.Decimal).Value = newProduct.CostPrice;
						cmd.Parameters.Add("@sellingPrice", SqlDbType.Decimal).Value = newProduct.SellingPrice;
						cmd.Parameters.Add("@unit", SqlDbType.VarChar).Value = newProduct.Unit;

						cmd.Parameters.Add("@description", SqlDbType.VarChar).Value =
							(object)newProduct.Description ?? DBNull.Value;

						cmd.Parameters.Add("@isActive", SqlDbType.Bit).Value = newProduct.IsActive;
						cmd.Parameters.Add("@createdDate", SqlDbType.DateTime).Value = newProduct.CreatedDate;

						cmd.Parameters.Add("@modifiedDate", SqlDbType.DateTime).Value =
							(object)newProduct.ModifiedDate ?? DBNull.Value;

						// Convert tipe data ke char sebelum melakukan Trim() karena textbox memiliki tipe data string
						cmd.Parameters.Add("@Barcode", SqlDbType.VarChar).Value =
							(newProduct.Barcode ?? string.Empty).Trim();

						productId = Convert.ToInt32(cmd.ExecuteScalar());
					}

					// 2. Insert ke Stock
					string stockQuery = "INSERT INTO Stock (productId, quantity) VALUES (@productId, @quantity)";

					using (SqlCommand cmd = new SqlCommand(stockQuery, conn, transaction))
					{
						cmd.Parameters.Add("@productId", SqlDbType.Int).Value = productId;
						cmd.Parameters.Add("@quantity", SqlDbType.Int).Value = initialStock;
                      // cmd.Parameters.Add("@lastUpdated", SqlDbType.DateTime).Value = DateTime.Now;

                        cmd.ExecuteNonQuery();
					}

					transaction.Commit();
					MessageBox.Show("Produk berhasil ditambahkan!");
				}
				catch (Exception ex)
				{
					transaction.Rollback();
					MessageBox.Show("Gagal: " + ex.Message);
				}
			}
		}

        // Menonaktifkan produk dari database.

        public void DeleteProduct(int productId)
        {
            /*
             Method DeleteProduct digunakan untuk menghapus data produk dari database
             berdasarkan productId yang dipilih.

             Pada method ini, penghapusan dilakukan secara hard delete, yaitu data
             benar-benar dihapus dari tabel database menggunakan perintah DELETE.

             Karena tabel Stock memiliki hubungan dengan tabel Products melalui productId,
             maka data pada tabel Stock harus dihapus terlebih dahulu sebelum data produk
             dihapus dari tabel Products. Hal ini dilakukan untuk menghindari error
             foreign key constraint.
            */
            string connectionString =
                @"Server=localhost\SQLEXPRESS;Database=StockEase_Part1;Trusted_Connection=True;TrustServerCertificate=True;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                /*
                 Transaction digunakan karena proses delete melibatkan dua tabel:
                 1. Menghapus data stok dari tabel Stock.
                 2. Menghapus data produk dari tabel Products.

                 Jika kedua proses berhasil, transaction akan disimpan dengan Commit.
                 Jika salah satu proses gagal, semua perubahan akan dibatalkan dengan
                 Rollback agar database tetap konsisten.
                */
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    /*
                     Data pada tabel Stock dihapus terlebih dahulu karena Stock menyimpan
                     productId yang terhubung dengan tabel Products.

                     Jika Products dihapus lebih dulu, SQL Server dapat menolak proses
                     karena data produk masih digunakan sebagai referensi pada tabel Stock.
                    */
                    string deleteStock = "DELETE FROM Stock WHERE productId = @productId";

                    using (SqlCommand cmd = new SqlCommand(deleteStock, conn, transaction))
                    {
                        /*
                         Parameter @productId digunakan agar query hanya menghapus data stok
                         milik produk yang dipilih, bukan seluruh data stok.
                        */
                        cmd.Parameters.Add("@productId", SqlDbType.Int).Value = productId;

                        /*
                         ExecuteNonQuery digunakan untuk menjalankan perintah DELETE.
                         Perintah ini tidak mengembalikan data tabel, tetapi mengubah isi
                         database dengan menghapus baris yang sesuai.
                        */
                        cmd.ExecuteNonQuery();
                    }
                    /*
                     Setelah data stok terkait berhasil dihapus, data utama produk pada
                     tabel Products baru dapat dihapus.

                     Urutan ini penting karena Products adalah data master, sedangkan Stock
                     adalah data yang bergantung pada productId dari Products.
                    */
                    string deleteProduct = "DELETE FROM Products WHERE productId = @productId";

                    using (SqlCommand cmd = new SqlCommand(deleteProduct, conn, transaction))
                    {
                        /*
                         Parameter @productId digunakan untuk memastikan hanya produk
                         tertentu yang dihapus berdasarkan id yang dikirim dari form.
                        */
                        cmd.Parameters.Add("@productId", SqlDbType.Int).Value = productId;

                        /*
                         affectedRows menyimpan jumlah baris produk yang berhasil dihapus.
                         Jika nilainya 0, berarti productId tidak ditemukan di tabel Products.
                        */
                        int affectedRows = cmd.ExecuteNonQuery();

                        if (affectedRows == 0)
                        {
                            throw new Exception("Produk tidak ditemukan, sehingga data tidak bisa dihapus.");
                        }
                    }
                    /*
                     Commit dijalankan jika penghapusan data Stock dan Products berhasil.
                     Setelah Commit, perubahan menjadi permanen di database.
                    */
                    transaction.Commit();

                    MessageBox.Show("Data berhasil dihapus!");
                }
                catch (Exception ex)
                {
                    /*
                     Rollback dijalankan jika terjadi error saat menghapus data Stock
                     atau Products.

                     Dengan Rollback, database dikembalikan ke kondisi sebelum proses
                     delete dimulai, sehingga tidak terjadi data yang terhapus sebagian.
                    */
                    transaction.Rollback();

                    MessageBox.Show("Gagal: " + ex.Message);
                }
            }
        }

        // Memperbarui data produk pada database.

        public void UpdateProduct(Product updatedProduct, int? stockQuantity = null)
        {
            /*
             Method ini memperbarui data produk pada tabel Products.
             Jika stockQuantity memiliki nilai, method juga memperbarui data stok
             pada tabel Stock. Proses dibuat dalam satu transaction agar perubahan
             produk dan stok tersimpan bersama atau dibatalkan bersama jika terjadi error.
            */
            string connectionString =
                @"Server=localhost\SQLEXPRESS;Database=StockEase_Part1;Trusted_Connection=True;TrustServerCertificate=True;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                /*
                 Transaction digunakan karena method ini dapat menjalankan dua operasi:
                 update data produk dan update/insert data stok.
                 Commit dijalankan jika semua proses berhasil.
                 Rollback dijalankan jika salah satu proses gagal.
                */
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    /*
                     Query UPDATE digunakan untuk memperbarui data produk berdasarkan productId.
                     WHERE productId wajib digunakan agar perubahan hanya diterapkan pada
                     produk yang dipilih, bukan seluruh data produk.
                    */
                    string productQuery = @"
                UPDATE Products 
                SET productCode = @productCode,
                    productName = @productName,
                    categoryId = @categoryId,
                    costPrice = @costPrice,
                    sellingPrice = @sellingPrice,
                    unit = @unit,
                    description = @description,
                    isActive = @isActive,
                    modifiedDate = @modifiedDate,
                    Barcode = @Barcode
                WHERE productId = @productId";

                    using (SqlCommand cmd = new SqlCommand(productQuery, conn, transaction))
                    {
                        /*
                         Parameterized query digunakan agar nilai input dikirim melalui
                         parameter SQL, bukan digabung langsung ke query. Cara ini membantu
                         menjaga tipe data dan mengurangi risiko SQL Injection.
                        */
                        cmd.Parameters.Add("@productId", SqlDbType.Int).Value = updatedProduct.ProductId;
                        cmd.Parameters.Add("@productCode", SqlDbType.VarChar).Value = updatedProduct.ProductCode;
                        cmd.Parameters.Add("@productName", SqlDbType.VarChar).Value = updatedProduct.ProductName;
                        cmd.Parameters.Add("@categoryId", SqlDbType.VarChar).Value = updatedProduct.CategoryId;
                        cmd.Parameters.Add("@costPrice", SqlDbType.Decimal).Value = updatedProduct.CostPrice;
                        cmd.Parameters.Add("@sellingPrice", SqlDbType.Decimal).Value = updatedProduct.SellingPrice;
                        cmd.Parameters.Add("@unit", SqlDbType.VarChar).Value = updatedProduct.Unit;
                        cmd.Parameters.Add("@description", SqlDbType.VarChar).Value =
                            (object)updatedProduct.Description ?? DBNull.Value;
                        cmd.Parameters.Add("@isActive", SqlDbType.Bit).Value = updatedProduct.IsActive;
                        cmd.Parameters.Add("@modifiedDate", SqlDbType.DateTime).Value = DateTime.Now;
                        cmd.Parameters.Add("@Barcode", SqlDbType.VarChar).Value =
                            (updatedProduct.Barcode ?? string.Empty).Trim();

                        /*
                         ExecuteNonQuery menjalankan perintah UPDATE.
                         Jika affectedRows bernilai 0, berarti productId tidak ditemukan
                         sehingga proses update dianggap gagal.
                        */
                        int affectedRows = cmd.ExecuteNonQuery();

                        if (affectedRows == 0)
                        {
                            throw new Exception("Produk tidak ditemukan, sehingga data tidak bisa diperbarui.");
                        }
                    }

                    /*
                     Bagian stok hanya dijalankan jika stockQuantity memiliki nilai.
                     Jika data stok sudah ada, sistem menjalankan UPDATE.
                     Jika data stok belum ada, sistem membuat record baru dengan INSERT.
                    */
                    if (stockQuantity.HasValue)
                    {
                        string updateStockQuery = @"
                    UPDATE Stock
                    SET quantity = @quantity
                    WHERE productId = @productId";

                        using (SqlCommand stockCmd = new SqlCommand(updateStockQuery, conn, transaction))
                        {
                            stockCmd.Parameters.Add("@quantity", SqlDbType.Int).Value = stockQuantity.Value;
                            stockCmd.Parameters.Add("@productId", SqlDbType.Int).Value = updatedProduct.ProductId;

                            int stockRows = stockCmd.ExecuteNonQuery();

                            if (stockRows == 0)
                            {
                                string insertStockQuery = @"
                            INSERT INTO Stock (productId, quantity)
                            VALUES (@productId, @quantity)";

                                using (SqlCommand insertStockCmd = new SqlCommand(insertStockQuery, conn, transaction))
                                {
                                    insertStockCmd.Parameters.Add("@productId", SqlDbType.Int).Value = updatedProduct.ProductId;
                                    insertStockCmd.Parameters.Add("@quantity", SqlDbType.Int).Value = stockQuantity.Value;
                                    insertStockCmd.ExecuteNonQuery();
                                }
                            }
                        }
                    }

                    /*
                     Commit menyimpan semua perubahan secara permanen setelah update produk
                     dan proses stok berhasil dijalankan tanpa error.
                    */
                    transaction.Commit();
                }
                catch
                {
                    /*
                     Rollback membatalkan seluruh perubahan dalam transaction jika terjadi
                     error, sehingga database tidak berada dalam kondisi setengah tersimpan.
                    */
                    transaction.Rollback();
                    throw;
                }
            }
        }

        // Mengambil seluruh data produk aktif.

        public DataTable Load()
		{
		    // Method repository ini menjadi penghubung antara aplikasi dan database.
		    // Query dan parameter diproses di sini agar form tidak berisi detail akses data.

			string connectionString = @"Server=localhost\SQLEXPRESS;Database=StockEase_Part1;Trusted_Connection=True;TrustServerCertificate=True;";

			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				string query = "SELECT * FROM Products"; //mengambil semua isi tabel dari Products
				SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
				DataTable dt = new DataTable();
				adapter.Fill(dt);
				return dt; //return DataTable yang sudah terisi dengan data dari database
			}
		}

		// Mencari produk berdasarkan keyword.

		public DataTable SearchProducts(string keyword)
		{
		    // Mencari produk aktif berdasarkan keyword dari nama produk, kode, barcode, kategori, atau unit.
		    // Pencarian memakai parameter SQL agar input user tidak langsung digabungkan ke query.

			string connectionString = @"Server=localhost\SQLEXPRESS;Database=StockEase_Part1;Trusted_Connection=True;TrustServerCertificate=True;";
			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				string query = @"SELECT * FROM Products
                         WHERE ProductName LIKE @search";

				SqlCommand cmd = new SqlCommand(query, conn);
				cmd.Parameters.AddWithValue("@search", "%" + keyword + "%");

				SqlDataAdapter adapter = new SqlDataAdapter(cmd);
				DataTable dt = new DataTable();
				adapter.Fill(dt);

				return dt;
			}
		}
		// Mengambil data produk berdasarkan barcode.
		public ProductLookupResult GetProductByBarCode(string barcode)
		{
		    // Mencari satu produk berdasarkan barcode atau kode produk.
		    // Hasil dibuat ringkas karena form pemanggil hanya membutuhkan productId dan productName.

			string connectionString = @"Server=localhost\SQLEXPRESS;Database=StockEase_Part1;Trusted_Connection=True;TrustServerCertificate=True;";

			string query = "SELECT ProductId, ProductName FROM Products WHERE Barcode = @Barcode";

			using (SqlConnection conn = new SqlConnection(connectionString))
			using (SqlCommand cmd = new SqlCommand(query, conn))
			{
				string cleanBarcode = new string(barcode
				.Trim()
				.Where(c => !char.IsControl(c))
				.ToArray());

				cmd.Parameters.Add("@Barcode", SqlDbType.VarChar).Value = cleanBarcode;

				conn.Open();
				using (SqlDataReader reader = cmd.ExecuteReader())
				{
					if (reader.Read())
					{
						return new ProductLookupResult
						{
							ProductId = Convert.ToInt32(reader["ProductId"]),
							ProductName = reader["ProductName"].ToString()
						};
					}
					else
					{
						return null; 
					}
				}
			}
		}
	}
}

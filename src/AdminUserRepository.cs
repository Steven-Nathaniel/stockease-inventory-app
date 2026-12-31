using System;
using System.Data;
using System.Data.SqlClient;

namespace StockEase
{
    // Namespace ini diseragamkan ke StockEase agar konsisten dengan RootNamespace project.
    internal class AdminUserRepository
    {
        // Connection string menunjuk ke database utama StockEase_Part1.
        // Nilai ini digunakan oleh method repository setiap kali membuka koneksi SQL Server.
        private readonly string connectionString =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=StockEase_Part1;Integrated Security=True";

        // Mengambil daftar user dari database berdasarkan keyword.

        public DataTable GetUsers(string keyword = "")
        {
            // Mengambil data user beserta nama role dari tabel Users dan Roles.
            // Keyword digunakan untuk mencari username, nama lengkap, email, atau role tanpa menyusun SQL mentah dari input user.

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
					SELECT 
						u.userId,
						u.username,
						u.fullName,
						u.email,
						u.roleId,
						r.roleName,
						u.isActive,
						u.createdAt,
						u.lastLogin
					FROM Users u
					INNER JOIN Roles r ON u.roleId = r.roleId
					WHERE 
						@keyword = ''
						OR u.username LIKE '%' + @keyword + '%'
						OR u.fullName LIKE '%' + @keyword + '%'
						OR u.email LIKE '%' + @keyword + '%'
						OR r.roleName LIKE '%' + @keyword + '%'
					ORDER BY u.userId ASC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@keyword", keyword);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable table = new DataTable();
                adapter.Fill(table);

                return table;
            }
        }

        // Mengambil daftar role dari database.

        public DataTable GetRoles()
        {
            // Method repository ini menjadi penghubung antara aplikasi dan database.
            // Query dan parameter diproses di sini agar form tidak berisi detail akses data.

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
					SELECT roleId, roleName
					FROM Roles
					ORDER BY roleId ASC";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable table = new DataTable();
                adapter.Fill(table);

                return table;
            }
        }

        // Mengecek apakah username sudah digunakan oleh user lain.

        public bool IsUsernameExists(string username, int exceptUserId = 0)
        {
            // Method repository ini menjadi penghubung antara aplikasi dan database.
            // Query dan parameter diproses di sini agar form tidak berisi detail akses data.

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
					SELECT COUNT(*)
					FROM Users
					WHERE username = @username
					AND userId <> @exceptUserId";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@exceptUserId", exceptUserId);

                conn.Open();
                int count = Convert.ToInt32(cmd.ExecuteScalar());

                return count > 0;
            }
        }

        // Menambahkan user baru ke tabel Users.

        public void AddUser(string username, string password, string fullName, string email, int roleId, bool isActive)
        {
            // Password diubah menjadi hash sebelum disimpan agar teks password asli tidak masuk ke database.
            // Full name dan email yang kosong dikirim sebagai DBNull.Value agar sesuai dengan kolom database nullable.

            string passwordHash = PasswordHelper.HashPassword(password);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
					INSERT INTO Users 
					(username, passwordHash, fullName, email, roleId, isActive)
					VALUES
					(@username, @passwordHash, @fullName, @email, @roleId, @isActive)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@passwordHash", passwordHash);
                cmd.Parameters.AddWithValue("@fullName", string.IsNullOrWhiteSpace(fullName) ? (object)DBNull.Value : fullName);
                cmd.Parameters.AddWithValue("@email", string.IsNullOrWhiteSpace(email) ? (object)DBNull.Value : email);
                cmd.Parameters.AddWithValue("@roleId", roleId);
                cmd.Parameters.AddWithValue("@isActive", isActive);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Memperbarui data user dan password jika diperlukan.

        public void UpdateUser(int userId, string username, string password, string fullName, string email, int roleId, 
        bool isActive)
        {
            /*
             Method UpdateUser digunakan untuk memperbarui data user pada tabel Users.

             Data yang diperbarui meliputi username, fullName, email, roleId, dan isActive.
             Password diproses secara khusus karena password tidak boleh disimpan dalam
             bentuk teks biasa, melainkan diubah terlebih dahulu menjadi hash.

             Parameter password bersifat opsional dalam proses update.
             Jika password kosong, sistem hanya memperbarui data profil user dan tetap
             mempertahankan passwordHash lama. Jika password diisi, sistem akan membuat
             passwordHash baru menggunakan PasswordHelper.HashPassword().
            */

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query;
                /*
                 Kondisi ini membedakan dua jenis update:
                 1. Update user tanpa mengganti password.
                 2. Update user sekaligus mengganti password.
                 Jika password kosong, kolom passwordHash tidak dimasukkan ke query UPDATE
                 agar password lama tetap tersimpan dan user masih bisa login.
                */
                if (string.IsNullOrWhiteSpace(password))
                {
                    query = @" UPDATE Users
                SET 
                    username = @username, fullName = @fullName,
                    email = @email, roleId = @roleId,
                    isActive = @isActive
                WHERE userId = @userId";
                }
                else
                {
                    /*
                     Jika password baru diisi, query juga memperbarui kolom passwordHash.
                     Nilai passwordHash tidak berasal langsung dari input password,
                     tetapi dari hasil hashing agar data password lebih aman.
                    */
                    query = @"
                UPDATE Users
                SET 
                    username = @username,
                    passwordHash = @passwordHash,
                    fullName = @fullName,
                    email = @email,
                    roleId = @roleId,
                    isActive = @isActive
                WHERE userId = @userId";
                }
                /*
                 SqlCommand digunakan untuk menjalankan query UPDATE ke database.
                 Query menggunakan parameter seperti @username dan @userId agar nilai
                 input tidak digabung langsung ke string SQL.
                */
                SqlCommand cmd = new SqlCommand(query, conn);
                /*
                 Parameterized query digunakan untuk mengirim data ke SQL Server.
                 Cara ini membantu menjaga tipe data parameter dan mengurangi risiko
                 SQL Injection dibandingkan menyusun query dengan penggabungan string.

                 userId digunakan pada klausa WHERE agar update hanya diterapkan pada
                 satu user yang dipilih, bukan seluruh data pada tabel Users.
                */
                cmd.Parameters.AddWithValue("@userId", userId);
                cmd.Parameters.AddWithValue("@username", username);

                /*
                 fullName dan email boleh kosong.
                 Jika input kosong, nilai yang dikirim ke database adalah DBNull.Value,
                 bukan string kosong. Hal ini sesuai dengan cara SQL Server menyimpan
                 nilai kosong/null pada kolom database.
                */
                cmd.Parameters.AddWithValue("@fullName",
                    string.IsNullOrWhiteSpace(fullName) ? (object)DBNull.Value : fullName);

                cmd.Parameters.AddWithValue("@email",
                    string.IsNullOrWhiteSpace(email) ? (object)DBNull.Value : email);

                /*
                 roleId menentukan hak akses user di aplikasi.
                 isActive menentukan apakah akun user masih aktif dan dapat digunakan.
                */
                cmd.Parameters.AddWithValue("@roleId", roleId);
                cmd.Parameters.AddWithValue("@isActive", isActive);

                /*
                 Parameter passwordHash hanya ditambahkan jika password baru diisi.
                 PasswordHelper.HashPassword() digunakan untuk mengubah password menjadi
                 hash sebelum disimpan ke database.
                */
                if (!string.IsNullOrWhiteSpace(password))
                {
                    cmd.Parameters.AddWithValue("@passwordHash", PasswordHelper.HashPassword(password));
                }

                /*
                 Koneksi database dibuka sebelum query dijalankan.
                 ExecuteNonQuery digunakan karena query UPDATE tidak mengembalikan tabel,
                 tetapi hanya menjalankan perubahan data pada database.
                */
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Menghapus user berdasarkan ID.
        public void DeleteUser(int userId)
        {
            // Method repository ini menjadi penghubung antara aplikasi dan database.
            // Query dan parameter diproses di sini agar form tidak berisi detail akses data.

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Users WHERE userId = @userId";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@userId", userId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Mengubah status aktif atau nonaktif user.

        public void SetUserActiveStatus(int userId, bool isActive)
        {
            // Method repository ini menjadi penghubung antara aplikasi dan database.
            // Query dan parameter diproses di sini agar form tidak berisi detail akses data.

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
					UPDATE Users
					SET isActive = @isActive
					WHERE userId = @userId";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@userId", userId);
                cmd.Parameters.AddWithValue("@isActive", isActive);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
using System;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace StockEase
{
    // Namespace ini diseragamkan ke StockEase agar konsisten dengan RootNamespace project.
    public static class UserSession
    {
        public static int UserId { get; set; }
        public static string Username { get; set; }
        public static string FullName { get; set; }
        public static string Email { get; set; }
        public static int RoleId { get; set; }
        public static string RoleName { get; set; }

        // Mengosongkan data session user setelah logout.

        public static void Clear()
        {
            // Bagian ini menangani autentikasi dan data session user.
            // Data user yang valid akan dipakai oleh form utama untuk menentukan hak akses.

            UserId = 0;
            Username = null;
            FullName = null;
            Email = null;
            RoleId = 0;
            RoleName = null;
        }
    }

    // Class ini berisi logika utama untuk PasswordHelper.

    public static class PasswordHelper
    {
        // Mengubah password menjadi hash SHA256.
        public static string HashPassword(string password)
        {
            // Bagian ini menangani autentikasi dan data session user.
            // Data user yang valid akan dipakai oleh form utama untuk menentukan hak akses.

            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();

                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }

                return builder.ToString();
            }
        }
    }

    // Class ini berisi logika utama untuk loginService.

    internal class loginService
    {
        // Connection string menunjuk ke database utama StockEase_Part1.
        // Nilai ini digunakan oleh method repository setiap kali membuka koneksi SQL Server.
        private readonly string connectionString =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=StockEase_Part1;Integrated Security=True";

        // Memvalidasi username dan password terhadap data user di database.

        public User Login(string username, string password)
        {
            // Mencari user berdasarkan username yang dimasukkan pada form login.
            // Password input di-hash terlebih dahulu lalu dibandingkan dengan passwordHash di database.

            string passwordHash = PasswordHelper.HashPassword(password);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT 
                        u.userId,
                        u.username,
                        u.passwordHash,
                        u.fullName,
                        u.email,
                        u.roleId,
                        u.isActive,
                        u.createdAt,
                        u.lastLogin,
                        r.roleName
                    FROM Users u
                    INNER JOIN Roles r ON u.roleId = r.roleId
                    WHERE u.username = @username
                    AND u.passwordHash = @passwordHash
                    AND u.isActive = 1";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@passwordHash", passwordHash);

                conn.Open();

                User loggedInUser = null;
                int loggedInUserId = 0;

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int userId = Convert.ToInt32(reader["userId"]);
                        string dbUsername = reader["username"].ToString();
                        string dbPasswordHash = reader["passwordHash"].ToString();
                        string fullName = reader["fullName"].ToString();
                        string email = reader["email"].ToString();
                        int roleId = Convert.ToInt32(reader["roleId"]);
                        bool isActive = Convert.ToBoolean(reader["isActive"]);
                        DateTime createdAt = Convert.ToDateTime(reader["createdAt"]);

                        DateTime? lastLogin = null;
                        if (reader["lastLogin"] != DBNull.Value)
                        {
                            lastLogin = Convert.ToDateTime(reader["lastLogin"]);
                        }

                        string roleName = reader["roleName"].ToString();

                        UserSession.UserId = userId;
                        UserSession.Username = dbUsername;
                        UserSession.FullName = fullName;
                        UserSession.Email = email;
                        UserSession.RoleId = roleId;
                        UserSession.RoleName = roleName;

                        loggedInUser = CreateUserByRole(
                            userId,
                            dbUsername,
                            dbPasswordHash,
                            fullName,
                            email,
                            roleId,
                            isActive,
                            createdAt,
                            lastLogin
                        );

                        loggedInUserId = userId;
                    }
                }

                if (loggedInUser != null)
                {
                    UpdateLastLogin(conn, loggedInUserId);
                    return loggedInUser;
                }
            }

            return null;
        }

        // Membentuk objek user sesuai roleId dari database.

        private User CreateUserByRole(
    int userId,
    string username,
    string passwordHash,
    string fullName,
    string email,
    int roleId,
    bool isActive,
    DateTime createdAt,
    DateTime? lastLogin)
        {
            // Membentuk objek turunan User berdasarkan roleId dari database.
            // Objek role yang berbeda digunakan untuk menentukan izin menu setelah login berhasil.

            switch (roleId)
            {
                case 1:
                    return new Admin(userId, username, passwordHash, fullName, email, roleId, isActive, createdAt, lastLogin);

                case 2:
                    return new Owner(userId, username, passwordHash, fullName, email, roleId, isActive, createdAt, lastLogin);

                case 3:
                    return new Staff(userId, username, passwordHash, fullName, email, roleId, isActive, createdAt, lastLogin);

                default:
                    return new User(userId, username, passwordHash, fullName, email, roleId, isActive, createdAt, lastLogin);
            }
        }

        // Memperbarui waktu login terakhir user.

        private void UpdateLastLogin(SqlConnection conn, int userId)
        {
            // Memperbarui kolom lastLogin setelah autentikasi berhasil.
            // Informasi ini dapat dipakai admin untuk melihat aktivitas login terakhir user.

            string query = @"
                UPDATE Users
                SET lastLogin = GETDATE()
                WHERE userId = @userId";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@userId", userId);
            cmd.ExecuteNonQuery();
        }
    }
}
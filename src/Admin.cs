using System;

namespace StockEase
{
    // Namespace ini diseragamkan ke StockEase agar konsisten dengan RootNamespace project.
	internal class Admin : User
	{
		// Constructor Admin meneruskan data user ke base class User agar permission admin dapat diterapkan.
		public Admin(int userId, string username, string passwordHash, string fullName, string email, 
        int roleId, bool isActive, DateTime createdAt, DateTime? lastLogin) : 
			base(userId, username, passwordHash, fullName, email, roleId, isActive, createdAt, lastLogin)
		{
            // Class role ini mewakili jenis user tertentu di aplikasi.
            // Permission yang dikembalikan akan menentukan menu yang boleh diakses pada MainForm.
            UserId = userId;
            UserName = username;
            FullName = fullName;
            EmailAddress = email;
            RoleId = roleId;
            IsActive = isActive;
            CreatedAt = createdAt;
            LastLogin = lastLogin;
        }
        // Mengembalikan daftar izin menu sesuai role user dan use case.
        public override MenuPermission GetMenuPermission()
        {
            // Mengembalikan konfigurasi izin menu untuk role ini.
            // Nilai true/false pada setiap properti menentukan menu yang tampil di MainForm.
            return new MenuPermission
            {
                CanViewDashboard = false,
                CanViewProductList = false,
                CanEditProduct = false,
                CanFilterProduct = false,
                CanCreateStockMutation = false,
                CanViewStockMutationList = false,
                CanViewReport = false,
                CanExportReport = false,
                CanManageUser = true,
                CanLogout = true,
                CanExit = true,
                CanViewAbout = true
            };
        }
    }
}
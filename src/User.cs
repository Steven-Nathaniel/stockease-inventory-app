using System;

namespace StockEase
{
    // Merupakan Base class untuk Admin, Staff, dan Owner
	internal class User
	{
        //Field dibuat private sebagai implementasi Encapsulation
		private int userId;
		private string username;
		private string passwordHash;
		private string fullName;
		private string email;
		private int roleId;
		private bool isActive;
		private DateTime createdAt;
		private DateTime? lastLogin;

		// Constructor user menyimpan data akun, role, status aktif, serta waktu
        // pembuatan dan login terakhir.

		public User(int userId, string username, string passwordHash, string fullName,
        string email, int roleId, bool isActive, DateTime createdAt, 
        DateTime? lastLogin)
		{
		    // Constructor/model ini menyimpan nilai dari database atau form ke
            // property objek.
		    // Objek tersebut dipakai agar data dapat dipindahkan antar form dan
            // repository dengan struktur jelas.
		    UserId = userId;
			UserName = username;
			Password = passwordHash;
			FullName = fullName;
            EmailAddress = email;
			RoleId = roleId;
			IsActive = isActive;
			CreatedAt = createdAt;
			LastLogin = lastLogin;
        }
        //Getter dan Setter sebagai implementasi Encapsulation
        public int UserId
		{
			get { return userId; }
			set { userId = value; }
		}
		public string UserName
		{
			get { return username; }
			set { username = value; }
		}
		public string Password
		{
			get { return passwordHash; }
			set { passwordHash = value; }
		}

		public string FullName
		{
			get { return fullName; }
			set { fullName = value; }
		}

		public string EmailAddress
		{
			get { return email; }
			set { email = value; }
		}

		public int RoleId
		{
			get { return roleId; }
			set { roleId = value; }
		}

		public bool IsActive
		{
			get { return isActive; }
			set { isActive = value; }
		}

		public DateTime CreatedAt
		{
			get { return createdAt; }
			set { createdAt = value; }
		}

		public DateTime? LastLogin
		{
			get { return lastLogin; }
			set { lastLogin = value; }
		}

        public virtual MenuPermission GetMenuPermission()
        {
            // Hak akses dasar ditentukan dari RoleId agar tetap benar
            // walaupun objek yang dibuat saat login masih berupa User,
            // bukan Admin, Owner, atau Staff.

            switch (RoleId)
            {
                case 1:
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

                case 2:
                    return new MenuPermission
                    {
                        CanViewDashboard = true,
                        CanViewProductList = true,
                        CanEditProduct = true,
                        CanFilterProduct = true,
                        CanCreateStockMutation = true,
                        CanViewStockMutationList = true,
                        CanViewReport = true,
                        CanExportReport = true,
                        CanManageUser = false,
                        CanLogout = true,
                        CanExit = true,
                        CanViewAbout = true
                    };

                case 3:
                    return new MenuPermission
                    {
                        CanViewDashboard = false,
                        CanViewProductList = true,
                        CanEditProduct = true,
                        CanFilterProduct = true,
                        CanCreateStockMutation = true,
                        CanViewStockMutationList = true,
                        CanViewReport = true,
                        CanExportReport = true,
                        CanManageUser = false,
                        CanLogout = true,
                        CanExit = true,
                        CanViewAbout = true
                    };

                default:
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
                        CanManageUser = false,
                        CanLogout = true,
                        CanExit = true,
                        CanViewAbout = true
                    };
            }
        }

    }
}

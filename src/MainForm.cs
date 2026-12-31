using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace StockEase
{
    // Namespace ini diseragamkan ke StockEase agar konsisten dengan RootNamespace project.
    public partial class MainForm : Form
    {
        private readonly string currentRole;
        private User currentUser;

        // Constructor MainForm menyiapkan form utama dan menerima data user yang berhasil login.

        public MainForm()
        {
            // Constructor kosong disediakan agar Designer dapat membuka MainForm tanpa membutuhkan objek User.
            // Saat runtime, aplikasi memakai constructor yang menerima data user login.
            // Method ini mengatur alur navigasi utama aplikasi.
            // Akses menu disesuaikan dengan role user yang sedang login.

            InitializeComponent();

            // Label role diberi nilai default agar tidak menampilkan role statis saat form dibuka tanpa data login.
            UpdateRoleLabel();
        }

        // Constructor MainForm menyiapkan form utama dan menerima data user yang berhasil login.

        internal MainForm(User user)
        {
            // Constructor runtime menerima objek User hasil login.
            // Role dari user dipakai untuk menerapkan hak akses menu pada form utama.
            // Method ini mengatur alur navigasi utama aplikasi.
            // Akses menu disesuaikan dengan role user yang sedang login.

            InitializeComponent();

            currentUser = user ?? throw new ArgumentNullException(nameof(user));
            currentRole = GetRoleNameFromRoleId(user.RoleId);

            // Menampilkan role berdasarkan user yang berhasil login, bukan dari teks statis di Designer.
            UpdateRoleLabel();
            ApplyRolePermissions();
        }

        // Memperbarui label role pada header sesuai data user yang sedang login.

        private void UpdateRoleLabel()
        {
            // Mengubah label role pada header sesuai RoleId user login.

            if (currentUser == null)
            {
                lblRoleInfo.Text = "Role: -";
                return;
            }

            lblRoleInfo.Text = "Role: " + GetRoleNameFromRoleId(currentUser.RoleId);
        }

        private void HideAllMenuItems()
        {
            // Menyembunyikan semua menu ketika data user belum tersedia.

            dashboardToolStripMenuItem.Visible = false;

            productToolStripMenuItem.Visible = false;
            productListToolStripMenuItem.Visible = false;

            stockToolStripMenuItem.Visible = false;
            stockMutationToolStripMenuItem.Visible = false;
            stockMutationListToolStripMenuItem.Visible = false;

            reportToolStripMenuItem.Visible = false;
            exportReportToolStripMenuItem.Visible = false;

            userManagementToolStripMenuItem.Visible = false;
            manageUserToolStripMenuItem.Visible = false;

            accountToolStripMenuItem.Visible = false;
            logoutToolStripMenuItem.Visible = false;
            exitToolStripMenuItem.Visible = false;

            helpToolStripMenuItem.Visible = false;
            aboutToolStripMenuItem.Visible = false;
        }

        // Mengatur posisi label role agar tetap rata kanan walaupun teks role lebih panjang.

        private void AlignRoleLabelToRight()
        {
            // Label memakai AutoSize, sehingga posisi X perlu dihitung ulang setelah teks berubah.
            // Perhitungan ini mencegah label keluar dari sisi kanan panel saat role berubah menjadi Admin, Owner, atau Staff.

            if (lblRoleInfo == null || panelTopBar == null)
            {
                return;
            }

            const int rightMargin = 20;
            int x = panelTopBar.ClientSize.Width - lblRoleInfo.Width - rightMargin;
            int y = (panelTopBar.ClientSize.Height - lblRoleInfo.Height) / 2;

            lblRoleInfo.Location = new Point(Math.Max(0, x), Math.Max(0, y));
        }

        // Menjaga posisi label role saat ukuran MainForm berubah.

      
        private string GetRoleNameFromRoleId(int roleId)
        {
            // Method ini mengatur alur navigasi utama aplikasi.
            // Akses menu disesuaikan dengan role user yang sedang login.

            switch (roleId)
            {
                case 1:
                    return "Admin";

                case 2:
                    return "Owner";

                case 3:
                    return "Staff";

                default:
                    return "Unknown";
            }
        }

        // Menangani proses awal saat MainForm dibuka.

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Method ini mengatur alur navigasi utama aplikasi.
            // Akses menu disesuaikan dengan role user yang sedang login.

            UpdateRoleLabel();
            ApplyRolePermissions();
            OpenDefaultFormByRole();
        }

        // Mengecek apakah role user saat ini sama dengan role yang dibutuhkan oleh menu tertentu.

  
        private MenuPermission GetPermissionByRoleId(int roleId)
        {
            // Mapping hak akses berdasarkan RoleId:
            // RoleId 1 = Admin
            // RoleId 2 = Owner
            // RoleId 3 = Staff

            switch (roleId)
            {
                case 1:
                    // Admin hanya boleh membuka User Management, Account, dan Help.
                    return new MenuPermission
                    {
                        CanViewDashboard = false,
                        CanViewProductList = false,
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
                    // Owner boleh membuka Dashboard, Product List, Stock Mutation,
                    // Stock Mutation List, Export Report, Account, dan Help.
                    return new MenuPermission
                    {
                        CanViewDashboard = true,
                        CanViewProductList = true,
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
                    // Staff boleh membuka Product List, Stock Mutation,
                    // Stock Mutation List, Export Report, Account, dan Help.
                    return new MenuPermission
                    {
                        CanViewDashboard = false,
                        CanViewProductList = true,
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
                    // Role tidak dikenali tidak diberi akses menu fitur.
                    return new MenuPermission
                    {
                        CanViewDashboard = false,
                        CanViewProductList = false,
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

        private void ApplyRolePermissions()
        {
            // Method ini memaksa ulang seluruh menu berdasarkan RoleId user login.
            // Permission tidak lagi bergantung pada Visible lama dari Designer,
            // sehingga menu Product, Stock, Report, dan Dashboard tidak muncul pada Admin.

            if (currentUser == null)
            {
                HideAllMenuItems();
                return;
            }

            MenuPermission permission = GetPermissionByRoleId(currentUser.RoleId);

            dashboardToolStripMenuItem.Visible = permission.CanViewDashboard;

            productListToolStripMenuItem.Visible = permission.CanViewProductList;
            productToolStripMenuItem.Visible = permission.CanViewProductList;

            stockMutationToolStripMenuItem.Visible = permission.CanCreateStockMutation;
            stockMutationListToolStripMenuItem.Visible = permission.CanViewStockMutationList;

            stockToolStripMenuItem.Visible =
                permission.CanCreateStockMutation ||
                permission.CanViewStockMutationList;

            exportReportToolStripMenuItem.Visible = permission.CanExportReport;
            reportToolStripMenuItem.Visible = permission.CanExportReport;

            manageUserToolStripMenuItem.Visible = permission.CanManageUser;
            userManagementToolStripMenuItem.Visible = permission.CanManageUser;

            logoutToolStripMenuItem.Visible = permission.CanLogout;
            exitToolStripMenuItem.Visible = permission.CanExit;

            accountToolStripMenuItem.Visible =
                permission.CanLogout ||
                permission.CanExit;

            aboutToolStripMenuItem.Visible = permission.CanViewAbout;
            helpToolStripMenuItem.Visible = permission.CanViewAbout;

            menuStripMain.Visible = true;
            menuStripMain.Enabled = true;

            // Mencegah menu dari child form MDI ikut merge ke menu utama.
            // Ini membantu menghindari menu lama tetap tampil saat child form terbuka.
            menuStripMain.AllowMerge = false;

            menuStripMain.PerformLayout();
            menuStripMain.Refresh();
        }

        private void OpenDefaultFormByRole()
        {
            // Menutup semua child form yang mungkin sudah terbuka.
            // Ini mencegah Dashboard tetap muncul ketika user login sebagai Admin.

            foreach (Form child in this.MdiChildren)
            {
                child.Close();
            }

            if (currentUser == null)
            {
                return;
            }

            switch (currentUser.RoleId)
            {
                case 1:
                    // Admin diarahkan ke User Management.
                    OpenSingleChild<UserManagementForm>();
                    break;

                case 2:
                    // Owner diarahkan ke Dashboard.
                    OpenSingleChild<DashboardForm>();
                    break;

                case 3:
                    // Staff diarahkan ke Product List.
                    OpenSingleChild<ProductListForm>();
                    break;

                default:
                    MessageBox.Show(
                        "Role user tidak dikenali. Silakan cek RoleId pada database.",
                        "Role Tidak Valid",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    break;
            }
        }

        // Membuka form anak baru di dalam MDI parent.
        private void OpenChild<T>() where T : Form, new()
        {
            // Method ini mengatur alur navigasi utama aplikasi.
            // Akses menu disesuaikan dengan role user yang sedang login.

            //Form existingForm = this.MdiChildren.FirstOrDefault(f => f is T);

            //if (existingForm != null)
            //{
            //   existingForm.Activate();
            //   return;
            //}

            T form = new T();

            form.MdiParent = this;
            form.FormBorderStyle = FormBorderStyle.Sizable;
            form.WindowState = FormWindowState.Normal;
            form.Size = new Size(800, 500);

            form.Show();

            //versi lama
            //Form existingForm = this.MdiChildren.FirstOrDefault(f => f is T); 
            
            //if (existingForm != null) 
            //{ 
            //   existingForm.Activate(); 
            //   return; 
            //}

            //foreach (Form child in this.MdiChildren) 
            //{ 
            //   child.Close(); 
            //}

            //T form = new T 
            //{ 
            //   MdiParent = this, 
            //   FormBorderStyle = FormBorderStyle.None, 
            //   Dock = DockStyle.Fill, 
            //   WindowState = FormWindowState.Maximized 
            //}; 

            //form.Show();
        }

        // Membuka satu form anak dan menutup form anak lain yang sedang aktif.
        private void OpenSingleChild<T>() where T : Form, new()
        {
            // Method ini mengatur alur navigasi utama aplikasi.
            // Akses menu disesuaikan dengan role user yang sedang login.

            Form existingForm = this.MdiChildren.FirstOrDefault(f => f is T);

            //if (existingForm != null)
            //{
            //   existingForm.Activate();
            //   return;
            //}

            //T form = new T();

            //form.MdiParent = this;
            //form.FormBorderStyle = FormBorderStyle.Sizable;
            //form.WindowState = FormWindowState.Normal;
            //form.Size = new Size(800, 500);

            //form.Show();

            //versi lama
            //Form existingForm = this.MdiChildren.FirstOrDefault(f => f is T);

            if (existingForm != null)
            {
                existingForm.Activate();
                return;
            }

            foreach (Form child in this.MdiChildren)
            {
                child.Close();
            }

            T form = new T
            {
                MdiParent = this,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill,
                WindowState = FormWindowState.Maximized
            };

            form.Show();
        }

        // Menangani event dashboardToolStripMenuItem_Click dari kontrol UI.

        private void dashboardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Method ini mengatur alur navigasi utama aplikasi.
            // Akses menu disesuaikan dengan role user yang sedang login.

            OpenSingleChild<DashboardForm>();
        }

        // Menangani event productListToolStripMenuItem_Click dari kontrol UI.

        private void productListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Method ini mengatur alur navigasi utama aplikasi.
            // Akses menu disesuaikan dengan role user yang sedang login.

            OpenSingleChild<ProductListForm>();
        }

        // Menangani event productEditorToolStripMenuItem_Click dari kontrol UI.

        private void productEditorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Method ini mengatur alur navigasi utama aplikasi.
            // Akses menu disesuaikan dengan role user yang sedang login.

            OpenChild<ProductEditorForm>();
            //using (ProductEditorForm form = new ProductEditorForm())
            //{
            //   form.StartPosition = FormStartPosition.CenterParent;
            //   form.ShowDialog(this);
            //}
        }

        // Menangani event productFilterToolStripMenuItem_Click dari kontrol UI.

        private void productFilterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Method ini mengatur alur navigasi utama aplikasi.
            // Akses menu disesuaikan dengan role user yang sedang login.

            OpenChild<ProductFilterForm>();
        }

        // Menangani event stockMutationToolStripMenuItem_Click dari kontrol UI.

        private void stockMutationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Method ini mengatur alur navigasi utama aplikasi.
            // Akses menu disesuaikan dengan role user yang sedang login.

            OpenSingleChild<StockMutationForm>();
        }

        // Menangani event stockMutationListToolStripMenuItem_Click dari kontrol UI.

        private void stockMutationListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Method ini mengatur alur navigasi utama aplikasi.
            // Akses menu disesuaikan dengan role user yang sedang login.

            OpenSingleChild<StockMutationListForm>();
        }

        // Menangani event exportReportToolStripMenuItem_Click dari kontrol UI.

        private void exportReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Method ini mengatur alur navigasi utama aplikasi.
            // Akses menu disesuaikan dengan role user yang sedang login.

            OpenSingleChild<ReportExportForm>();
        }

        //private void productEditorToolStripMenuItem_Click(object sender, EventArgs e)
        //{

        //}

        // Menangani event manageUserToolStripMenuItem_Click dari kontrol UI.

        private void manageUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Method ini mengatur alur navigasi utama aplikasi.
            // Akses menu disesuaikan dengan role user yang sedang login.

            OpenSingleChild<UserManagementForm>();
        }

        // Menangani event logoutToolStripMenuItem_Click dari kontrol UI.

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Mengosongkan session user lalu mengembalikan aplikasi ke LoginForm.
            // Form utama disembunyikan agar user harus login ulang sebelum mengakses menu.

            DialogResult result = MessageBox.Show(
                "Yakin ingin logout?",
                "Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                LoginForm loginForm = new LoginForm();
                loginForm.Show();

                this.Close();
            }
        }

        // Menangani event exitToolStripMenuItem_Click dari kontrol UI.

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Method ini mengatur alur navigasi utama aplikasi.
            // Akses menu disesuaikan dengan role user yang sedang login.

            Application.Exit();
        }

        // Menangani event aboutToolStripMenuItem_Click dari kontrol UI.

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Method ini mengatur alur navigasi utama aplikasi.
            // Akses menu disesuaikan dengan role user yang sedang login.

            MessageBox.Show(
                "StockEase\nInventory Management Desktop App\nUsing MDI + MenuStrip",
                "About",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
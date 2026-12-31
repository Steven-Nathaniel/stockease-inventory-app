using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace StockEase
{
    // Namespace ini diseragamkan ke StockEase agar konsisten dengan RootNamespace project.
    public partial class UserManagementForm : Form
    {
        private readonly AdminUserRepository userRepository = new AdminUserRepository();

        // Constructor UserManagementForm menyiapkan tampilan manajemen user untuk admin.

        public UserManagementForm()
        {
            // Method form ini menangani interaksi user pada tampilan WinForms.
            // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

            InitializeComponent();
        }

        // Menangani proses awal saat UserManagementForm dibuka.

        private void UserManagementForm_Load(object sender, EventArgs e)
        {
            // Method form ini menangani interaksi user pada tampilan WinForms.
            // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

            LoadUsers();
        }

        // Memuat data user ke DataGridView.

        private void LoadUsers()
        {
            // Mengambil daftar user dari repository berdasarkan keyword pencarian.
            // Data hasil pencarian langsung dipasang ke DataGridView untuk ditampilkan ke admin.

            string keyword = txtKeyword.Text.Trim();
            DataTable users = userRepository.GetUsers(keyword);

            dgvUsers.DataSource = users;
            FormatGrid();

            lblTotalData.Text = $"Total User: {users.Rows.Count}";
        }

        // Mengatur tampilan kolom DataGridView user.

        private void FormatGrid()
        {
            // Mengatur tampilan kolom user agar informasi penting mudah dibaca.
            // Kolom ID tetap tersedia sebagai referensi internal untuk proses edit, hapus, dan aktivasi.

            if (dgvUsers.Columns.Count == 0)
                return;

            dgvUsers.Columns["userId"].HeaderText = "ID";
            dgvUsers.Columns["username"].HeaderText = "Username";
            dgvUsers.Columns["fullName"].HeaderText = "Nama Lengkap";
            dgvUsers.Columns["email"].HeaderText = "Email";
            dgvUsers.Columns["roleName"].HeaderText = "Role";
            dgvUsers.Columns["isActive"].HeaderText = "Aktif";
            dgvUsers.Columns["createdAt"].HeaderText = "Dibuat";
            dgvUsers.Columns["lastLogin"].HeaderText = "Login Terakhir";

            dgvUsers.Columns["roleId"].Visible = false;

            dgvUsers.Columns["userId"].Width = 50;
            dgvUsers.Columns["username"].Width = 120;
            dgvUsers.Columns["fullName"].Width = 160;
            dgvUsers.Columns["email"].Width = 180;
            dgvUsers.Columns["roleName"].Width = 120;
            dgvUsers.Columns["isActive"].Width = 70;
        }

        // Mengambil userId dari baris yang sedang dipilih.

        private int GetSelectedUserId()
        {
            // Mengambil userId dari baris aktif pada DataGridView.
            // Validasi baris dipakai agar aksi tidak berjalan ketika belum ada user yang dipilih.

            if (dgvUsers.CurrentRow == null)
                return 0;

            return Convert.ToInt32(dgvUsers.CurrentRow.Cells["userId"].Value);
        }

        // Mengambil username dari baris yang sedang dipilih.

        private string GetSelectedUsername()
        {
            // Method form ini menangani interaksi user pada tampilan WinForms.
            // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

            if (dgvUsers.CurrentRow == null)
                return string.Empty;

            return dgvUsers.CurrentRow.Cells["username"].Value.ToString();
        }

        // Menangani event btnSearch_Click dari kontrol UI.

        private void btnSearch_Click(object sender, EventArgs e)
        {
            // Method form ini menangani interaksi user pada tampilan WinForms.
            // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

            LoadUsers();
        }

        // Menangani event btnRefresh_Click dari kontrol UI.

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            // Method form ini menangani interaksi user pada tampilan WinForms.
            // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

            txtKeyword.Clear();
            LoadUsers();
        }

        // Menangani event btnAdd_Click dari kontrol UI.

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Method form ini menangani interaksi user pada tampilan WinForms.
            // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

            using (UserEditorForm form = new UserEditorForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadUsers();
                }
            }
        }

        // Menangani event btnEdit_Click dari kontrol UI.

        private void btnEdit_Click(object sender, EventArgs e)
        {
            // Method form ini menangani interaksi user pada tampilan WinForms.
            // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

            if (dgvUsers.CurrentRow == null)
            {
                MessageBox.Show("Pilih user yang ingin diedit.", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int userId = Convert.ToInt32(dgvUsers.CurrentRow.Cells["userId"].Value);
            string username = dgvUsers.CurrentRow.Cells["username"].Value.ToString();
            string fullName = dgvUsers.CurrentRow.Cells["fullName"].Value == DBNull.Value ? "" : dgvUsers.CurrentRow.Cells["fullName"].Value.ToString();
            string email = dgvUsers.CurrentRow.Cells["email"].Value == DBNull.Value ? "" : dgvUsers.CurrentRow.Cells["email"].Value.ToString();
            int roleId = Convert.ToInt32(dgvUsers.CurrentRow.Cells["roleId"].Value);
            bool isActive = Convert.ToBoolean(dgvUsers.CurrentRow.Cells["isActive"].Value);

            using (UserEditorForm form = new UserEditorForm(userId, username, fullName, email, roleId, isActive))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadUsers();
                }
            }
        }

        // Menangani event btnDelete_Click dari kontrol UI.

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Method form ini menangani interaksi user pada tampilan WinForms.
            // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

            int userId = GetSelectedUserId();

            if (userId == 0)
            {
                MessageBox.Show("Pilih user yang ingin dihapus.", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (userId == UserSession.UserId)
            {
                MessageBox.Show("User yang sedang login tidak boleh dihapus.", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string username = GetSelectedUsername();

            DialogResult result = MessageBox.Show(
                $"Yakin ingin menghapus user '{username}'?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                userRepository.DeleteUser(userId);
                LoadUsers();

                MessageBox.Show("User berhasil dihapus.", "Informasi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Menangani event btnActivate_Click dari kontrol UI.

        private void btnActivate_Click(object sender, EventArgs e)
        {
            // Method form ini menangani interaksi user pada tampilan WinForms.
            // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

            int userId = GetSelectedUserId();

            if (userId == 0)
            {
                MessageBox.Show("Pilih user terlebih dahulu.", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            userRepository.SetUserActiveStatus(userId, true);
            LoadUsers();
        }

        // Menangani event btnDeactivate_Click dari kontrol UI.

        private void btnDeactivate_Click(object sender, EventArgs e)
        {
            // Method form ini menangani interaksi user pada tampilan WinForms.
            // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

            int userId = GetSelectedUserId();

            if (userId == 0)
            {
                MessageBox.Show("Pilih user terlebih dahulu.", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (userId == UserSession.UserId)
            {
                MessageBox.Show("User yang sedang login tidak boleh dinonaktifkan.", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            userRepository.SetUserActiveStatus(userId, false);
            LoadUsers();
        }

        // Menangani event txtKeyword_KeyDown dari kontrol UI.

        private void txtKeyword_KeyDown(object sender, KeyEventArgs e)
        {
            // Method form ini menangani interaksi user pada tampilan WinForms.
            // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

            if (e.KeyCode == Keys.Enter)
            {
                LoadUsers();
                e.SuppressKeyPress = true;
            }
        }
    }
}
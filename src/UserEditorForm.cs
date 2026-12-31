using System;
using System.Data;
using System.Windows.Forms;

namespace StockEase
{
    // Namespace ini diseragamkan ke StockEase agar konsisten dengan RootNamespace project.
    public partial class UserEditorForm : Form
    {
        private readonly AdminUserRepository userRepository = new AdminUserRepository();

        private bool isEditMode = false;
        private int editingUserId = 0;

        // Constructor UserEditorForm menyiapkan form tambah/edit user dan daftar role yang tersedia.

        public UserEditorForm()
        {
            // Constructor kosong dipakai untuk menambahkan user baru.
            // Daftar role akan dimuat agar combobox role langsung tersedia.
            // Method form ini menangani interaksi user pada tampilan WinForms.
            // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

            InitializeComponent();
            LoadRoles();

            this.Text = "Tambah User";
            lblTitle.Text = "Tambah User";
            chkIsActive.Checked = true;
            lblPasswordInfo.Text = "Password wajib diisi untuk user baru.";
        }

        // Constructor UserEditorForm menyiapkan form tambah/edit user dan daftar role yang tersedia.

        public UserEditorForm(int userId, string username, string fullName, string email, int roleId, bool isActive)
            : this()
        {
            // Constructor ini dipakai untuk mode edit user.
            // Nilai user yang dipilih dari grid dimasukkan ke kontrol input agar dapat diperbarui.
            // Method form ini menangani interaksi user pada tampilan WinForms.
            // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

            isEditMode = true;
            editingUserId = userId;

            this.Text = "Edit User";
            lblTitle.Text = "Edit User";

            txtUsername.Text = username;
            txtFullName.Text = fullName;
            txtEmail.Text = email;
            cmbRole.SelectedValue = roleId;
            chkIsActive.Checked = isActive;

            txtPassword.Clear();
            lblPasswordInfo.Text = "Kosongkan password jika tidak ingin mengubah password.";
        }

        // Memuat daftar role ke combobox.

        private void LoadRoles()
        {
            // Method form ini menangani interaksi user pada tampilan WinForms.
            // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

            DataTable roles = userRepository.GetRoles();

            cmbRole.DataSource = roles;
            cmbRole.DisplayMember = "roleName";
            cmbRole.ValueMember = "roleId";
        }

        // Menangani event btnSave_Click dari kontrol UI.

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Method form ini menangani interaksi user pada tampilan WinForms.
            // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Username wajib diisi.", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (!isEditMode && string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Password wajib diisi untuk user baru.", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            if (cmbRole.SelectedValue == null)
            {
                MessageBox.Show("Role wajib dipilih.", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbRole.Focus();
                return;
            }

            if (userRepository.IsUsernameExists(username, editingUserId))
            {
                MessageBox.Show("Username sudah digunakan. Gunakan username lain.", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            int roleId = Convert.ToInt32(cmbRole.SelectedValue);
            bool isActive = chkIsActive.Checked;

            if (isEditMode)
            {
                userRepository.UpdateUser(editingUserId, username, password, fullName, email, roleId, isActive);

                MessageBox.Show("User berhasil diperbarui.", "Informasi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                userRepository.AddUser(username, password, fullName, email, roleId, isActive);

                MessageBox.Show("User berhasil ditambahkan.", "Informasi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        // Menangani event btnCancel_Click dari kontrol UI.

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // Method form ini menangani interaksi user pada tampilan WinForms.
            // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
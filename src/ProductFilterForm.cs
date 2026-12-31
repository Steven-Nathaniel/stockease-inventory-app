using System;
using System.Windows.Forms;

namespace StockEase
{
    // Namespace ini diseragamkan ke StockEase agar konsisten dengan RootNamespace project.
    public partial class ProductFilterForm : Form
    {
        public string SelectedCategory { get; set; }
        public string SelectedSortBy { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string SelectedUnit { get; set; }
        public DateTime? SelectedDate { get; set; }

        // Constructor ProductFilterForm menyiapkan pilihan filter produk yang akan dikembalikan ke ProductListForm.

        public ProductFilterForm()
        {
            // Method form ini menangani interaksi user pada tampilan WinForms.
            // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

            InitializeComponent();
        }

        // Menangani proses awal saat ProductFilterForm dibuka.

        private void ProductFilterForm_Load(object sender, EventArgs e)
        {
            // Method form ini menangani interaksi user pada tampilan WinForms.
            // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

            // Populate kategori
            cmbKategori.Items.AddRange(new object[] {
                "Makanan",
                "Minuman",
                "ATK",
                "Elektronik",
                "Kebersihan",
                "Aksesoris",
                "Bahan Baku",
                "Lainnya"
            });

            // Populate sortir
            cmbSortBy.Items.AddRange(new object[] {
                "Harga Tertinggi",
                "Harga Terendah",
                "Nama A-Z",
                "Nama Z-A"
            });

            // Populate unit
            cmbUnit.Items.AddRange(new object[] {
                "Semua Unit",
                "Pcs",
                "Kg",
                "Gram",
                "Liter",
                "ML",
                "Box",
                "Dus",
                "Pak",
                "Meter"
            });
            cmbUnit.SelectedIndex = 0; // Default: Semua Unit

            // Set tanggal default
            dtpTanggal.Value = DateTime.Now;
            chkTanggal.Checked = false;

            // Set textbox placeholder
            txtHargaMin.Text = "";
            txtHargaMax.Text = "";
        }

        // Menangani event btnApply_Click dari kontrol UI.

        private void btnApply_Click(object sender, EventArgs e)
        {
            // Method form ini menangani interaksi user pada tampilan WinForms.
            // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

            SelectedCategory = cmbKategori.SelectedItem?.ToString() ?? "";
            SelectedSortBy = cmbSortBy.SelectedItem?.ToString() ?? "";
            SelectedUnit = cmbUnit.SelectedItem?.ToString() ?? "";
            SelectedDate = chkTanggal.Checked ? (DateTime?)dtpTanggal.Value : null;

            // Parse harga
            MinPrice = string.IsNullOrEmpty(txtHargaMin.Text) ? (decimal?)null : decimal.Parse(txtHargaMin.Text);
            MaxPrice = string.IsNullOrEmpty(txtHargaMax.Text) ? (decimal?)null : decimal.Parse(txtHargaMax.Text);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        // Menangani event btnReset_Click dari kontrol UI.

        private void btnReset_Click(object sender, EventArgs e)
        {
            // Method form ini menangani interaksi user pada tampilan WinForms.
            // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

            cmbKategori.SelectedIndex = -1;
            cmbSortBy.SelectedIndex = -1;
            cmbUnit.SelectedIndex = 0;
            chkTanggal.Checked = false;
            dtpTanggal.Value = DateTime.Now;
            txtHargaMin.Text = "";
            txtHargaMax.Text = "";
        }

        // Menangani event btnCancel_Click dari kontrol UI.

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // Method form ini menangani interaksi user pada tampilan WinForms.
            // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        // Mengaktifkan atau menonaktifkan DateTimePicker sesuai status checkbox filter tanggal.

        private void chkTanggal_CheckedChanged(object sender, EventArgs e)
        {
            // Method form ini menangani interaksi user pada tampilan WinForms.
            // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

            dtpTanggal.Enabled = chkTanggal.Checked;
        }

        // Menangani event txtHargaMin_KeyPress dari kontrol UI.

        private void txtHargaMin_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Method form ini menangani interaksi user pada tampilan WinForms.
            // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

            // Hanya izinkan angka dan backspace
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // Menangani event txtHargaMax_KeyPress dari kontrol UI.

        private void txtHargaMax_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Method form ini menangani interaksi user pada tampilan WinForms.
            // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

            // Hanya izinkan angka dan backspace
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}

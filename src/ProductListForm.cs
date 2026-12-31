using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;
using System.Drawing.Drawing2D;

namespace StockEase
{
    // Namespace ini diseragamkan ke StockEase agar konsisten dengan RootNamespace project.
    public partial class ProductListForm : Form
    {
        // Constructor ProductListForm menyiapkan daftar produk, context menu, dan event pendukung tampilan.
        public ProductListForm()
        {
            // InitializeComponent membangun DataGridView, tombol, panel, dan context menu dari Designer.
            // Setelah kontrol tersedia, event tambahan dapat dikaitkan melalui kode runtime.
            // Method form ini menangani interaksi user pada tampilan WinForms.
            // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

            InitializeComponent();
		}

		// Membuat sudut atas panel menjadi melengkung.

		private void RoundTop(Control ctrl, int radius)
		{
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			GraphicsPath path = new GraphicsPath();
			int d = radius * 2;

			path.AddArc(0, 0, d, d, 180, 90); // kiri atas
			path.AddArc(ctrl.Width - d, 0, d, d, 270, 90); // kanan atas

			path.AddLine(ctrl.Width, radius, ctrl.Width, ctrl.Height);
			path.AddLine(ctrl.Width, ctrl.Height, 0, ctrl.Height);
			path.AddLine(0, ctrl.Height, 0, radius);

			path.CloseFigure();
			ctrl.Region = new Region(path);
		}

		// Membuat sudut bawah panel menjadi melengkung.

		private void RoundBottom(Control ctrl, int radius)
		{
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			GraphicsPath path = new GraphicsPath();
			int d = radius * 2;

			path.AddLine(0, 0, ctrl.Width, 0);
			path.AddLine(ctrl.Width, 0, ctrl.Width, ctrl.Height - radius);

			path.AddArc(ctrl.Width - d, ctrl.Height - d, d, d, 0, 90); // kanan bawah
			path.AddArc(0, ctrl.Height - d, d, d, 90, 90); // kiri bawah

			path.AddLine(0, ctrl.Height - radius, 0, 0);

			path.CloseFigure();
			ctrl.Region = new Region(path);
		}

		// Menangani proses awal saat Form1 dibuka.

		private void Form1_Load(object sender, EventArgs e)
        {
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

            ProductDataRepository handler = new ProductDataRepository();
            LoadData();
			DataGridViewButtonColumn btnMenu = new DataGridViewButtonColumn();
			btnMenu.Text = "⋮"; 
			btnMenu.UseColumnTextForButtonValue = true;
			dgvProducts.Columns.Add(btnMenu);
			dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			btnMenu.Width = 20;
		}

		// Memuat ulang data dari repository ke DataGridView agar tampilan mengikuti data terbaru.

		private void LoadData()
		{
		    // Mengambil data produk aktif dari repository lalu menampilkannya ke DataGridView.
		    // DataGridView menjadi sumber utama untuk aksi edit, detail, filter, dan nonaktifkan produk.

			ProductDataRepository repo = new ProductDataRepository();
			//1. Ambil data terbaru
			DataTable data = repo.Load();
			// 2. Refresh DataGridView secara paksa
			dgvProducts.DataSource = null;
			dgvProducts.DataSource = data;
            // 3. Opsional: Update label total produk (seperti di desain Anda)
            dgvProducts.Rows.Count.ToString();
		}

		// Menangani event btnTambahProduk_Click dari kontrol UI.

		private void btnTambahProduk_Click(object sender, EventArgs e)
        {
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

            ProductEditorForm form = new ProductEditorForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        // Menangani event btnMasukStok_Click dari kontrol UI.

        private void btnMasukStok_Click(object sender, EventArgs e)
        {
            // Method form ini menangani interaksi user pada tampilan WinForms.
            // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			StockMutationForm form = new StockMutationForm();
			form.Show();
		}

        // Menangani event btnKeluarStok_Click dari kontrol UI.

        private void btnKeluarStok_Click(object sender, EventArgs e)
        {
            // Method form ini menangani interaksi user pada tampilan WinForms.
            // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			StockMutationForm form = new StockMutationForm();
			form.Show();
		}

        // Menangani event textBoxCari_TextChanged dari kontrol UI.

        private void textBoxCari_TextChanged(object sender, EventArgs e)
        {

		}

		private void dgvProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			if (e.RowIndex >= 0)
			{
				// Ambil koordinat cell untuk memunculkan menu tepat di bawah tombol
				Rectangle cellRect = dgvProducts.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);

				// Tampilkan ContextMenuStrip di posisi tombol
				cmsOption.Show(dgvProducts, new Point(cellRect.Left, cellRect.Bottom));

				// Opsional: Simpan index baris ke Tag menu agar tahu baris mana yang sedang diproses
				cmsOption.Tag = e.RowIndex;
			}
		}

		// Menangani event cmsOpsi_Opening dari kontrol UI.

		private void cmsOpsi_Opening(object sender, System.ComponentModel.CancelEventArgs e)
		{

		}

		private void hapusToolStripMenuItem_Click(object sender, EventArgs e)
		{
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			// Call instance of handler
			ProductDataRepository handler = new ProductDataRepository();
			// Ambil index baris dari Tag menu
			int rowIndex = (int)cmsOption.Tag;
			var idProduk = dgvProducts.Rows[rowIndex].Cells["productId"].Value;
			// Panggil method delete dengan ID produk yang diambil dari grid
			handler.DeleteProduct(Convert.ToInt32(idProduk));
			// Refresh data setelah delete
			LoadData();
		}

		// Menangani event editToolStripMenuItem_Click dari kontrol UI.

		private void editToolStripMenuItem_Click(object sender, EventArgs e)
		{
		    // Mengambil data dari baris produk yang dipilih pada DataGridView.
		    // Data tersebut dikirim ke ProductEditorForm agar user dapat memperbarui produk yang sama.

			if (dgvProducts.CurrentRow != null)
			{
				// 1. Ambil baris yang dipilih
				var row = (DataRowView)dgvProducts.CurrentRow.DataBoundItem;

				// 2. Ambil ID dari kolom dgvProducts
				int idDipilih = Convert.ToInt32(row["productId"]);

				// 3. Buat objek product dari data di grid 
				Product productToEdit = new Product(
					idDipilih,
					row["productCode"].ToString(),
					row["productName"].ToString(),
					row["categoryId"].ToString(),
					Convert.ToDecimal(row["costPrice"]),
					Convert.ToDecimal(row["sellingPrice"]),
					row["unit"].ToString(),
					row["description"].ToString(),
					Convert.ToBoolean(row["isActive"]),
					Convert.ToDateTime(row["createdDate"]),
					DateTime.Now, // Update tanggal modifikasi
					row["barcode"].ToString()
				);

				// 4. Kirim objek ke Form
				ProductEditorForm form = new ProductEditorForm(productToEdit);

				if (form.ShowDialog() == DialogResult.OK)
				{
					LoadData(); // Refresh grid
				}
			}
		}

		// Menangani event nonAktifkanToolStripMenuItem_Click dari kontrol UI.

		private void nonAktifkanToolStripMenuItem_Click(object sender, EventArgs e)
		{
		    // Memastikan user benar-benar ingin menonaktifkan produk yang dipilih.
		    // Produk tidak langsung dihapus dari database agar histori stok dan mutasi tetap aman.


		}

		private void label1_Click(object sender, EventArgs e)
		{

		}
		private void txtSearch_KeyDown(object sender, KeyEventArgs e)
		{
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			//textBoxCari.KeyDown += txtSearch_KeyDown;
			ProductDataRepository productDataHandler = new ProductDataRepository();
			if (e.KeyCode == Keys.Enter)
			{
				dgvProducts.DataSource =
					productDataHandler.SearchProducts(txtSearch.Text);

				e.SuppressKeyPress = true; // supaya tidak bunyi "ding"
			}
		}

		// Menangani event button1_Click dari kontrol UI.

		private void button1_Click(object sender, EventArgs e)
		{
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			ProductDataRepository productDataHandler = new ProductDataRepository();
			dgvProducts.DataSource = productDataHandler.SearchProducts(txtSearch.Text);
		}

		// Menangani event comboBox1_SelectedIndexChanged dari kontrol UI.

		private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{

		}

		private void txtSearch_KeyDown_1(object sender, KeyEventArgs e)
		{
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			if (e.KeyCode == Keys.Enter)
			{
				LoadData();
				e.SuppressKeyPress = true;
			}
		}

		// Menangani event buttonstrip_Click dari kontrol UI.

		private void buttonstrip_Click(object sender, EventArgs e)
		{
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			ProductFilterForm filterForm = new ProductFilterForm();
			if (filterForm.ShowDialog() == DialogResult.OK)
			{
				ApplyFilter(filterForm.SelectedCategory, filterForm.SelectedSortBy, filterForm.MinPrice, filterForm.MaxPrice, filterForm.SelectedUnit, filterForm.SelectedDate);
			}
		}

		// Menerapkan filter yang dipilih user ke daftar produk.

		private void ApplyFilter(string category, string sortBy, decimal? minPrice, decimal? maxPrice, string unit, DateTime? selectedDate)
		{
		    // Menerapkan filter kategori, harga, unit, tanggal, dan urutan pada data produk.
		    // Filter dilakukan bertahap agar setiap kriteria dapat dikombinasikan sesuai pilihan user.

			ProductDataRepository handler = new ProductDataRepository();
			DataTable filteredData = handler.Load();

			// Build filter conditions
			List<string> filterConditions = new List<string>();

			// Filter berdasarkan kategori
			if (!string.IsNullOrEmpty(category))
			{
				filterConditions.Add($"categoryId = '{category}'");
			}

			// Filter berdasarkan unit
			if (!string.IsNullOrEmpty(unit) && unit != "Semua Unit")
			{
				filterConditions.Add($"unit = '{unit}'");
			}

			// Filter berdasarkan harga minimum
			if (minPrice.HasValue)
			{
				filterConditions.Add($"sellingPrice >= {minPrice.Value}");
			}

			// Filter berdasarkan harga maksimum
			if (maxPrice.HasValue)
			{
				filterConditions.Add($"sellingPrice <= {maxPrice.Value}");
			}

			// Filter berdasarkan tanggal
			if (selectedDate.HasValue)
			{
				string dateFilter = selectedDate.Value.ToString("yyyy-MM-dd");
				filterConditions.Add($"CONVERT(DATE, createdDate) = '{dateFilter}'");
			}

			// Apply all filters
			if (filterConditions.Count > 0)
			{
				string finalFilter = string.Join(" AND ", filterConditions);
				filteredData.DefaultView.RowFilter = finalFilter;
				filteredData = filteredData.DefaultView.ToTable();
			}

			// Urutkan berdasarkan pilihan
			if (!string.IsNullOrEmpty(sortBy))
			{
				if (sortBy == "Harga Tertinggi")
				{
					filteredData.DefaultView.Sort = "sellingPrice DESC";
				}
				else if (sortBy == "Harga Terendah")
				{
					filteredData.DefaultView.Sort = "sellingPrice ASC";
				}
				else if (sortBy == "Nama A-Z")
				{
					filteredData.DefaultView.Sort = "productName ASC";
				}
				else if (sortBy == "Nama Z-A")
				{
					filteredData.DefaultView.Sort = "productName DESC";
				}
				filteredData = filteredData.DefaultView.ToTable();
			}

			dgvProducts.DataSource = filteredData;
		}

		// Menangani event panel2_Resize dari kontrol UI.

		private void panel2_Resize(object sender, EventArgs e)
		{
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			RoundTop(panel2, 10);
		}

		// Menangani event panel1_Resize dari kontrol UI.

		private void panel1_Resize(object sender, EventArgs e)
		{
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			RoundBottom(panel1, 10);
		}

		// Menangani klik pada item ToolStrip jika user memakai tombol shortcut di toolbar.

		private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			
		}

		private void panel2_Paint(object sender, PaintEventArgs e)
		{

		}

		private void button2_Click(object sender, EventArgs e)
		{
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			ProductEditorForm form = new ProductEditorForm();
			if (form.ShowDialog() == DialogResult.OK)
			{
				LoadData();
			}
		}

		// Menangani event button3_Click dari kontrol UI.

		private void button3_Click(object sender, EventArgs e)
		{
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			ProductFilterForm filterForm = new ProductFilterForm();
			if (filterForm.ShowDialog() == DialogResult.OK)
			{
				ApplyFilter(filterForm.SelectedCategory, filterForm.SelectedSortBy, filterForm.MinPrice, filterForm.MaxPrice, filterForm.SelectedUnit, filterForm.SelectedDate);
			}
		}
	}
}

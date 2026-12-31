using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Syncfusion.Drawing;
using Syncfusion.Windows.Forms.Chart;

namespace StockEase
{
    // Namespace ini diseragamkan ke StockEase agar konsisten dengan RootNamespace project.
	public partial class DashboardForm : Form
	{
		private readonly DashboardRepository dashboardRepository = new DashboardRepository();

		// Constructor DashboardForm menyiapkan tampilan ringkasan stok, chart, dan daftar produk kritis.

		public DashboardForm()
		{
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			InitializeComponent();
		}

		// Menangani proses awal saat DashboardForm dibuka.

		private void DashboardForm_Load(object sender, EventArgs e)
		{
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			ReloadDashboard();
            WindowState = FormWindowState.Maximized;
        }

		// Mengambil dan menampilkan ringkasan dashboard.

		private void LoadSummary()
		{
		    // Mengambil total stok, stok masuk, stok keluar, dan pergerakan bersih dari repository.
		    // Nilai tersebut ditampilkan ke label ringkasan agar dashboard memberi informasi cepat.

			var (start, end) = GetDateRange();
			DashboardSummary summary = dashboardRepository.GetSummary(start, end);

			lblTotalStock.Text = summary.TotalStock.ToString("N0");
			lblTotalIn.Text = summary.TotalIn.ToString("N0");
			lblTotalOut.Text = summary.TotalOut.ToString("N0");
			lblNetMovement.Text = summary.NetMovement.ToString("N0");
			lblNetMovement.ForeColor = summary.NetMovement >= 0 ? Color.SeaGreen : Color.Firebrick;
		}

		// Memuat data chart mutasi stok.

		private void LoadMovementChart()
		{
		    // Mengambil data mutasi harian lalu menampilkannya ke chart.
		    // Seri IN dan OUT dipisahkan supaya pergerakan stok masuk dan keluar dapat dibandingkan.

			var (start, end) = GetDateRange();
			DataTable dt = dashboardRepository.GetMovementData(start, end);

			chartMovement.Series.Clear();

			ChartSeries seriesIn = new ChartSeries("IN", ChartSeriesType.Column);
			ChartSeries seriesOut = new ChartSeries("OUT", ChartSeriesType.Column);

			foreach (DataRow row in dt.Rows)
			{
				DateTime date = Convert.ToDateTime(row["MutationDate"]);
				double totalIn = Convert.ToDouble(row["TotalIn"]);
				double totalOut = Convert.ToDouble(row["TotalOut"]);

				seriesIn.Points.Add(date, totalIn);
				seriesOut.Points.Add(date, totalOut);
			}

			seriesIn.Style.Interior = new BrushInfo(Color.SeaGreen);
			seriesOut.Style.Interior = new BrushInfo(Color.Firebrick);

			chartMovement.Series.Add(seriesIn);
			chartMovement.Series.Add(seriesOut);
			chartMovement.PrimaryXAxis.DateTimeFormat = "dd MMM";
		}

		// Memuat daftar produk dengan stok rendah.

		private void LoadLowStock()
		{
		    // Mengambil daftar produk dengan stok rendah dari repository.
		    // Daftar ini membantu user menentukan produk yang perlu dicek atau di-restock lebih dulu.

			dgvLowStock.DataSource = dashboardRepository.GetLowStockProducts();
			FormatLowStockGrid();
		}

		// Memuat chart status stok produk.

		private void LoadStockStatusChart()
		{
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			DataTable dt = dashboardRepository.GetStockStatus();
			chartStockStatus.Series.Clear();

			ChartSeries series = new ChartSeries("Stock Status", ChartSeriesType.Pie);

			foreach (DataRow row in dt.Rows)
			{
				string status = row["StockStatus"].ToString();
				double total = Convert.ToDouble(row["TotalProducts"]);
				series.Points.Add(status, total);
			}

			chartStockStatus.Series.Add(series);
		}

		// Memuat daftar produk paling kritis berdasarkan stok.

		private void LoadTopCritical()
		{
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			dgvTopCritical.DataSource = dashboardRepository.GetTopCriticalProducts();
			FormatTopCriticalGrid();
		}

		// Mengatur tampilan kolom grid stok rendah.

		private void FormatLowStockGrid()
		{
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			if (dgvLowStock.Columns.Contains("ID"))
				dgvLowStock.Columns["ID"].Visible = false;

			if (dgvLowStock.Columns.Contains("Code"))
				dgvLowStock.Columns["Code"].FillWeight = 90;

			if (dgvLowStock.Columns.Contains("Product"))
				dgvLowStock.Columns["Product"].FillWeight = 180;

			if (dgvLowStock.Columns.Contains("Stock"))
			{
				dgvLowStock.Columns["Stock"].FillWeight = 70;
				dgvLowStock.Columns["Stock"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			}

			if (dgvLowStock.Columns.Contains("Unit"))
				dgvLowStock.Columns["Unit"].FillWeight = 60;

			if (dgvLowStock.Columns.Contains("Status"))
				dgvLowStock.Columns["Status"].FillWeight = 90;

			foreach (DataGridViewRow row in dgvLowStock.Rows)
			{
				if (row.Cells["Stock"].Value == null)
					continue;

				int stock = Convert.ToInt32(row.Cells["Stock"].Value);

				if (stock <= 100)
					row.DefaultCellStyle.BackColor = Color.FromArgb(255, 230, 230);
				else if (stock <= 300)
					row.DefaultCellStyle.BackColor = Color.FromArgb(255, 248, 210);
				else
					row.DefaultCellStyle.BackColor = Color.FromArgb(235, 248, 255);
			}
		}

		// Menangani event dgvTopCritical_CellClick dari kontrol UI.

		private void dgvTopCritical_CellClick(object sender, DataGridViewCellEventArgs e)
		{
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			if (e.RowIndex < 0 || !dgvTopCritical.Columns.Contains("ID"))
				return;

			object value = dgvTopCritical.Rows[e.RowIndex].Cells["ID"].Value;

			if (value == null || value == DBNull.Value)
				return;

			int productId = Convert.ToInt32(value);
			ProductDetailForm detailForm = new ProductDetailForm(productId);
			detailForm.ShowDialog();
		}

		private (DateTime start, DateTime end) GetDateRange()
		{
		    // Mengubah pilihan filter periode menjadi tanggal awal dan akhir.
		    // Tanggal akhir dibuat eksklusif agar query lebih akurat untuk data DateTime.

			DateTime end = DateTime.Today.AddDays(1);
			string selected = cmbFilter.SelectedItem == null ? "Last 7 Days" : cmbFilter.SelectedItem.ToString();

			switch (selected)
			{
				case "Today":
					return (DateTime.Today, end);
				case "Last 30 Days":
					return (DateTime.Today.AddDays(-29), end);
				case "All Time":
					return (new DateTime(2000, 1, 1), end);
				default:
					return (DateTime.Today.AddDays(-6), end);
			}
		}

		// Mengatur tampilan kolom grid produk kritis.

		private void FormatTopCriticalGrid()
		{
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			if (dgvTopCritical.Columns.Contains("ID"))
				dgvTopCritical.Columns["ID"].Visible = false;

			if (dgvTopCritical.Columns.Contains("Code"))
				dgvTopCritical.Columns["Code"].FillWeight = 90;

			if (dgvTopCritical.Columns.Contains("Product"))
				dgvTopCritical.Columns["Product"].FillWeight = 220;

			if (dgvTopCritical.Columns.Contains("Stock"))
			{
				dgvTopCritical.Columns["Stock"].FillWeight = 80;
				dgvTopCritical.Columns["Stock"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			}

			foreach (DataGridViewRow row in dgvTopCritical.Rows)
			{
				if (row.Cells["Stock"].Value == null)
					continue;

				int stock = Convert.ToInt32(row.Cells["Stock"].Value);

				if (stock <= 100)
					row.DefaultCellStyle.BackColor = Color.FromArgb(255, 230, 230);
				else if (stock <= 300)
					row.DefaultCellStyle.BackColor = Color.FromArgb(255, 248, 210);
			}
		}

		// Menangani event cmbFilter_SelectedIndexChanged dari kontrol UI.

		private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
		{
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			ReloadDashboard();
		}

		// Memuat ulang seluruh data dashboard.

		private void ReloadDashboard()
		{
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			try
			{
				Cursor = Cursors.WaitCursor;
				LoadSummary();
				LoadMovementChart();
				LoadLowStock();
				LoadTopCritical();
				LoadStockStatusChart();
			}
			finally
			{
				Cursor = Cursors.Default;
			}
		}
	}
}

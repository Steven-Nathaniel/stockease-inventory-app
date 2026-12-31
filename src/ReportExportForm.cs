using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
//reader
namespace StockEase
{
    public partial class ReportExportForm : Form
    {
        private readonly ReportDataRepository reportRepository = new ReportDataRepository();
        private List<InventoryReportItem> currentInventoryData = new List<InventoryReportItem>();
        private ReportDocument currentReportDocument;
        private DataTable currentPreviewTable;
        private string currentDefaultFileName = "Report.pdf";

        // Constructor ReportExportForm menyiapkan kontrol laporan, pilihan export, dan nilai awal filter.

        public ReportExportForm()
        {
            // InitializeComponent membuat semua kontrol dari Designer sebelum dipakai oleh kode lain.
            // Inisialisasi tambahan dilakukan setelah kontrol combobox dan datepicker tersedia.
            InitializeComponent();
            InitializeExportFormatItems();
            InitializeDefaultFilter();
        }

        // Mengatur nilai awal filter sebelum laporan diproses.

        private void InitializeDefaultFilter()
        {
            // Mengatur nilai awal semua filter agar kondisi awal form konsisten setiap kali dibuka.
            // Rentang tanggal dibuat dari awal bulan sampai hari ini untuk membatasi data laporan secara default.

            cmbReportType.SelectedIndex = 0;
            cmbStockStatus.SelectedIndex = 0;
            cmbSortBy.SelectedIndex = 0;
            cmbMovementType.SelectedIndex = 0;
            cmbExportFormat.SelectedIndex = 0;

            dtpStartDate.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpEndDate.Value = DateTime.Today;

            lblRecordCount.Text = "Data: 0 item";
            UpdateFilterState();
        }

        // Menyiapkan pilihan format export yang tersedia.

        private void InitializeExportFormatItems()
        {
            // Menyiapkan pilihan format export yang bisa dipilih user melalui combobox.
            // Setiap item ditambahkan melalui helper agar tidak terjadi duplikasi pilihan format.

            AddExportFormatIfMissing("PDF Report");
            AddExportFormatIfMissing("CSV Product List");
            AddExportFormatIfMissing("TXT Report");
        }

        // Menambahkan format export jika item belum ada di combobox.

        private void AddExportFormatIfMissing(string itemText)
        {
            // Mengecek isi combobox sebelum menambahkan item baru.
            // Validasi ini menjaga agar pilihan export tidak muncul ganda ketika inisialisasi dipanggil ulang.

            if (!cmbExportFormat.Items.Contains(itemText))
            {
                cmbExportFormat.Items.Add(itemText);
            }
        }

        // Menangani event cmbReportType_SelectedIndexChanged dari kontrol UI.

        private void cmbReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Bagian ini menjalankan salah satu alur export atau preview laporan.
            // Validasi dan konversi data dilakukan sebelum hasil ditampilkan atau disimpan.

            UpdateFilterState();
            ClearPreviewOnly();
        }

        // Mengaktifkan atau menonaktifkan filter berdasarkan jenis laporan.

        private void UpdateFilterState()
        {
            // Mengecek jenis laporan yang sedang dipilih user.
            // Kontrol filter yang tidak relevan dinonaktifkan supaya user tidak memasukkan filter yang tidak dipakai oleh laporan tersebut.

            string reportType = cmbReportType.Text;
            bool isInventoryReport = reportType == "Inventory Report" || reportType == "Low Stock Report";
            bool isMutationReport = reportType == "Stock Mutation Report";
            bool isDashboardReport = reportType == "Dashboard Summary Report";

            if (!isInventoryReport && cmbExportFormat.Text == "CSV Product List")
            {
                cmbExportFormat.SelectedIndex = 0; // PDF Report
            }

            txtKeyword.Enabled = isInventoryReport || isMutationReport;
            cmbStockStatus.Enabled = isInventoryReport && reportType != "Low Stock Report";
            cmbSortBy.Enabled = isInventoryReport;

            dtpStartDate.Enabled = isMutationReport || isDashboardReport;
            dtpEndDate.Enabled = isMutationReport || isDashboardReport;
            cmbMovementType.Enabled = isMutationReport;

            if (reportType == "Low Stock Report")
            {
                cmbStockStatus.SelectedIndex = 2; // Low Stock
            }
            else if (!isInventoryReport)
            {
                cmbStockStatus.SelectedIndex = 0; // All
            }

            lblFilterHint.Text = GetFilterHint(reportType);
        }

        // Menghasilkan teks bantuan filter sesuai jenis laporan.

        private string GetFilterHint(string reportType)
        {
            // Membentuk teks bantuan berdasarkan jenis report.
            // Teks ini membantu user memahami filter mana yang berpengaruh pada laporan yang sedang dipilih.

            switch (reportType)
            {
                case "Inventory Report":
                    return "Gunakan keyword, status stok, dan urutan data untuk laporan persediaan.";
                case "Low Stock Report":
                    return "Menampilkan barang dengan stok rendah untuk kebutuhan restock.";
                case "Stock Mutation Report":
                    return "Gunakan tanggal dan movement type untuk melihat mutasi barang masuk/keluar.";
                case "Dashboard Summary Report":
                    return "Mengambil ringkasan dashboard dan data chart berdasarkan periode tanggal.";
                default:
                    return "Pilih jenis report, lalu klik Preview Report.";
            }
        }
       // Stream
        // Menangani event btnPreviewReport_Click dari kontrol UI.

        private void btnPreviewReport_Click(object sender, EventArgs e)
        {
            // Bagian ini menjalankan salah satu alur export atau preview laporan.
            // Validasi dan konversi data dilakukan sebelum hasil ditampilkan atau disimpan.

            LoadPreviewByExportFormat();
        }

        // Menangani event cmbExportFormat_SelectedIndexChanged dari kontrol UI.

        private void cmbExportFormat_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Bagian ini menjalankan salah satu alur export atau preview laporan.
            // Validasi dan konversi data dilakukan sebelum hasil ditampilkan atau disimpan.

            ClearPreviewOnly();
        }

        // Memilih jenis preview berdasarkan format export yang dipilih.

        private void LoadPreviewByExportFormat()
        {
            // Membaca format export yang sedang dipilih user.
            // Preview dialihkan ke tabel biasa untuk TXT/CSV, sedangkan Crystal Report dipakai untuk preview report berbasis .rpt.

            if (IsCsvProductExportSelected())
            {
                LoadProductCsvPreview();
            }
            else if (IsTxtReportExportSelected())
            {
                LoadTxtReportPreview();
            }
            else
            {
                LoadSelectedReport();
            }
        }

        // Mengecek apakah user memilih export TXT.

        private bool IsTxtReportExportSelected()
        {
            // Bagian ini menjalankan salah satu alur export atau preview laporan.
            // Validasi dan konversi data dilakukan sebelum hasil ditampilkan atau disimpan.

            return cmbExportFormat.Text == "TXT Report";
        }

        // Mengecek apakah user memilih export CSV daftar produk.

        private bool IsCsvProductExportSelected()
        {
            // Bagian ini menjalankan salah satu alur export atau preview laporan.
            // Validasi dan konversi data dilakukan sebelum hasil ditampilkan atau disimpan.

            return cmbExportFormat.Text == "CSV Product List";
        }

        // Memuat laporan Crystal Report sesuai pilihan user.

        private void LoadSelectedReport()
        {
            // Membaca jenis report dari combobox lalu memilih proses pemuatan laporan yang sesuai.
            // Setiap jenis laporan memiliki sumber data dan format preview yang berbeda sehingga dipisahkan melalui switch.

            CloseCurrentReport();

            string reportType = cmbReportType.Text;

            switch (reportType)
            {
                case "Inventory Report":
                case "Low Stock Report":
                    LoadInventoryReport(reportType);
                    break;

                case "Stock Mutation Report":
                    LoadStockMutationReport();
                    break;

                case "Dashboard Summary Report":
                    LoadDashboardSummaryReport();
                    break;

                default:
                    MessageBox.Show("Jenis report belum dipilih.",
                        "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    break;
            }
        }

        // Memuat data inventory atau low stock ke Crystal Report.

        private void LoadInventoryReport(string reportType)
        {
            /*
             Method ini digunakan untuk menampilkan Inventory Report dan Low Stock Report.
             Inventory Report menampilkan data inventory umum, sedangkan Low Stock Report
             hanya menampilkan produk dengan stok rendah.
            */

            // Menentukan apakah report yang dipilih adalah Low Stock Report.
            bool isLowStockReport = reportType == "Low Stock Report";

            // Mengambil data inventory sesuai jenis report yang dipilih.
            // Low Stock Report difilter dari C#, sedangkan Inventory Report memakai data inventory umum.
            currentInventoryData = isLowStockReport
                ? BuildInventoryReportData(reportType, false)
                : BuildInventoryReportData(reportType, true);

            // Menampilkan jumlah data yang akan digunakan sebagai sumber report.
            lblRecordCount.Text = isLowStockReport
                ? $"Data source: {currentInventoryData.Count} low stock item"
                : $"Data source: {currentInventoryData.Count} item";

            // Jika data kosong, report tidak perlu diproses.
            if (currentInventoryData.Count == 0)
            {
                MessageBox.Show("Tidak ada data inventory yang tersedia.",
                    "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Menentukan file .rpt yang akan digunakan berdasarkan jenis report.
            string reportFileName = isLowStockReport
                ? "LowStockReport.rpt"
                : "InventoryReport.rpt";

            // Membuat lokasi lengkap file report dari folder aplikasi.
            string reportPath = Path.Combine(Application.StartupPath, reportFileName);

            // Mengecek apakah file report tersedia sebelum dimuat.
            if (!EnsureReportFileExists(reportPath, reportFileName))
            {
                return;
            }

            // Mengubah data inventory menjadi DataTable agar bisa dibaca Crystal Report.
            DataTable table = ConvertInventoryToDataTable(currentInventoryData);

            // Membuat DataSet sebagai wadah data untuk Crystal Report.
            DataSet dataSet = new DataSet("InventoryReportDataset");
            dataSet.Tables.Add(table);

            // Membuat dan memuat dokumen Crystal Report.
            currentReportDocument = new ReportDocument();
            currentReportDocument.Load(reportPath);

            // Menghubungkan data inventory ke file report.
            currentReportDocument.SetDataSource(dataSet);

            // Mengatur parameter tambahan untuk filter stok pada report.
            SetInventoryStockFilterParameters(reportType);

            // Menentukan nama file default saat report diexport.
            currentDefaultFileName = isLowStockReport
                ? "Low_Stock_Report.pdf"
                : "Inventory_Report.pdf";

            // Menampilkan judul report pada viewer.
            lblViewerTitle.Text = reportType;

            // Menampilkan report ke CrystalReportViewer.
            ShowReport();
        }

        // Mengirim parameter filter stok ke file Crystal Report.

        private void SetInventoryStockFilterParameters(string reportType)
        {
            /*
             Parameter dikirim ke file .rpt jika parameter tersebut tersedia.
             Cara ini membuat InventoryReport.rpt dan LowStockReport.rpt tetap bisa
             memakai method yang sama, walaupun salah satu report tidak memiliki
             semua parameter.
            */

            string stockStatus = reportType == "Low Stock Report"
                ? "Low Stock"
                : cmbStockStatus.Text;

            SetReportParameterValueIfExists("pReportType", reportType);
            SetReportParameterValueIfExists("pStockStatus", stockStatus);
            SetReportParameterValueIfExists("pLowStockLimit", 200);
        }

        // Mengisi parameter Crystal Report hanya jika parameter tersebut tersedia pada file .rpt.

        private void SetReportParameterValueIfExists(string parameterName, object parameterValue)
        {
            // Method ini mencegah error ketika LowStockReport.rpt tidak memiliki
            // parameter yang sama persis dengan InventoryReport.rpt.

            if (currentReportDocument == null)
            {
                return;
            }

            foreach (ParameterFieldDefinition parameter in currentReportDocument.DataDefinition.ParameterFields)
            {
                if (string.Equals(parameter.Name, parameterName, StringComparison.OrdinalIgnoreCase))
                {
                    currentReportDocument.SetParameterValue(parameter.Name, parameterValue);
                    return;
                }
            }
        }

        // Membuat preview tabel untuk export CSV daftar produk.

        private void LoadProductCsvPreview()
        {
            // Membersihkan preview Crystal Report karena CSV ditampilkan menggunakan DataGridView.
            // Data inventory yang sudah difilter dikonversi ke format kolom CSV agar user dapat mengecek hasil sebelum export.

            CloseCurrentReport();

            string reportType = cmbReportType.Text;
            if (reportType != "Inventory Report" && reportType != "Low Stock Report")
            {
                MessageBox.Show("Export CSV daftar produk hanya tersedia untuk Inventory Report dan Low Stock Report.",
                    "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            currentInventoryData = BuildInventoryReportData(reportType);
            lblRecordCount.Text = $"Data: {currentInventoryData.Count} item";

            if (currentInventoryData.Count == 0)
            {
                MessageBox.Show("Tidak ada data produk yang sesuai dengan filter.",
                    "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            currentPreviewTable = ConvertInventoryToCsvDataTable(currentInventoryData);
            currentDefaultFileName = reportType == "Low Stock Report"
                ? "Low_Stock_Product_List.csv"
                : "Inventory_Product_List.csv";

            lblViewerTitle.Text = "CSV Product List Preview";
            ShowDataGridPreview(currentPreviewTable);
        }

        // Mengambil, memfilter, dan mengurutkan data inventory untuk laporan.

        private List<InventoryReportItem> BuildInventoryReportData(string reportType, bool useRptStockFilter = false)
        {
            // Mengambil seluruh data inventory dari repository.
            // Data awal masih berbentuk IEnumerable agar bisa diproses bertahap menggunakan LINQ.
            IEnumerable<InventoryReportItem> reportData = reportRepository.GetInventoryReportItems();

            // Mengambil keyword dari textbox pencarian.
            // ToLowerInvariant digunakan agar pencarian tidak sensitif terhadap huruf besar/kecil.
            string keyword = txtKeyword.Text.Trim().ToLowerInvariant();

            // Jika user mengisi keyword, data akan difilter berdasarkan nama produk, barcode, atau kategori.
            if (!string.IsNullOrEmpty(keyword)) //Searching
            {
                reportData = reportData.Where(item =>
                    (item.ProductName ?? string.Empty).ToLowerInvariant().Contains(keyword) ||
                    (item.Barcode ?? string.Empty).ToLowerInvariant().Contains(keyword) ||
                    (item.Category ?? string.Empty).ToLowerInvariant().Contains(keyword));
            }

            if (!useRptStockFilter) //Filtering
            {
                // Jika jenis laporan adalah Low Stock Report, maka hanya tampilkan barang dengan stok rendah.
                // Pada aplikasi ini batas stok rendah ditentukan <= 200.
                if (reportType == "Low Stock Report")
                {
                    reportData = reportData.Where(item => item.Quantity <= 200);
                }
                // Jika user memilih filter Low Stock dari combobox, tampilkan stok <= 200.
                else if (cmbStockStatus.Text == "Low Stock")
                {
                    reportData = reportData.Where(item => item.Quantity <= 200);
                }
                // Jika user memilih filter Available, tampilkan barang dengan stok lebih dari 200.
                else if (cmbStockStatus.Text == "Available")
                {
                    reportData = reportData.Where(item => item.Quantity > 200);
                }
            }

            // Mengurutkan data berdasarkan pilihan user pada combobox Sort By.
            // OrderBy digunakan untuk urutan naik, sedangkan OrderByDescending untuk urutan turun.
            switch (cmbSortBy.Text) //Sorting
            {
                case "Product Name":
                    // Mengurutkan data berdasarkan nama produk dari A-Z.
                    reportData = reportData.OrderBy(item => item.ProductName);
                    break;

                case "Quantity Ascending":
                    // Mengurutkan data berdasarkan jumlah stok dari paling kecil ke paling besar.
                    reportData = reportData.OrderBy(item => item.Quantity);
                    break;

                case "Quantity Descending":
                    // Mengurutkan data berdasarkan jumlah stok dari paling besar ke paling kecil.
                    reportData = reportData.OrderByDescending(item => item.Quantity);
                    break;

                case "Price Ascending":
                    // Mengurutkan data berdasarkan harga dari paling murah ke paling mahal.
                    reportData = reportData.OrderBy(item => item.Price);
                    break;

                case "Price Descending":
                    // Mengurutkan data berdasarkan harga dari paling mahal ke paling murah.
                    reportData = reportData.OrderByDescending(item => item.Price);
                    break;
            }


            // ToList mengeksekusi seluruh rangkaian LINQ yang sebelumnya masih bersifat deferred execution.
            // Hasil akhir dikembalikan sebagai List karena data akan digunakan berulang oleh preview dan proses export.
            return reportData.ToList();
        }

        // Mengubah list inventory menjadi DataTable untuk Crystal Report.

        private DataTable ConvertInventoryToDataTable(List<InventoryReportItem> data)
        {
            // Membuat struktur tabel yang sesuai dengan field pada file InventoryReport.rpt.
            // Setiap objek InventoryReportItem dipindahkan menjadi satu baris DataTable.

            DataTable table = new DataTable("InventoryReport");

            table.Columns.Add("ProductName", typeof(string));
            table.Columns.Add("Barcode", typeof(string));
            table.Columns.Add("Category", typeof(string));
            table.Columns.Add("Price", typeof(decimal));
            table.Columns.Add("Quantity", typeof(int));
            table.Columns.Add("StockStatus", typeof(string));

            foreach (InventoryReportItem item in data)
            {
                table.Rows.Add(
                    item.ProductName,
                    item.Barcode,
                    item.Category,
                    item.Price,
                    item.Quantity,
                    item.StockStatus);
            }

            return table;
        }

        // Mengubah list inventory menjadi DataTable khusus preview/export CSV.

        private DataTable ConvertInventoryToCsvDataTable(List<InventoryReportItem> data)
        {
            // Membuat DataTable khusus preview CSV dengan kolom yang mudah dibaca user.
            // Nomor urut ditambahkan agar hasil preview dan file CSV memiliki penomoran.

            DataTable table = new DataTable("ProductCsvPreview");

            table.Columns.Add("No", typeof(int));
            table.Columns.Add("Product Name", typeof(string));
            table.Columns.Add("Barcode", typeof(string));
            table.Columns.Add("Category", typeof(string));
            table.Columns.Add("Price", typeof(decimal));
            table.Columns.Add("Quantity", typeof(int));
            table.Columns.Add("Stock Status", typeof(string));

            int number = 1;
            foreach (InventoryReportItem item in data)
            {
                table.Rows.Add(
                    number++,
                    item.ProductName,
                    item.Barcode,
                    item.Category,
                    item.Price,
                    item.Quantity,
                    GetCsvStockStatus(item));
            }

            return table;
        }

        // Menentukan label status stok untuk baris export CSV/TXT.

        private string GetCsvStockStatus(InventoryReportItem item)
        {
            // Menentukan teks status stok yang akan ditulis ke CSV.
            // Jika properti StockStatus kosong, status dihitung kembali dari jumlah stok agar hasil export tetap lengkap.

            return item.Quantity <= 200 ? "Low Stock" : "Available";
        }

        // Memuat laporan mutasi stok berdasarkan periode dan jenis mutasi.

        private void LoadStockMutationReport()
        {
            /*
             Method ini digunakan untuk menampilkan Stock Mutation Report.
             Data mutasi difilter berdasarkan rentang tanggal, jenis mutasi,
             dan keyword sebelum dikirim ke Crystal Report.
            */

            // Mengambil tanggal awal dan tanggal akhir dari DateTimePicker.
            DateTime start = dtpStartDate.Value.Date;
            DateTime endExclusive = dtpEndDate.Value.Date.AddDays(1);

            // Mengecek apakah rentang tanggal yang dipilih valid.
            if (!ValidateDateRange(start, endExclusive))
            {
                return;
            }

            // Mengambil jenis mutasi yang dipilih, misalnya IN, OUT, atau semua data.
            string movementType = cmbMovementType.Text;

            // Mengambil data mutasi dari database berdasarkan tanggal dan jenis mutasi.
            DataTable table = reportRepository.GetMutationReportTable(start, endExclusive, movementType);

            // Memfilter data mutasi berdasarkan keyword pencarian.
            table = FilterMutationByKeyword(table);

            // Menampilkan jumlah data mutasi yang akan ditampilkan pada report.
            lblRecordCount.Text = $"Data: {table.Rows.Count} mutasi";

            // Jika tidak ada data yang sesuai filter, proses report dihentikan.
            if (table.Rows.Count == 0)
            {
                MessageBox.Show("Tidak ada data mutasi barang yang sesuai dengan filter laporan.",
                    "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Membuat lokasi lengkap file StockMutationReport.rpt.
            string reportPath = Path.Combine(Application.StartupPath, "StockMutationReport.rpt");

            // Mengecek apakah file report tersedia sebelum dimuat.
            if (!EnsureReportFileExists(reportPath, "StockMutationReport.rpt"))
            {
                return;
            }

            // Membuat DataSet sebagai sumber data untuk Crystal Report.
            DataSet dataSet = new DataSet("InventoryReportDataset");
            dataSet.Tables.Add(table);

            // Membuat dan memuat dokumen Crystal Report.
            currentReportDocument = new ReportDocument();
            currentReportDocument.Load(reportPath);

            // Menghubungkan data mutasi ke file report.
            currentReportDocument.SetDataSource(dataSet);

            // Menentukan nama file default saat report diexport.
            currentDefaultFileName = $"Stock_Mutation_{NormalizeFilePart(movementType)}_Report.pdf";

            // Menampilkan judul report pada viewer.
            lblViewerTitle.Text = "Stock Mutation Report";

            // Menampilkan report ke CrystalReportViewer.
            ShowReport();
        }

        // Memfilter data mutasi berdasarkan keyword pencarian.

        private DataTable FilterMutationByKeyword(DataTable sourceTable)
        {
            // Memfilter DataTable mutasi berdasarkan keyword tanpa mengubah tabel sumber.
            // Pencarian dilakukan pada kolom produk, barcode, tipe mutasi, referensi, dan catatan.

            string keyword = txtKeyword.Text.Trim().ToLowerInvariant();
            if (string.IsNullOrEmpty(keyword))
            {
                return sourceTable;
            }

            DataTable result = sourceTable.Clone();

            foreach (DataRow row in sourceTable.Rows)
            {
                string productCode = Convert.ToString(row["ProductCode"]).ToLowerInvariant();
                string productName = Convert.ToString(row["ProductName"]).ToLowerInvariant();
                string category = Convert.ToString(row["Category"]).ToLowerInvariant();
                string movement = Convert.ToString(row["MovementType"]).ToLowerInvariant();

                if (productCode.Contains(keyword) ||
                    productName.Contains(keyword) ||
                    category.Contains(keyword) ||
                    movement.Contains(keyword))
                {
                    result.ImportRow(row);
                }
            }

            result.TableName = "StockMutationReport";
            return result;
        }

        // Memuat laporan ringkasan dashboard berdasarkan periode.

        private void LoadDashboardSummaryReport()
        {
            /*
             Method ini digunakan untuk menampilkan Dashboard Summary Report.
             Data report dibuat berdasarkan rentang tanggal yang dipilih user.
             Dataset berisi beberapa tabel untuk kebutuhan ringkasan, chart, status stok,
             dan daftar produk kritis.
            */

            // Mengambil tanggal awal dan tanggal akhir dari DateTimePicker.
            DateTime start = dtpStartDate.Value.Date;
            DateTime endExclusive = dtpEndDate.Value.Date.AddDays(1);

            // Mengecek apakah rentang tanggal yang dipilih valid.
            if (!ValidateDateRange(start, endExclusive))
            {
                return;
            }

            // Membuat DataSet dashboard berdasarkan periode yang dipilih.
            DataSet dataSet = reportRepository.BuildDashboardReportDataSet(start, endExclusive);

            // Menghitung total seluruh baris dari semua tabel di dalam DataSet.
            int totalRows = 0;

            foreach (DataTable table in dataSet.Tables)
            {
                totalRows += table.Rows.Count;
            }

            // Menampilkan jumlah total data yang digunakan pada report.
            lblRecordCount.Text = $"Data: {totalRows} baris";

            // Jika seluruh tabel kosong, report tidak perlu ditampilkan.
            if (totalRows == 0)
            {
                MessageBox.Show("Tidak ada data dashboard untuk periode yang dipilih.",
                    "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Membuat lokasi lengkap file DashboardSummaryReport.rpt.
            string reportPath = Path.Combine(Application.StartupPath, "DashboardSummaryReport.rpt");

            // Mengecek apakah file report tersedia sebelum dimuat.
            if (!EnsureReportFileExists(reportPath, "DashboardSummaryReport.rpt"))
            {
                return;
            }

            // Membuat dan memuat dokumen Crystal Report.
            currentReportDocument = new ReportDocument();
            currentReportDocument.Load(reportPath);

            // Menghubungkan DataSet dashboard ke file report.
            currentReportDocument.SetDataSource(dataSet);

            // Menentukan nama file default saat report diexport.
            currentDefaultFileName = "Dashboard_Summary_Report.pdf";

            // Menampilkan judul report pada viewer.
            lblViewerTitle.Text = "Dashboard Summary Report";

            // Menampilkan report ke CrystalReportViewer.
            ShowReport();
        }

        // Memastikan tanggal akhir tidak lebih kecil dari tanggal mulai.

        private bool ValidateDateRange(DateTime start, DateTime endExclusive)
        {
            // Memastikan tanggal awal tidak lebih besar dari tanggal akhir.
            // Validasi ini mencegah query database berjalan dengan rentang tanggal yang tidak valid.

            if (endExclusive <= start)
            {
                MessageBox.Show("Tanggal akhir harus sama dengan atau lebih besar dari tanggal mulai.",
                    "Tanggal tidak valid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        // Memastikan file .rpt tersedia sebelum laporan dimuat.

        private bool EnsureReportFileExists(string reportPath, string reportFileName)
        {
            // Mengecek keberadaan file .rpt sebelum Crystal Report dimuat.
            // Jika file tidak ditemukan, proses dihentikan agar aplikasi tidak error saat Load report.

            if (File.Exists(reportPath))
            {
                return true;
            }

            MessageBox.Show(
                $"File {reportFileName} belum ditemukan. Tambahkan file Crystal Report ke project dan set Copy to Output Directory.",
                "Report belum tersedia", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            return false;
        }

        // Menampilkan Crystal Report Viewer dan menyembunyikan DataGridView preview.

        private void ShowReport()
        {
            // Menampilkan ReportDocument aktif ke CrystalReportViewer.
            // DataGridView disembunyikan karena preview yang digunakan adalah viewer bawaan Crystal Report.

            dgvPreviewData.Visible = false;
            txtTxtFilePreview.Visible = false;
            crystalReportViewer1.Visible = true;
            crystalReportViewer1.ReportSource = currentReportDocument;
            crystalReportViewer1.Refresh();
        }

        // Menampilkan preview data tabular pada DataGridView.

        private void ShowDataGridPreview(DataTable table)
        {
            // Menampilkan preview berbentuk tabel untuk format export yang tidak memakai CrystalReportViewer.
            // AutoSizeColumnsMode diatur agar data tetap terbaca pada area preview.

            crystalReportViewer1.ReportSource = null;
            crystalReportViewer1.Visible = false;
            txtTxtFilePreview.Visible = false;
            dgvPreviewData.Visible = true;
            dgvPreviewData.DataSource = table;
            dgvPreviewData.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
        }

        // Menampilkan isi file TXT yang sudah dibaca ke area preview teks.

        private void ShowTxtFilePreview(string fileContent, string fileName)
        {
            // Preview TXT dibuat terpisah dari DataGridView karena isi file .txt berbentuk teks bebas.
            // RichTextBox dipakai agar format baris, spasi, dan tabel teks hasil export tetap terlihat apa adanya.

            CloseCurrentReport();
            crystalReportViewer1.ReportSource = null;
            crystalReportViewer1.Visible = false;
            dgvPreviewData.DataSource = null;
            dgvPreviewData.Visible = false;

            txtTxtFilePreview.Text = fileContent;
            txtTxtFilePreview.Visible = true;
            txtTxtFilePreview.BringToFront();

            int lineCount = string.IsNullOrEmpty(fileContent)
                ? 0
                : fileContent.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None).Length;

            lblViewerTitle.Text = "TXT File Preview - " + fileName;
            lblRecordCount.Text = $"Data: {lineCount} baris TXT";
        }

        // Menangani event btnExportPdf_Click dari kontrol UI.

        private void btnExportPdf_Click(object sender, EventArgs e)
        {
            // Menentukan alur export berdasarkan format yang dipilih user.
            // Tombol yang sama digunakan untuk PDF, TXT, dan CSV sehingga proses diarahkan melalui pengecekan format.

            if (IsCsvProductExportSelected())
            {
                ExportProductListToCsv();
            }
            else if (IsTxtReportExportSelected())
            {
                ExportReportToTxt();
            }
            else
            {
                ExportReportToPdf();
            }
        }

        // Memuat preview data sebelum export TXT.

        private void LoadTxtReportPreview()
        {
            // Membentuk dataset TXT lalu mengambil tabel pertama yang berisi data sebagai preview.
            // Preview TXT tetap ditampilkan dalam DataGridView agar user bisa memeriksa data sebelum menyimpan file.

            DataSet dataSet = BuildTxtReportDataSet();

            if (dataSet == null || dataSet.Tables.Count == 0)
            {
                return;
            }

            DataTable previewTable = GetFirstPreviewTable(dataSet);

            if (previewTable == null)
            {
                MessageBox.Show("Tidak ada data yang bisa ditampilkan untuk preview TXT.",
                    "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            currentPreviewTable = previewTable.Copy();
            lblViewerTitle.Text = "TXT Report Preview";
            ShowDataGridPreview(currentPreviewTable);
        }

        // Mengekspor data laporan ke file TXT.

        private void ExportReportToTxt()
        {
            // Membangun dataset laporan TXT sesuai jenis report yang dipilih.
            // SaveFileDialog digunakan agar user bisa menentukan lokasi dan nama file output.

            DataSet dataSet = BuildTxtReportDataSet();

            if (dataSet == null || dataSet.Tables.Count == 0)
            {
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Title = "Export Report to TXT";
                saveFileDialog.Filter = "Text File (*.txt)|*.txt";
                saveFileDialog.FileName = currentDefaultFileName;

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    WriteTxtReportFile(dataSet, saveFileDialog.FileName, cmbReportType.Text);

                    // Setelah TXT berhasil ditulis, file yang sama dibaca ulang menggunakan StreamReader.
                    // Langkah ini membuktikan alur Write TXT dan Read TXT berjalan berurutan pada file hasil export.
                    ReadTxtFileForPreview(saveFileDialog.FileName);

                    MessageBox.Show("Report berhasil diexport ke TXT dan ditampilkan pada preview.",
                        "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // Menangani event btnReadTxtFile_Click dari kontrol UI.

        private void btnReadTxtFile_Click(object sender, EventArgs e)
        {
            // Method ini menjalankan fitur Read TXT File sesuai ketentuan File and Stream Processing.
            // User memilih file .txt melalui OpenFileDialog, lalu isi file dibaca menggunakan FileStream dan StreamReader.
            // Hasil pembacaan ditampilkan ke RichTextBox agar user dapat melihat isi file TXT secara langsung.

            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Read / Preview TXT File";
                openFileDialog.Filter = "Text File (*.txt)|*.txt|All Files (*.*)|*.*";
                openFileDialog.CheckFileExists = true;
                openFileDialog.CheckPathExists = true;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ReadTxtFileForPreview(openFileDialog.FileName);
                }
            }
        }

        // Membaca isi file TXT dan menampilkannya pada area preview.

        private void ReadTxtFileForPreview(string filePath)
        {
            // Validasi path dilakukan sebelum proses stream agar aplikasi tidak mencoba membaca file yang tidak tersedia.
            // Pembacaan file dipisahkan ke method khusus supaya alur Read TXT mudah dijelaskan dalam laporan.

            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
            {
                MessageBox.Show("File TXT tidak ditemukan.",
                    "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                string fileContent;

                // FileStream membuka file dalam mode read-only.
                // StreamReader membaca seluruh isi file sebagai teks dan mendeteksi encoding UTF-8 jika tersedia.
                using (FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                using (StreamReader reader = new StreamReader(fileStream, Encoding.UTF8, true))
                {
                    fileContent = reader.ReadToEnd();
                }

                ShowTxtFilePreview(fileContent, Path.GetFileName(filePath));
            }
            catch (Exception ex)
            {
                MessageBox.Show("File TXT gagal dibaca. Detail error: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Membentuk DataSet TXT sesuai jenis laporan.

        private DataSet BuildTxtReportDataSet()
        {
            // Memilih pembentuk dataset TXT berdasarkan jenis laporan.
            // Inventory, mutasi stok, dan dashboard memiliki struktur data berbeda sehingga dipisahkan ke method khusus.

            string reportType = cmbReportType.Text;

            switch (reportType)
            {
                case "Inventory Report":
                case "Low Stock Report":
                    return BuildInventoryTxtDataSet(reportType);

                case "Stock Mutation Report":
                    return BuildStockMutationTxtDataSet();

                case "Dashboard Summary Report":
                    return BuildDashboardSummaryTxtDataSet();

                default:
                    MessageBox.Show("Jenis report belum dipilih.",
                        "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return null;
            }
        }

        // Membentuk DataSet TXT untuk inventory atau low stock.

        private DataSet BuildInventoryTxtDataSet(string reportType)
        {
            // Menggunakan data inventory yang sudah difilter untuk membentuk dataset TXT.
            // Nama tabel disesuaikan agar penulisan file TXT dapat menampilkan judul tabel yang jelas.

            currentInventoryData = BuildInventoryReportData(reportType);
            lblRecordCount.Text = $"Data: {currentInventoryData.Count} item";

            if (currentInventoryData.Count == 0)
            {
                MessageBox.Show("Tidak ada data inventory yang bisa diexport ke TXT.",
                    "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }

            DataTable table = ConvertInventoryToCsvDataTable(currentInventoryData);
            table.TableName = reportType == "Low Stock Report"
                ? "LowStockReport"
                : "InventoryReport";

            DataSet dataSet = new DataSet("InventoryTxtReportDataSet");
            dataSet.Tables.Add(table);

            currentDefaultFileName = reportType == "Low Stock Report"
                ? "Low_Stock_Report.txt"
                : "Inventory_Report.txt";

            return dataSet;
        }

        // Membentuk DataSet TXT untuk laporan mutasi stok.

        private DataSet BuildStockMutationTxtDataSet()
        {
            // Mengambil data mutasi stok sesuai rentang tanggal dan tipe mutasi.
            // Jika hasil kosong, export dibatalkan agar file kosong tidak dibuat.

            DateTime start = dtpStartDate.Value.Date;
            DateTime endExclusive = dtpEndDate.Value.Date.AddDays(1);

            if (!ValidateDateRange(start, endExclusive))
            {
                return null;
            }

            string movementType = cmbMovementType.Text;

            DataTable table = reportRepository.GetMutationReportTable(start, endExclusive, movementType);
            table = FilterMutationByKeyword(table);

            lblRecordCount.Text = $"Data: {table.Rows.Count} mutasi";

            if (table.Rows.Count == 0)
            {
                MessageBox.Show("Tidak ada data mutasi barang yang bisa diexport ke TXT.",
                    "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }

            DataSet dataSet = new DataSet("StockMutationTxtReportDataSet");

            DataTable copyTable = table.Copy();
            copyTable.TableName = "StockMutationReport";
            dataSet.Tables.Add(copyTable);

            currentDefaultFileName = $"Stock_Mutation_{NormalizeFilePart(movementType)}_Report.txt";

            return dataSet;
        }

        // Membentuk DataSet TXT untuk ringkasan dashboard.

        private DataSet BuildDashboardSummaryTxtDataSet()
        {
            // Menyalin seluruh tabel dashboard ke dataset baru untuk kebutuhan export TXT.
            // Jumlah baris dihitung dari semua tabel agar label record count mewakili total isi laporan.

            DateTime start = dtpStartDate.Value.Date;
            DateTime endExclusive = dtpEndDate.Value.Date.AddDays(1);

            if (!ValidateDateRange(start, endExclusive))
            {
                return null;
            }

            DataSet sourceDataSet = reportRepository.BuildDashboardReportDataSet(start, endExclusive);
            DataSet resultDataSet = new DataSet("DashboardSummaryTxtReportDataSet");

            int totalRows = 0;

            foreach (DataTable table in sourceDataSet.Tables)
            {
                totalRows += table.Rows.Count;

                DataTable copyTable = table.Copy();

                if (string.IsNullOrWhiteSpace(copyTable.TableName))
                {
                    copyTable.TableName = "DashboardTable";
                }

                resultDataSet.Tables.Add(copyTable);
            }

            lblRecordCount.Text = $"Data: {totalRows} baris";

            if (totalRows == 0)
            {
                MessageBox.Show("Tidak ada data dashboard yang bisa diexport ke TXT.",
                    "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }

            currentDefaultFileName = "Dashboard_Summary_Report.txt";

            return resultDataSet;
        }

        // Mengambil tabel pertama yang layak ditampilkan sebagai preview.

        private DataTable GetFirstPreviewTable(DataSet dataSet)
        {
            // Mencari tabel pertama yang memiliki baris data di dalam dataset.
            // Tabel tersebut digunakan sebagai preview utama ketika dataset berisi lebih dari satu tabel.

            foreach (DataTable table in dataSet.Tables)
            {
                if (table.Rows.Count > 0)
                {
                    return table;
                }
            }

            return null;
        }

        // Menulis isi laporan ke file TXT.

        private void WriteTxtReportFile(DataSet dataSet, string filePath, string reportType)
        {
            // Menulis header laporan, informasi filter, dan isi setiap tabel ke file TXT.
            // StreamWriter memakai UTF-8 agar karakter teks tetap aman saat file dibuka di editor lain.

            using (FileStream fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            using (StreamWriter writer = new StreamWriter(fileStream, Encoding.UTF8))
            {
                writer.WriteLine("STOCKEASE REPORT");
                writer.WriteLine(new string('=', 80));
                writer.WriteLine($"Report Type  : {reportType}");
                writer.WriteLine($"Generated At : {DateTime.Now:dd/MM/yyyy HH:mm:ss}");

                WriteTxtFilterInfo(writer, reportType);

                writer.WriteLine(new string('=', 80));

                foreach (DataTable table in dataSet.Tables)
                {
                    WriteDataTableToTxt(writer, table);
                }
            }
        }

        // Menulis informasi filter yang dipakai saat laporan TXT dibuat.

        private void WriteTxtFilterInfo(StreamWriter writer, string reportType)
        {
            // Menuliskan ringkasan filter yang digunakan saat laporan dibuat.
            // Bagian ini membantu pembaca file TXT mengetahui konteks tanggal, tipe laporan, dan keyword pencarian.

            string keyword = txtKeyword.Text.Trim();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                writer.WriteLine($"Keyword      : {keyword}");
            }

            if (reportType == "Inventory Report" || reportType == "Low Stock Report")
            {
                string stockStatus = reportType == "Low Stock Report"
                    ? "Low Stock"
                    : cmbStockStatus.Text;

                writer.WriteLine($"Stock Status : {stockStatus}");
                writer.WriteLine($"Sort By      : {cmbSortBy.Text}");
            }

            if (reportType == "Stock Mutation Report")
            {
                writer.WriteLine($"Start Date   : {dtpStartDate.Value:dd/MM/yyyy}");
                writer.WriteLine($"End Date     : {dtpEndDate.Value:dd/MM/yyyy}");
                writer.WriteLine($"Movement     : {cmbMovementType.Text}");
            }

            if (reportType == "Dashboard Summary Report")
            {
                writer.WriteLine($"Start Date   : {dtpStartDate.Value:dd/MM/yyyy}");
                writer.WriteLine($"End Date     : {dtpEndDate.Value:dd/MM/yyyy}");
            }
        }

        // Menulis isi DataTable ke format tabel teks yang rapi di dalam file TXT.

        private void WriteDataTableToTxt(StreamWriter writer, DataTable table)
        {
            // Mengubah DataTable menjadi tabel teks dengan lebar kolom yang dihitung otomatis.
            // Header, separator, dan setiap baris ditulis berurutan agar file TXT tetap rapi.

            writer.WriteLine();
            writer.WriteLine($"[{table.TableName}]");
            writer.WriteLine($"Total Rows: {table.Rows.Count}");

            if (table.Rows.Count == 0)
            {
                writer.WriteLine("Tidak ada data.");
                return;
            }

            int[] columnWidths = CalculateTxtColumnWidths(table);
            string separatorLine = BuildTxtSeparatorLine(columnWidths);

            writer.WriteLine(separatorLine);

            string[] headerValues = table.Columns
                .Cast<DataColumn>()
                .Select(column => column.ColumnName)
                .ToArray();

            writer.WriteLine(BuildTxtRow(headerValues, columnWidths));
            writer.WriteLine(separatorLine);

            foreach (DataRow row in table.Rows)
            {
                string[] rowValues = table.Columns
                    .Cast<DataColumn>()
                    .Select(column => FormatTxtValue(row[column]))
                    .ToArray();

                writer.WriteLine(BuildTxtRow(rowValues, columnWidths));
            }

            writer.WriteLine(separatorLine);
        }

        // Menghitung lebar kolom TXT berdasarkan header dan isi data agar tabel sejajar.

        private int[] CalculateTxtColumnWidths(DataTable table)
        {
            // Menghitung lebar setiap kolom berdasarkan nama kolom dan panjang data terpanjang.
            // Lebar kolom dibatasi agar file TXT tidak terlalu melebar saat ada teks panjang.

            const int minWidth = 5;
            const int maxWidth = 35;

            int[] widths = new int[table.Columns.Count];

            for (int i = 0; i < table.Columns.Count; i++)
            {
                widths[i] = table.Columns[i].ColumnName.Length;
            }

            foreach (DataRow row in table.Rows)
            {
                for (int i = 0; i < table.Columns.Count; i++)
                {
                    string value = FormatTxtValue(row[i]);

                    if (value.Length > widths[i])
                    {
                        widths[i] = value.Length;
                    }
                }
            }

            for (int i = 0; i < widths.Length; i++)
            {
                if (widths[i] < minWidth)
                {
                    widths[i] = minWidth;
                }

                if (widths[i] > maxWidth)
                {
                    widths[i] = maxWidth;
                }
            }

            return widths;
        }

        // Membuat garis pemisah tabel TXT berdasarkan hasil perhitungan lebar kolom.

        private string BuildTxtSeparatorLine(int[] columnWidths)
        {
            // Membuat garis pembatas tabel berdasarkan lebar kolom yang sudah dihitung.
            // Separator dipakai untuk memisahkan header dan isi tabel pada file TXT.

            StringBuilder builder = new StringBuilder();

            builder.Append("+");

            foreach (int width in columnWidths)
            {
                builder.Append(new string('-', width + 2));
                builder.Append("+");
            }

            return builder.ToString();
        }

        // Menyusun satu baris data TXT dengan padding agar setiap kolom tetap sejajar.

        private string BuildTxtRow(string[] values, int[] columnWidths)
        {
            // Membentuk satu baris teks dari kumpulan nilai kolom.
            // Nilai setiap kolom dipotong atau diberi padding agar sejajar dengan kolom lain.

            StringBuilder builder = new StringBuilder();

            builder.Append("|");

            for (int i = 0; i < columnWidths.Length; i++)
            {
                string value = i < values.Length ? values[i] : string.Empty;
                value = LimitTxtValue(value, columnWidths[i]);

                builder.Append(" ");
                builder.Append(value.PadRight(columnWidths[i]));
                builder.Append(" |");
            }

            return builder.ToString();
        }

        // Mengubah nilai database menjadi teks yang aman dan mudah dibaca di file TXT.

        private string FormatTxtValue(object value)
        {
            // Mengubah nilai object menjadi teks yang aman untuk ditulis ke file TXT.
            // Format angka dan tanggal dibuat lebih mudah dibaca dibandingkan nilai mentah dari database.

            if (value == null || value == DBNull.Value)
            {
                return string.Empty;
            }

            if (value is DateTime dateTime)
            {
                return dateTime.ToString("dd/MM/yyyy HH:mm:ss");
            }

            if (value is decimal decimalValue)
            {
                return decimalValue.ToString("0.##");
            }

            if (value is double doubleValue)
            {
                return doubleValue.ToString("0.##");
            }

            if (value is float floatValue)
            {
                return floatValue.ToString("0.##");
            }

            return Convert.ToString(value)
                .Replace("\r", " ")
                .Replace("\n", " ")
                .Trim();
        }

        // Membatasi panjang teks agar kolom TXT tidak terlalu melebar.

        private string LimitTxtValue(string value, int maxLength)
        {
            // Membatasi panjang teks agar tabel TXT tetap memiliki layout yang stabil.
            // Jika nilai terlalu panjang, karakter akhir diganti elipsis sederhana.

            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            if (value.Length <= maxLength)
            {
                return value;
            }

            if (maxLength <= 3)
            {
                return value.Substring(0, maxLength);
            }

            return value.Substring(0, maxLength - 3) + "...";
        }

        // Mengekspor Crystal Report ke file PDF.

        private void ExportReportToPdf()
        {
            // Bagian ini menjalankan salah satu alur export atau preview laporan.
            // Validasi dan konversi data dilakukan sebelum hasil ditampilkan atau disimpan.

            LoadSelectedReport();

            if (currentReportDocument == null)
            {
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Title = "Export Report";
                saveFileDialog.Filter = "PDF File (*.pdf)|*.pdf";
                saveFileDialog.FileName = currentDefaultFileName;

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    currentReportDocument.ExportToDisk(
                        ExportFormatType.PortableDocFormat,
                        saveFileDialog.FileName);

                    MessageBox.Show("Report berhasil diexport ke PDF.",
                        "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // Mengekspor daftar produk ke file CSV.

        private void ExportProductListToCsv()
        {
            // Mengambil ulang data produk sesuai filter terakhir sebelum ditulis ke CSV.
            // Preview diperbarui lebih dahulu supaya tampilan user sesuai dengan data yang diexport.

            string reportType = cmbReportType.Text;
            if (reportType != "Inventory Report" && reportType != "Low Stock Report")
            {
                MessageBox.Show("Export CSV daftar produk hanya tersedia untuk Inventory Report dan Low Stock Report.",
                    "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            currentInventoryData = BuildInventoryReportData(reportType);
            lblRecordCount.Text = $"Data: {currentInventoryData.Count} item";

            if (currentInventoryData.Count == 0)
            {
                MessageBox.Show("Tidak ada data produk yang bisa diexport ke CSV.",
                    "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            currentPreviewTable = ConvertInventoryToCsvDataTable(currentInventoryData);
            ShowDataGridPreview(currentPreviewTable);
            lblViewerTitle.Text = "CSV Product List Preview";

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Title = "Export Product List to CSV";
                saveFileDialog.Filter = "CSV File (*.csv)|*.csv";
                saveFileDialog.FileName = reportType == "Low Stock Report"
                    ? "Low_Stock_Product_List.csv"
                    : "Inventory_Product_List.csv";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    WriteProductCsvFile(currentInventoryData, saveFileDialog.FileName);

                    MessageBox.Show("Daftar produk berhasil diexport ke CSV.",
                        "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // Menulis daftar produk ke file CSV sesuai filter inventory yang sedang aktif.

        private void WriteProductCsvFile(List<InventoryReportItem> data, string filePath)
        {
            // Menulis header CSV dan setiap baris produk ke file output.
            // Setiap nilai melewati CsvEscape agar koma, kutip, dan baris baru tidak merusak format CSV.

            using (FileStream fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            using (StreamWriter writer = new StreamWriter(fileStream, Encoding.UTF8))
            {
                writer.WriteLine("No,Product Name,Barcode,Category,Price,Quantity,Stock Status");

                int number = 1;
                foreach (InventoryReportItem item in data)
                {
                    writer.WriteLine(string.Join(",", new string[]
                    {
                        CsvEscape(number.ToString()),
                        CsvEscape(item.ProductName),
                        CsvEscape(item.Barcode),
                        CsvEscape(item.Category),
                        CsvEscape(item.Price.ToString("0.##")),
                        CsvEscape(item.Quantity.ToString()),
                        CsvEscape(GetCsvStockStatus(item))
                    }));

                    number++;
                }
            }
        }

        // Membersihkan nilai CSV agar koma, kutip, dan baris baru tidak merusak struktur file.

        private string CsvEscape(string value)
        {
            // Membersihkan nilai teks sebelum ditulis ke file CSV.
            // Nilai yang mengandung koma, kutip, atau enter akan diberi tanda kutip sesuai aturan umum CSV.

            if (value == null)
            {
                return string.Empty;
            }

            bool mustQuote = value.Contains(",") || value.Contains("\"") ||
                value.Contains("\r") || value.Contains("\n");

            // Tanda kutip di dalam teks digandakan agar tetap valid ketika dibaca sebagai CSV.
            value = value.Replace("\"", "\"\"");

            // Jika nilai mengandung karakter khusus CSV, nilai dibungkus dengan tanda kutip.
            return mustQuote ? $"\"{value}\"" : value;
        }

        // Mengatur ulang filter ke nilai awal.

        private void btnResetFilter_Click(object sender, EventArgs e)
        {
            // Mengembalikan seluruh filter ke nilai awal.
            // Preview dibersihkan agar data lama tidak terlihat setelah filter di-reset.

            txtKeyword.Clear();
            cmbReportType.SelectedIndex = 0;
            cmbStockStatus.SelectedIndex = 0;
            cmbSortBy.SelectedIndex = 0;
            cmbMovementType.SelectedIndex = 0;
            cmbExportFormat.SelectedIndex = 0;
            dtpStartDate.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpEndDate.Value = DateTime.Today;

            ClearPreviewOnly();
            UpdateFilterState();
        }

        // Membersihkan area preview tanpa mengubah pilihan filter.

        private void ClearPreviewOnly()
        {
            // Membersihkan area preview tanpa menutup form.
            // ReportDocument aktif juga ditutup agar resource Crystal Report tidak tertahan.

            lblRecordCount.Text = "Data: 0 item";
            lblViewerTitle.Text = "Crystal Report Preview";
            currentPreviewTable = null;
            txtTxtFilePreview.Clear();
            txtTxtFilePreview.Visible = false;
            dgvPreviewData.DataSource = null;
            dgvPreviewData.Visible = false;
            crystalReportViewer1.Visible = true;
            crystalReportViewer1.ReportSource = null;
            CloseCurrentReport();
        }

        // Menutup ReportDocument aktif agar resource Crystal Report dilepas.

        private void CloseCurrentReport()
        {
            // Menutup dan membuang ReportDocument yang sedang aktif.
            // Langkah ini penting karena Crystal Report memakai resource unmanaged yang harus dilepas manual.

            if (currentReportDocument != null)
            {
                currentReportDocument.Close();
                currentReportDocument.Dispose();
                currentReportDocument = null;
            }
        }

        // Membersihkan teks agar aman digunakan sebagai bagian nama file.

        private string NormalizeFilePart(string value)
        {
            // Menyiapkan teks agar aman dipakai sebagai bagian nama file.
            // Spasi diganti underscore dan nilai kosong diganti ALL untuk menghindari nama file kosong.

            if (string.IsNullOrWhiteSpace(value))
            {
                return "ALL";
            }

            return value.Trim().Replace(" ", "_").ToUpperInvariant();
        }

        // Membersihkan resource Crystal Report ketika form export ditutup.

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            // Bagian ini menjalankan salah satu alur export atau preview laporan.
            // Validasi dan konversi data dilakukan sebelum hasil ditampilkan atau disimpan.

            CloseCurrentReport();
            base.OnFormClosed(e);
        }

        // Menangani klik pada preview DataGridView jika nantinya diperlukan aksi tambahan.

        private void dgvPreviewData_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

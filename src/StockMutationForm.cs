using System;
using System.Data;
using System.Linq;
using System.Data.SqlClient;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using AForge.Video.DirectShow;
namespace StockEase
{
    // Namespace ini diseragamkan ke StockEase agar konsisten dengan RootNamespace project.
	public partial class StockMutationForm : Form
	{
		BarcodeScanner scanner;
		//List<StockMutation> listMutation = new List<StockMutation>();
		StockRepository repo = new StockRepository();
		// Connection string menunjuk ke database utama StockEase_Part1.
		// Nilai ini digunakan oleh method repository setiap kali membuka koneksi SQL Server.
		private readonly string connectionString =
	@"Server=localhost\SQLEXPRESS;Database=StockEase_Part1;Trusted_Connection=True;TrustServerCertificate=True;";

		private BindingSource mutationBindingSource = new BindingSource();

		private int selectedProductId = 0;
		private DateTime lastScanTime = DateTime.MinValue;

		private FilterInfo selectedDevice;

		string barcode;

        private FilterInfo SelectCameraByKeyword(FilterInfoCollection devices, string keyword)
        {
            /*
             Method ini memilih kamera berdasarkan nama device.
             Untuk demo, StockEase diarahkan memakai Integrated Camera agar tidak bentrok
             dengan webcam tambahan yang dipakai Discord.
            */

            if (devices == null || devices.Count == 0)
            {
                return null;
            }

            foreach (FilterInfo device in devices)
            {
                if (device.Name.ToLowerInvariant().Contains(keyword.ToLowerInvariant()))
                {
                    return device;
                }
            }

            return null;
        }

        // Constructor StockMutationForm menyiapkan form mutasi stok dan perangkat scanner barcode.

        public StockMutationForm()
		{
			// Form ini menyiapkan input mutasi stok serta scanner barcode untuk mencari produk.
			// Inisialisasi dilakukan di constructor agar kontrol siap saat event Load berjalan.
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			InitializeComponent();

			numQty.Minimum = 1;
			numQty.Maximum = decimal.MaxValue;
			numQty.Value = 1;

			if (IsDesignMode())
			{
				return;
			}

			scanner = new BarcodeScanner();
            scanner.OnBarcodeDetected += HandleBarcodeDetected;
            scanner.OnFrameReady += UpdateCameraFrame;

            SetupMutationGrid();

            dataGridView1.DataSource = mutationBindingSource;

            LoadMutationGrid();
            SetupMutationGrid();

			dataGridView1.DataSource = mutationBindingSource;

			LoadMutationGrid();

            var devices = new FilterInfoCollection(FilterCategory.VideoInputDevice);

            if (devices.Count == 0)
            {
                MessageBox.Show("No camera found");
                return;
            }

            /*
             USB Webcam dipakai untuk Discord, sehingga tidak terjadi konflik kamera.
            */
            //selectedDevice = SelectCameraByKeyword(devices, "DV20");
            selectedDevice = SelectCameraByKeyword(devices, "Integrated Camera");

            if (selectedDevice == null)
            {
                MessageBox.Show("DV20 USB CAMERA tidak ditemukan.");
                return;
            }

            lblStatus.Text = "Camera selected: " + selectedDevice.Name;

            //lblStatus.Text = "Camera selected: " + selectedDevice.Name;

            //string cameraList = "";

            //for (int i = 0; i < devices.Count; i++)
            //{
            //    cameraList += i + " - " + devices[i].Name + Environment.NewLine;
            //}

            //MessageBox.Show(cameraList, "Detected Camera Devices");
        }

		// Mengecek apakah form sedang dibuka melalui Visual Studio Designer, bukan saat aplikasi berjalan.

		private bool IsDesignMode()
		{
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			return LicenseManager.UsageMode == LicenseUsageMode.Designtime || (Site != null && Site.DesignMode);
		}

		// Menyiapkan format awal grid mutasi stok.

		private void SetupMutationGrid()
		{
		    // Menyiapkan DataGridView untuk menampilkan histori mutasi stok.
		    // Pengaturan ini dilakukan sekali agar kolom, warna, dan format angka konsisten.

			dataGridView1.AutoGenerateColumns = true;
			dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView1.MultiSelect = false;
			dataGridView1.ReadOnly = true;
			dataGridView1.AllowUserToAddRows = false;
			dataGridView1.AllowUserToDeleteRows = false;
			dataGridView1.RowHeadersVisible = false;
			dataGridView1.BackgroundColor = Color.White;
			dataGridView1.BorderStyle = BorderStyle.FixedSingle;

			dataGridView1.ColumnHeadersHeight = 34;
			dataGridView1.RowTemplate.Height = 30;

			dataGridView1.EnableHeadersVisualStyles = false;
			dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
			dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
			dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);

			dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 9);
			dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
			dataGridView1.DefaultCellStyle.SelectionForeColor = Color.White;

			dataGridView1.CellFormatting += dataGridView1_CellFormatting;
		}

		// Menangani event dataGridView1_CellFormatting dari kontrol UI.

		private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
		{
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			if (e.RowIndex < 0 || e.Value == null)
				return;

			if (dataGridView1.Columns[e.ColumnIndex].Name == "Type")
			{
				string type = e.Value.ToString();

				if (type.Equals("IN", StringComparison.OrdinalIgnoreCase))
				{
					e.CellStyle.ForeColor = Color.Green;
					e.CellStyle.Font = new Font(dataGridView1.Font, FontStyle.Bold);
				}
				else if (type.Equals("OUT", StringComparison.OrdinalIgnoreCase))
				{
					e.CellStyle.ForeColor = Color.Red;
					e.CellStyle.Font = new Font(dataGridView1.Font, FontStyle.Bold);
				}
			}
		}

		// Mengatur header dan lebar kolom grid mutasi.

		private void FormatMutationGridColumns()
		{
		    // Memberi nama header dan lebar kolom agar riwayat mutasi lebih mudah dibaca.
		    // Kolom teknis yang tidak dibutuhkan user dapat disembunyikan atau dipersempit.

			if (dataGridView1.Columns.Contains("ID"))
			{
				dataGridView1.Columns["ID"].Visible = false;
			}

			if (dataGridView1.Columns.Contains("Product Name"))
			{
				dataGridView1.Columns["Product Name"].FillWeight = 220;
			}

			if (dataGridView1.Columns.Contains("Type"))
			{
				dataGridView1.Columns["Type"].FillWeight = 70;
			}

			if (dataGridView1.Columns.Contains("Qty"))
			{
				dataGridView1.Columns["Qty"].FillWeight = 70;
				dataGridView1.Columns["Qty"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			}

			if (dataGridView1.Columns.Contains("Before Stock"))
			{
				dataGridView1.Columns["Before Stock"].FillWeight = 100;
				dataGridView1.Columns["Before Stock"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			}

			if (dataGridView1.Columns.Contains("After Stock"))
			{
				dataGridView1.Columns["After Stock"].FillWeight = 100;
				dataGridView1.Columns["After Stock"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			}

			if (dataGridView1.Columns.Contains("Date"))
			{
				dataGridView1.Columns["Date"].FillWeight = 130;
				dataGridView1.Columns["Date"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
			}
		}

		// Memuat daftar mutasi stok ke grid.

		private void LoadMutationGrid(int productId = 0)
		{
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			try
			{
				using (SqlConnection conn = new SqlConnection(connectionString))
				{
					conn.Open();

					string query = @"
                SELECT TOP 50
                    sm.mutationId AS ID,
                    p.productName AS [Product Name],
                    sm.movementType AS Type,
                    sm.quantity AS Qty,
                    sm.beforeStock AS [Before Stock],
                    sm.afterStock AS [After Stock],
                    sm.createdDate AS Date
                FROM StockMutation sm
                JOIN Products p ON sm.ProductId = p.ProductId
                WHERE (@ProductId = 0 OR sm.ProductId = @ProductId)
                ORDER BY sm.createdDate DESC;
            ";

					using (SqlCommand cmd = new SqlCommand(query, conn))
					{
						cmd.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;

						SqlDataAdapter adapter = new SqlDataAdapter(cmd);
						DataTable dt = new DataTable();
						adapter.Fill(dt);

						mutationBindingSource.DataSource = dt;
						FormatMutationGridColumns();
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Gagal memuat data mutasi: " + ex.Message);
			}
		}

		// Menangani event button2_Click dari kontrol UI.

		private void button2_Click(object sender, EventArgs e)
		{
            // Method form ini menangani interaksi user pada tampilan WinForms.
            // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

            if (scanner == null)
            {
                scanner = new BarcodeScanner();
                scanner.OnBarcodeDetected += HandleBarcodeDetected;
                scanner.OnFrameReady += UpdateCameraFrame;
            }

            if (selectedDevice == null)
            {
                MessageBox.Show("No camera device selected.");
                return;
            }

            try
            {
                scanner.StartCamera(selectedDevice);
                lblStatus.Text = "Scanning using: " + selectedDevice.Name;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal membuka kamera: " + ex.Message);
            }
        }

		// Menangani event button1_Click dari kontrol UI.

		private void button1_Click(object sender, EventArgs e)
		{
            // Method form ini menangani interaksi user pada tampilan WinForms.
            // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

            StopScannerAndClearPreview();
        }

        private void StopScannerAndClearPreview()
        {
            /*
             Method ini menghentikan kamera dan membersihkan preview.
             Image lama dibuang agar preview tidak menyimpan frame terakhir
             dan resource gambar tidak menumpuk di memory.
            */

            scanner?.StopCamera();

            if (pictureBox1.Image != null)
            {
                Image oldImage = pictureBox1.Image;
                pictureBox1.Image = null;
                oldImage.Dispose();
            }

            lblStatus.Text = "Camera stopped.";
        }

        private void button3_Click(object sender, EventArgs e) // IN
		{
			ProcessMutation("IN");
		}

		private void button4_Click(object sender, EventArgs e) // OUT
		{
			ProcessMutation("OUT");
		}

		// Menampilkan frame kamera terbaru pada PictureBox.

		private void UpdateCameraFrame(Bitmap frame)
		{
            // Method form ini menangani interaksi user pada tampilan WinForms.
            // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

            if (frame == null || pictureBox1 == null || pictureBox1.IsDisposed)
            {
                return;
            }

            if (pictureBox1.InvokeRequired)
            {
                pictureBox1.BeginInvoke(new Action(() => UpdateCameraFrame(frame)));
                return;
            }

            Image oldImage = pictureBox1.Image;
            pictureBox1.Image = frame;
            oldImage?.Dispose();

            lblStatus.Text = "Camera active: " + selectedDevice.Name;
        }

		// Menangani barcode yang berhasil terbaca dari kamera.

		private void HandleBarcodeDetected(string code)
		{
		    // Menerima hasil barcode dari kamera lalu membersihkan nilainya.
		    // Invoke digunakan bila callback kamera berjalan di thread berbeda dari UI WinForms.

			if (InvokeRequired)
			{
				BeginInvoke(new Action(() => HandleBarcodeDetected(code)));
				return;
			}

			barcode = CleanBarcode(code);
			txtBarcode.Text = barcode;

			LoadProductData(barcode);
		}

		// Membersihkan karakter tambahan dari hasil pembacaan barcode.

		private string CleanBarcode(string barcodeValue)
		{
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			if (string.IsNullOrWhiteSpace(barcodeValue))
			{
				return string.Empty;
			}

			return new string(barcodeValue.Trim().Where(c => !char.IsControl(c)).ToArray());
		}


		// Menyimpan mutasi stok masuk atau keluar.


		private void ProcessMutation(string type)
		{
		    // Membaca input jumlah mutasi, barcode, dan tipe transaksi dari form.
		    // Validasi dilakukan sebelum data disimpan agar stok tidak berubah karena input kosong atau tidak valid.

			try
			{
				if (string.IsNullOrWhiteSpace(barcode))
				{
					MessageBox.Show("Scan barcode terlebih dahulu.");
					return;
				}

				if (numQty.Value <= 0)
				{
					MessageBox.Show("Qty harus lebih dari 0.");
					return;
				}

				StockRepository stockRepo = new StockRepository();
				ProductDataRepository handler = new ProductDataRepository();

				var product = handler.GetProductByBarCode(barcode);

				if (product == null)
				{
					MessageBox.Show("Product not found");
					return;
				}

				int currentStock = stockRepo.GetCurrentStockByProductId(product.ProductId);
				int qty = Convert.ToInt32(numQty.Value);

				if (type == "OUT" && qty > currentStock)
				{
					MessageBox.Show("Stock tidak cukup!");
					return;
				}

				int afterStock = type == "IN"
					? currentStock + qty
					: currentStock - qty;

				StockMutation newMutation = new StockMutation(
					product.ProductId,
					type,
					qty,
					currentStock,
					afterStock,
					txtReference.Text,
					txtNote.Text,
					DateTime.Now
				);

				repo.AddStockMutation(newMutation);

				txtStok.Text = afterStock.ToString("N0");

				lblStatus.Text = type == "IN"
					? "Stock berhasil ditambahkan"
					: "Stock berhasil dikurangi";

				// refresh grid dari database, bukan dari list sementara
				LoadMutationGrid(product.ProductId);

				ClearInputAfterMutation();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		// Memuat data produk ke form berdasarkan input barcode/kode.

		private void LoadProductData(string barcode)
		{
		    // Mencari produk berdasarkan barcode atau kode produk yang dimasukkan user.
		    // Jika produk ditemukan, data dasar produk dan stok saat ini ditampilkan ke form.

			try
			{
				string cleanBarcode = CleanBarcode(barcode);
				this.barcode = cleanBarcode;
				txtBarcode.Text = cleanBarcode;

				if (string.IsNullOrWhiteSpace(cleanBarcode))
				{
					return;
				}

				ProductDataRepository handler = new ProductDataRepository();
				StockRepository stockRepo = new StockRepository();

				var product = handler.GetProductByBarCode(cleanBarcode);

				if (product == null)
				{
					MessageBox.Show("Product not found");
					ClearFields();
					selectedProductId = 0;
					return;
				}

				selectedProductId = product.ProductId;

				int currentStock = stockRepo.GetCurrentStockByProductId(product.ProductId);

				txtBarcode.Text = cleanBarcode;
				txtNama.Text = product.ProductName;
				txtStok.Text = currentStock.ToString("N0");

				lblStatus.Text = "Product found: " + product.ProductName;

				// tampilkan riwayat mutasi barang yang baru discan
				LoadMutationGrid(product.ProductId);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		// Membersihkan field input pada form.

		private void ClearFields()
		{
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			txtBarcode.Clear();
			txtNama.Clear();
			txtStok.Clear();
			numQty.Value = 1;
		}

		// Membersihkan input setelah mutasi berhasil disimpan.

		private void ClearInputAfterMutation()
		{
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			txtReference.Clear();
			txtNote.Clear();
			numQty.Value = 1;
		}

		// Menangani event label2_Click dari kontrol UI.

		private void label2_Click(object sender, EventArgs e)
		{

		}

		private void txtBarcode_TextChanged(object sender, EventArgs e)
		{

		}

		private void textBox1_TextChanged(object sender, EventArgs e)
		{

		}

		private void label5_Click(object sender, EventArgs e)
		{

		}

		private void autoLabel1_Click(object sender, EventArgs e)
		{

		}
		protected override void OnFormClosing(FormClosingEventArgs e)
		{
            // Method form ini menangani interaksi user pada tampilan WinForms.
            // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

            StopScannerAndClearPreview();
            scanner?.Dispose();
            scanner = null;

            base.OnFormClosing(e);
        }

        private FilterInfo SelectPhysicalCamera(FilterInfoCollection devices)
        {
            /*
             Method ini memilih kamera fisik dari daftar device kamera.
             Beberapa komputer memiliki virtual camera seperti OBS, DroidCam, Iriun,
             atau Snap Camera. Jika aplikasi langsung memakai devices[0], kamera yang
             terpilih bisa bukan webcam asli sehingga preview dapat tampil hijau dan
             indikator kamera fisik tidak menyala.
            */

            if (devices == null || devices.Count == 0)
            {
                return null;
            }

            foreach (FilterInfo device in devices)
            {
                string deviceName = device.Name.ToLowerInvariant();

                bool isVirtualCamera =
                    deviceName.Contains("obs") ||
                    deviceName.Contains("virtual") ||
                    deviceName.Contains("droidcam") ||
                    deviceName.Contains("iriun") ||
                    deviceName.Contains("snap") ||
                    deviceName.Contains("manycam");

                if (!isVirtualCamera)
                {
                    return device;
                }
            }

            return devices[0];
        }

    }
}

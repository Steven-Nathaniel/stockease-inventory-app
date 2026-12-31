using AForge.Video.DirectShow;
using System.ComponentModel;
using System;
using System.Diagnostics;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;
using ZXing.QrCode.Internal;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace StockEase
{
    // Namespace ini diseragamkan ke StockEase agar konsisten dengan RootNamespace project.
        public partial class ProductEditorForm : Form
    {
        private int selectedProductId; // Menyimpan ID produk yang sedang diedit	
        private readonly ProductDataRepository productRepository = new ProductDataRepository();
		private bool isEditMode = false;
		private Product _selectedProduct; // Variabel penampung di level class
		private FilterInfo selectedDevice;
		BarcodeScanner scanner;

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

        private FilterInfo SelectPhysicalCamera(FilterInfoCollection devices)
        {
            /*
             Method ini memilih kamera fisik dari daftar device kamera.
             Device seperti NVIDIA Broadcast, OBS, Virtual Camera, DroidCam,
             dan aplikasi kamera virtual lain dilewati agar aplikasi tidak salah
             memilih kamera non-fisik.
            */

            if (devices == null || devices.Count == 0)
            {
                return null;
            }

            foreach (FilterInfo device in devices)
            {
                string deviceName = device.Name.ToLowerInvariant();

                bool isVirtualCamera =
                    deviceName.Contains("nvidia") ||
                    deviceName.Contains("broadcast") ||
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

        // Constructor ProductEditorForm menyiapkan form tambah/edit produk serta dependency yang dibutuhkan.
        public ProductEditorForm() : this(null)
		{
			// Constructor tanpa parameter dipakai untuk mode tambah produk baru dan kebutuhan Designer.
			// Pemanggilan diarahkan ke constructor utama dengan nilai produk kosong.
		    // Constructor menyiapkan form input produk dan menerima data produk opsional untuk mode edit.
		    // Jika parameter produk kosong, form berjalan sebagai mode tambah produk baru.

		}

		public ProductEditorForm(Product product)
		{
		    // Constructor menyiapkan form input produk dan menerima data produk opsional untuk mode edit.
		    // Jika parameter produk kosong, form berjalan sebagai mode tambah produk baru.

			InitializeComponent();

			editMode(product);

			if (IsDesignMode())
			{
				return;
			}

            scanner = new BarcodeScanner();
            scanner.OnBarcodeDetected += HandleBarcodeDetected;
            scanner.OnFrameReady += UpdateCameraFrame;

           

            var devices = new FilterInfoCollection(FilterCategory.VideoInputDevice);

            if (devices.Count == 0)
            {
                MessageBox.Show("No camera found");
                return;
            }

            /*
             USB Webcam dipakai untuk Discord, sehingga tidak terjadi konflik kamera.
            */
            selectedDevice = SelectCameraByKeyword(devices, "DV20");

            if (selectedDevice == null)
            {
                MessageBox.Show("DV20 USB CAMERA tidak ditemukan.");
                return;
            }

            //lblStatus.Text = "Camera selected: " + selectedDevice.Name;
        }

		// Mengecek apakah form sedang dibuka melalui Visual Studio Designer, bukan saat aplikasi berjalan.

		private bool IsDesignMode()
		{
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			return LicenseManager.UsageMode == LicenseUsageMode.Designtime || (Site != null && Site.DesignMode);
		}

		// Menangani proses awal saat ProductEditorForm dibuka.

		private void ProductEditorForm_Load(object sender, EventArgs e)
        {
		    // Saat form dibuka, data produk lama dimuat jika form berada dalam mode edit.
		    // Pengecekan DesignMode mencegah proses database berjalan ketika form dibuka melalui Designer.

}
		
		private void btnSimpan_Click(object sender, EventArgs e)
        {
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			

			// Validasi null atau whitespace untuk semua field yang diperlukan 
			if (string.IsNullOrWhiteSpace(Productname.Text) ||
				category.SelectedIndex == -1 ||
				unit.SelectedIndex == -1)
			{
				MessageBox.Show("Isi semua field yang diperlukan!");
				return;
			}
			// 1. Validasi dan konversi harga (Mencegah FormatException)
			decimal costPriceValue;
			decimal sellingPriceValue;

			if (!decimal.TryParse(Costprice.Text, out costPriceValue) ||
				!decimal.TryParse(Sellingprice.Text, out sellingPriceValue))
			{
				MessageBox.Show("Harga harus berupa angka yang valid!");
				return;
			}

			if (costPriceValue <= 0 || sellingPriceValue <= 0)
			{
				MessageBox.Show("Harga tidak boleh 0!");
				return;
			}

			try
			{
				// 2. Tryparse untuk memastikan input harga valid (Mencegah FormatException) dan memberikan feedback yang jelas jika tidak valid
				bool isHargaModalValid = decimal.TryParse(Costprice.Text, out costPriceValue);
				bool isHargaJualValid = decimal.TryParse(Sellingprice.Text, out sellingPriceValue);

				if (!isHargaModalValid || !isHargaJualValid)
				{
					MessageBox.Show("Harga harus berupa angka yang valid!");
					return;
				}

				// 3. Pastikan Tanggal terisi dengan benar (Mencegah SqlDateTime Overflow)
				DateTime createdDate = DateTime.Now;
				DateTime modifiedDate = DateTime.Now;
				string barcode = txtBarcode.Text.Trim();


				// 4. Inisialisasi Objek (pastikan urutan tidak terbalik)
				Product newProduct = new Product(
                    isEditMode ? selectedProductId : 0,
                    Productcode.Text,
                    Productname.Text,
                    category.Text,
                    costPriceValue,
                    sellingPriceValue,
                    unit.Text,
                    description.Text,
                    isactive.Checked,
                    DateTime.Now,
                    DateTime.Now,
                    barcode
                );

                // parse quantity correctly
                if (!int.TryParse(quantity.Text, out int initialStock))
                {
                    MessageBox.Show("Quantity harus berupa angka yang valid!");
                    return;
                }
				// 5. Simpan ke Database melalui Handler
				if (isEditMode) // Jika dalam mode edit, update produk yang sudah ada
				{
					
                    productRepository.UpdateProduct(newProduct, initialStock);
                    MessageBox.Show("Produk dan stock berhasil diperbarui!");
                }
                else // Jika dalam mode tambah, tambahkan produk baru
                {
                    productRepository.AddProduct(newProduct, initialStock);
                    MessageBox.Show("Produk berhasil ditambahkan!");
                }

				this.DialogResult = DialogResult.OK;
				this.Close();
			}
			catch (Exception ex)
			{
				// Menampilkan pesan error yang lebih detail jika terjadi masalah database
				MessageBox.Show($"Terjadi kesalahan: {ex.Message}\n\nDetail: {ex.InnerException?.Message}");
            }
		}

        // Menangani event btnBatal_Click dari kontrol UI.

        private void btnBatal_Click(object sender, EventArgs e)
        {
            // Method form ini menangani interaksi user pada tampilan WinForms.
            // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

            this.Close();
        }

        // Menangani event textBoxDeskripsi_TextChanged dari kontrol UI.

        private void textBoxDeskripsi_TextChanged(object sender, EventArgs e)
        {

        }

		private void SellingPrice_TextChanged(object sender, EventArgs e)
		{

		}

		private void ProductCode_TextChanged(object sender, EventArgs e)
		{

		}

		private void ProductName_TextChanged(object sender, EventArgs e)
		{

		}

		private void Category_SelectedIndexChanged(object sender, EventArgs e)
		{

		}

		private void Unit_SelectedIndexChanged(object sender, EventArgs e)
		{

		}

		private void CostPrice_TextChanged(object sender, EventArgs e)
		{

		}

		private void Quantity_TextChanged(object sender, EventArgs e)
		{

		}

		private void isActive_CheckedChanged(object sender, EventArgs e)
		{

		}

		public void getSelectedProduct(Product product)
		{
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			if (_selectedProduct != null)
			{
				isEditMode = true;
				selectedProductId = _selectedProduct.ProductId; // Mengambil ID untuk update

				// Mengisi UI dengan data objek (Gunakan _selectedProduct)
				Productcode.Text = _selectedProduct.ProductCode;
				Productname.Text = _selectedProduct.ProductName;
				category.Text = _selectedProduct.CategoryId.ToString();
				Costprice.Text = _selectedProduct.CostPrice.ToString();
				Sellingprice.Text = _selectedProduct.SellingPrice.ToString();
				unit.Text = _selectedProduct.Unit;
				description.Text = _selectedProduct.Description;
				isactive.Checked = _selectedProduct.IsActive;
				txtBarcode.Text = _selectedProduct.Barcode.ToString();
				btnSave.Text = "Update";
			}
		}

		// Mengaktifkan mode edit dan mengisi input berdasarkan produk yang dipilih dari daftar.

		public void editMode(Product product)
		{
		    // Mengisi seluruh kontrol input menggunakan nilai dari objek produk yang dipilih.
		    // Mode ini membedakan proses update dari proses tambah produk baru.

			if (product != null)
			{
				isEditMode = true;
				this._selectedProduct = product;
				selectedProductId = product.ProductId;
				btnSave.Text = "Update";

				// Populate UI only when we have a product
				Productcode.Text = _selectedProduct.ProductCode;
				Productname.Text = _selectedProduct.ProductName;
				category.Text = _selectedProduct.CategoryId?.ToString();
				Costprice.Text = _selectedProduct.CostPrice.ToString();
				Sellingprice.Text = _selectedProduct.SellingPrice.ToString();
				unit.Text = _selectedProduct.Unit;
				description.Text = _selectedProduct.Description;
				isactive.Checked = _selectedProduct.IsActive;
				txtBarcode.Text = _selectedProduct.Barcode.ToString();

				// Load current stock quantity from database
				StockRepository stockRepo = new StockRepository();
				int currentStock = stockRepo.GetCurrentStockByProductId(selectedProductId);
				quantity.Text = currentStock.ToString();
			}
			else
			{
				// New product: clear form and reset state
				isEditMode = false;
				_selectedProduct = null;
				selectedProductId = 0;
				btnSave.Text = "Simpan";
				ClearForm(); // or inline clearing
			}
		}

		// Membersihkan nilai input agar form dapat digunakan kembali untuk data produk baru.

		public void ClearForm()
		{
		    // Membersihkan seluruh input agar form kembali ke kondisi kosong.
		    // Nilai default dipasang ulang agar user bisa memasukkan produk berikutnya tanpa sisa data lama.

			Productcode.Text = "";
			Productname.Text = "";
			category.Text = "";
			Costprice.Text = "";
			Sellingprice.Text = "";
			unit.Text = "";
			description.Text = "";
			isactive.Checked = false;
			isEditMode = false; // Reset mode edit
			txtBarcode.Text = "";
			btnSave.Text = "Simpan"; // Reset teks tombol
		}

		// Menangani event button1_Click dari kontrol UI.

		private void button1_Click(object sender, EventArgs e)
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
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal membuka kamera: " + ex.Message);
            }
        }

		// Menangani barcode yang berhasil terbaca dari kamera.

		private void HandleBarcodeDetected(string code)
		{
		    // Mengambil barcode hasil scan kamera dan memanggil proses pencarian produk.
		    // Callback kamera diamankan dengan Invoke agar tidak mengubah kontrol dari thread yang salah.

			if (InvokeRequired)
			{
				BeginInvoke(new Action(() => HandleBarcodeDetected(code)));
				return;
			}

			string cleanCode = CleanBarcode(code);
			txtBarcode.Text = cleanCode;

			// Untuk form tambah/edit produk, barcode baru tidak wajib sudah ada di database.
			// Jadi jangan dianggap error ketika barcode belum ditemukan.
			LoadProductData(cleanCode);
		}

		// Membersihkan karakter tambahan dari hasil pembacaan barcode.

		private string CleanBarcode(string barcode)
		{
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			if (string.IsNullOrWhiteSpace(barcode))
			{
				return string.Empty;
			}

			return new string(barcode.Trim().Where(c => !char.IsControl(c)).ToArray());
		}

		// Memuat data produk ke form berdasarkan input barcode/kode.

		private void LoadProductData(string barcode)
		{
		    // Mencari produk berdasarkan barcode lalu memuat data produk ke form editor.
		    // Proses ini membantu user mengedit produk tanpa harus memilih dari daftar manual.

			try
			{
				string cleanBarcode = CleanBarcode(barcode);
				txtBarcode.Text = cleanBarcode;

				if (string.IsNullOrWhiteSpace(cleanBarcode))
				{
					return;
				}

				ProductDataRepository handler = new ProductDataRepository();
				var product = handler.GetProductByBarCode(cleanBarcode);

				if (product == null)
				{
					// Barcode belum ada di database. Ini normal saat tambah produk baru.
					return;
				}

				if (!isEditMode || product.ProductId != selectedProductId)
				{
					MessageBox.Show("Barcode sudah terdaftar untuk produk: " + product.ProductName);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Gagal membaca barcode: " + ex.Message);
			}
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
		}

        // Membersihkan resource ketika form ditutup.

        private void StopScannerAndClearPreview()
        {
            scanner?.StopCamera();

            if (pictureBox1.Image != null)
            {
                Image oldImage = pictureBox1.Image;
                pictureBox1.Image = null;
                oldImage.Dispose();
            }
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
    }
}

namespace StockEase
{
    partial class ProductEditorForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
			this.lblName = new System.Windows.Forms.Label();
			this.Productname = new System.Windows.Forms.TextBox();
			this.Kategori = new System.Windows.Forms.Label();
			this.CPrice = new System.Windows.Forms.Label();
			this.Costprice = new System.Windows.Forms.TextBox();
			this.SPrice = new System.Windows.Forms.Label();
			this.Sellingprice = new System.Windows.Forms.TextBox();
			this.Qty = new System.Windows.Forms.Label();
			this.quantity = new System.Windows.Forms.TextBox();
			this.deskripsi = new System.Windows.Forms.Label();
			this.description = new System.Windows.Forms.TextBox();
			this.btnSave = new System.Windows.Forms.Button();
			this.btnCancel = new System.Windows.Forms.Button();
			this.category = new System.Windows.Forms.ComboBox();
			this.Satuan = new System.Windows.Forms.Label();
			this.unit = new System.Windows.Forms.ComboBox();
			this.Active = new System.Windows.Forms.Label();
			this.isactive = new System.Windows.Forms.CheckBox();
			this.Product = new System.Windows.Forms.Label();
			this.Productcode = new System.Windows.Forms.TextBox();
			this.txtBarcode = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.button1 = new System.Windows.Forms.Button();
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
			this.SuspendLayout();
			// 
			// lblName
			// 
			this.lblName.AutoSize = true;
			this.lblName.Location = new System.Drawing.Point(13, 62);
			this.lblName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblName.Name = "lblName";
			this.lblName.Size = new System.Drawing.Size(98, 16);
			this.lblName.TabIndex = 2;
			this.lblName.Text = "Nama Produk *";
			// 
			// Productname
			// 
			this.Productname.Location = new System.Drawing.Point(147, 58);
			this.Productname.Margin = new System.Windows.Forms.Padding(4);
			this.Productname.Name = "Productname";
			this.Productname.Size = new System.Drawing.Size(312, 22);
			this.Productname.TabIndex = 3;
			this.Productname.TextChanged += new System.EventHandler(this.ProductName_TextChanged);
			// 
			// Kategori
			// 
			this.Kategori.AutoSize = true;
			this.Kategori.Location = new System.Drawing.Point(13, 98);
			this.Kategori.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.Kategori.Name = "Kategori";
			this.Kategori.Size = new System.Drawing.Size(57, 16);
			this.Kategori.TabIndex = 4;
			this.Kategori.Text = "Kategori";
			// 
			// CPrice
			// 
			this.CPrice.AutoSize = true;
			this.CPrice.Location = new System.Drawing.Point(13, 174);
			this.CPrice.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.CPrice.Name = "CPrice";
			this.CPrice.Size = new System.Drawing.Size(94, 16);
			this.CPrice.TabIndex = 6;
			this.CPrice.Text = "Harga Modal *";
			// 
			// Costprice
			// 
			this.Costprice.Location = new System.Drawing.Point(147, 171);
			this.Costprice.Margin = new System.Windows.Forms.Padding(4);
			this.Costprice.Name = "Costprice";
			this.Costprice.Size = new System.Drawing.Size(312, 22);
			this.Costprice.TabIndex = 7;
			this.Costprice.TextChanged += new System.EventHandler(this.CostPrice_TextChanged);
			// 
			// SPrice
			// 
			this.SPrice.AutoSize = true;
			this.SPrice.Location = new System.Drawing.Point(13, 211);
			this.SPrice.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.SPrice.Name = "SPrice";
			this.SPrice.Size = new System.Drawing.Size(81, 16);
			this.SPrice.TabIndex = 8;
			this.SPrice.Text = "Harga Jual *";
			// 
			// Sellingprice
			// 
			this.Sellingprice.Location = new System.Drawing.Point(147, 208);
			this.Sellingprice.Margin = new System.Windows.Forms.Padding(4);
			this.Sellingprice.Name = "Sellingprice";
			this.Sellingprice.Size = new System.Drawing.Size(312, 22);
			this.Sellingprice.TabIndex = 9;
			this.Sellingprice.TextChanged += new System.EventHandler(this.SellingPrice_TextChanged);
			// 
			// Qty
			// 
			this.Qty.AutoSize = true;
			this.Qty.Location = new System.Drawing.Point(13, 248);
			this.Qty.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.Qty.Name = "Qty";
			this.Qty.Size = new System.Drawing.Size(58, 16);
			this.Qty.TabIndex = 10;
			this.Qty.Text = "Jumlah *";
			// 
			// quantity
			// 
			this.quantity.Location = new System.Drawing.Point(147, 245);
			this.quantity.Margin = new System.Windows.Forms.Padding(4);
			this.quantity.Name = "quantity";
			this.quantity.Size = new System.Drawing.Size(312, 22);
			this.quantity.TabIndex = 11;
			this.quantity.TextChanged += new System.EventHandler(this.Quantity_TextChanged);
			// 
			// deskripsi
			// 
			this.deskripsi.AutoSize = true;
			this.deskripsi.Location = new System.Drawing.Point(13, 285);
			this.deskripsi.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.deskripsi.Name = "deskripsi";
			this.deskripsi.Size = new System.Drawing.Size(64, 16);
			this.deskripsi.TabIndex = 12;
			this.deskripsi.Text = "Deskripsi";
			// 
			// description
			// 
			this.description.Location = new System.Drawing.Point(147, 281);
			this.description.Margin = new System.Windows.Forms.Padding(4);
			this.description.Multiline = true;
			this.description.Name = "description";
			this.description.Size = new System.Drawing.Size(312, 98);
			this.description.TabIndex = 13;
			this.description.TextChanged += new System.EventHandler(this.textBoxDeskripsi_TextChanged);
			// 
			// btnSave
			// 
			this.btnSave.Location = new System.Drawing.Point(13, 448);
			this.btnSave.Margin = new System.Windows.Forms.Padding(4);
			this.btnSave.Name = "btnSave";
			this.btnSave.Size = new System.Drawing.Size(120, 31);
			this.btnSave.TabIndex = 14;
			this.btnSave.Text = "Simpan";
			this.btnSave.Click += new System.EventHandler(this.btnSimpan_Click);
			// 
			// btnCancel
			// 
			this.btnCancel.Location = new System.Drawing.Point(162, 448);
			this.btnCancel.Margin = new System.Windows.Forms.Padding(4);
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.Size = new System.Drawing.Size(120, 31);
			this.btnCancel.TabIndex = 15;
			this.btnCancel.Text = "Batal";
			this.btnCancel.Click += new System.EventHandler(this.btnBatal_Click);
			// 
			// category
			// 
			this.category.FormattingEnabled = true;
			this.category.Items.AddRange(new object[] {
            "Makanan",
            "Minuman\t",
            "ATK",
            "Elektronik",
            "Kebersihan",
            "Aksesoris",
            "Bahan Baku",
            "Lainnya"});
			this.category.Location = new System.Drawing.Point(147, 98);
			this.category.Name = "category";
			this.category.Size = new System.Drawing.Size(121, 24);
			this.category.TabIndex = 16;
			this.category.SelectedIndexChanged += new System.EventHandler(this.Category_SelectedIndexChanged);
			// 
			// Satuan
			// 
			this.Satuan.AutoSize = true;
			this.Satuan.Location = new System.Drawing.Point(13, 133);
			this.Satuan.Name = "Satuan";
			this.Satuan.Size = new System.Drawing.Size(30, 16);
			this.Satuan.TabIndex = 17;
			this.Satuan.Text = "Unit";
			// 
			// unit
			// 
			this.unit.FormattingEnabled = true;
			this.unit.Items.AddRange(new object[] {
            "pcs",
            "box",
            "pack",
            "kg",
            "gram",
            "liter",
            "ml",
            "dus",
            "set"});
			this.unit.Location = new System.Drawing.Point(146, 133);
			this.unit.Name = "unit";
			this.unit.Size = new System.Drawing.Size(121, 24);
			this.unit.TabIndex = 18;
			this.unit.SelectedIndexChanged += new System.EventHandler(this.Unit_SelectedIndexChanged);
			// 
			// Active
			// 
			this.Active.AutoSize = true;
			this.Active.Location = new System.Drawing.Point(16, 392);
			this.Active.Name = "Active";
			this.Active.Size = new System.Drawing.Size(44, 16);
			this.Active.TabIndex = 19;
			this.Active.Text = "Active";
			// 
			// isactive
			// 
			this.isactive.AutoSize = true;
			this.isactive.Location = new System.Drawing.Point(147, 392);
			this.isactive.Name = "isactive";
			this.isactive.Size = new System.Drawing.Size(18, 17);
			this.isactive.TabIndex = 20;
			this.isactive.UseVisualStyleBackColor = true;
			this.isactive.CheckedChanged += new System.EventHandler(this.isActive_CheckedChanged);
			// 
			// Product
			// 
			this.Product.AutoSize = true;
			this.Product.Location = new System.Drawing.Point(13, 25);
			this.Product.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.Product.Name = "Product";
			this.Product.Size = new System.Drawing.Size(93, 16);
			this.Product.TabIndex = 0;
			this.Product.Text = "Kode Produk *";
			// 
			// Productcode
			// 
			this.Productcode.Location = new System.Drawing.Point(147, 21);
			this.Productcode.Margin = new System.Windows.Forms.Padding(4);
			this.Productcode.Name = "Productcode";
			this.Productcode.Size = new System.Drawing.Size(312, 22);
			this.Productcode.TabIndex = 1;
			this.Productcode.TextChanged += new System.EventHandler(this.ProductCode_TextChanged);
			// 
			// txtBarcode
			// 
			this.txtBarcode.Location = new System.Drawing.Point(359, 98);
			this.txtBarcode.Name = "txtBarcode";
			this.txtBarcode.Size = new System.Drawing.Size(100, 22);
			this.txtBarcode.TabIndex = 21;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(289, 101);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(64, 16);
			this.label1.TabIndex = 22;
			this.label1.Text = "Barcode*";
			// 
			// button1
			// 
			this.button1.Location = new System.Drawing.Point(359, 133);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(75, 23);
			this.button1.TabIndex = 23;
			this.button1.Text = "Scan";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			// 
			// pictureBox1
			// 
			this.pictureBox1.Location = new System.Drawing.Point(342, 145);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(10, 10);
			this.pictureBox1.TabIndex = 24;
			this.pictureBox1.TabStop = false;
			this.pictureBox1.Visible = false;
			// 
			// ProductEditorForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(536, 515);
			this.Controls.Add(this.pictureBox1);
			this.Controls.Add(this.button1);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.txtBarcode);
			this.Controls.Add(this.isactive);
			this.Controls.Add(this.Active);
			this.Controls.Add(this.unit);
			this.Controls.Add(this.Satuan);
			this.Controls.Add(this.category);
			this.Controls.Add(this.btnCancel);
			this.Controls.Add(this.btnSave);
			this.Controls.Add(this.description);
			this.Controls.Add(this.deskripsi);
			this.Controls.Add(this.quantity);
			this.Controls.Add(this.Qty);
			this.Controls.Add(this.Sellingprice);
			this.Controls.Add(this.SPrice);
			this.Controls.Add(this.Costprice);
			this.Controls.Add(this.CPrice);
			this.Controls.Add(this.Kategori);
			this.Controls.Add(this.Productname);
			this.Controls.Add(this.lblName);
			this.Controls.Add(this.Productcode);
			this.Controls.Add(this.Product);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.Margin = new System.Windows.Forms.Padding(4);
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "ProductEditorForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Tambah Produk";
			this.Load += new System.EventHandler(this.ProductEditorForm_Load);
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion
		private System.Windows.Forms.Label lblName;
		private System.Windows.Forms.Label Kategori;
		private System.Windows.Forms.Label CPrice;
		private System.Windows.Forms.Label SPrice;
		private System.Windows.Forms.Label Qty;
		private System.Windows.Forms.Label deskripsi;
		private System.Windows.Forms.Button btnCancel;
		private System.Windows.Forms.Label Satuan;
		private System.Windows.Forms.Label Active;
		private System.Windows.Forms.Label Product;
		public System.Windows.Forms.Button btnSave;
		public System.Windows.Forms.TextBox Productname;
		public System.Windows.Forms.ComboBox category;
		public System.Windows.Forms.ComboBox unit;
		public System.Windows.Forms.TextBox Costprice;
		public System.Windows.Forms.TextBox Sellingprice;
		public System.Windows.Forms.TextBox quantity;
		public System.Windows.Forms.TextBox description;
		public System.Windows.Forms.CheckBox isactive;
		public System.Windows.Forms.TextBox Productcode;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Button button1;
		public System.Windows.Forms.TextBox txtBarcode;
		private System.Windows.Forms.PictureBox pictureBox1;
	}
}

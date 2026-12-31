namespace StockEase
{
    partial class ProductFilterForm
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

        private void InitializeComponent()
        {
            this.lblKategori = new System.Windows.Forms.Label();
            this.cmbKategori = new System.Windows.Forms.ComboBox();
            this.lblSortBy = new System.Windows.Forms.Label();
            this.cmbSortBy = new System.Windows.Forms.ComboBox();
            this.lblHargaMin = new System.Windows.Forms.Label();
            this.txtHargaMin = new System.Windows.Forms.TextBox();
            this.lblHargaMax = new System.Windows.Forms.Label();
            this.txtHargaMax = new System.Windows.Forms.TextBox();
            this.lblUnit = new System.Windows.Forms.Label();
            this.cmbUnit = new System.Windows.Forms.ComboBox();
            this.lblTanggal = new System.Windows.Forms.Label();
            this.dtpTanggal = new System.Windows.Forms.DateTimePicker();
            this.chkTanggal = new System.Windows.Forms.CheckBox();
            this.btnApply = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblKategori
            // 
            this.lblKategori.AutoSize = true;
            this.lblKategori.Location = new System.Drawing.Point(12, 20);
            this.lblKategori.Name = "lblKategori";
            this.lblKategori.Size = new System.Drawing.Size(60, 16);
            this.lblKategori.TabIndex = 0;
            this.lblKategori.Text = "Kategori:";
            // 
            // cmbKategori
            // 
            this.cmbKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKategori.FormattingEnabled = true;
            this.cmbKategori.Location = new System.Drawing.Point(100, 20);
            this.cmbKategori.Name = "cmbKategori";
            this.cmbKategori.Size = new System.Drawing.Size(200, 24);
            this.cmbKategori.TabIndex = 1;
            // 
            // lblSortBy
            // 
            this.lblSortBy.AutoSize = true;
            this.lblSortBy.Location = new System.Drawing.Point(12, 60);
            this.lblSortBy.Name = "lblSortBy";
            this.lblSortBy.Size = new System.Drawing.Size(87, 16);
            this.lblSortBy.TabIndex = 2;
            this.lblSortBy.Text = "Urutkan Oleh:";
            // 
            // cmbSortBy
            // 
            this.cmbSortBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSortBy.FormattingEnabled = true;
            this.cmbSortBy.Location = new System.Drawing.Point(100, 60);
            this.cmbSortBy.Name = "cmbSortBy";
            this.cmbSortBy.Size = new System.Drawing.Size(200, 24);
            this.cmbSortBy.TabIndex = 3;
            // 
            // lblHargaMin
            // 
            this.lblHargaMin.AutoSize = true;
            this.lblHargaMin.Location = new System.Drawing.Point(12, 100);
            this.lblHargaMin.Name = "lblHargaMin";
            this.lblHargaMin.Size = new System.Drawing.Size(76, 16);
            this.lblHargaMin.TabIndex = 4;
            this.lblHargaMin.Text = "Harga Min:";
            // 
            // txtHargaMin
            // 
            this.txtHargaMin.Location = new System.Drawing.Point(100, 100);
            this.txtHargaMin.Name = "txtHargaMin";
            this.txtHargaMin.Size = new System.Drawing.Size(100, 22);
            this.txtHargaMin.TabIndex = 5;
            this.txtHargaMin.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtHargaMin_KeyPress);
            // 
            // lblHargaMax
            // 
            this.lblHargaMax.AutoSize = true;
            this.lblHargaMax.Location = new System.Drawing.Point(200, 100);
            this.lblHargaMax.Name = "lblHargaMax";
            this.lblHargaMax.Size = new System.Drawing.Size(76, 16);
            this.lblHargaMax.TabIndex = 6;
            this.lblHargaMax.Text = "Harga Max:";
            // 
            // txtHargaMax
            // 
            this.txtHargaMax.Location = new System.Drawing.Point(280, 100);
            this.txtHargaMax.Name = "txtHargaMax";
            this.txtHargaMax.Size = new System.Drawing.Size(100, 22);
            this.txtHargaMax.TabIndex = 7;
            this.txtHargaMax.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtHargaMax_KeyPress);
            // 
            // lblUnit
            // 
            this.lblUnit.AutoSize = true;
            this.lblUnit.Location = new System.Drawing.Point(12, 140);
            this.lblUnit.Name = "lblUnit";
            this.lblUnit.Size = new System.Drawing.Size(33, 16);
            this.lblUnit.TabIndex = 8;
            this.lblUnit.Text = "Unit:";
            // 
            // cmbUnit
            // 
            this.cmbUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUnit.FormattingEnabled = true;
            this.cmbUnit.Location = new System.Drawing.Point(100, 140);
            this.cmbUnit.Name = "cmbUnit";
            this.cmbUnit.Size = new System.Drawing.Size(200, 24);
            this.cmbUnit.TabIndex = 9;
            // 
            // lblTanggal
            // 
            this.lblTanggal.AutoSize = true;
            this.lblTanggal.Location = new System.Drawing.Point(12, 180);
            this.lblTanggal.Name = "lblTanggal";
            this.lblTanggal.Size = new System.Drawing.Size(61, 16);
            this.lblTanggal.TabIndex = 10;
            this.lblTanggal.Text = "Tanggal:";
            // 
            // dtpTanggal
            // 
            this.dtpTanggal.Enabled = false;
            this.dtpTanggal.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTanggal.Location = new System.Drawing.Point(100, 180);
            this.dtpTanggal.Name = "dtpTanggal";
            this.dtpTanggal.Size = new System.Drawing.Size(150, 22);
            this.dtpTanggal.TabIndex = 11;
            // 
            // chkTanggal
            // 
            this.chkTanggal.AutoSize = true;
            this.chkTanggal.Location = new System.Drawing.Point(256, 182);
            this.chkTanggal.Name = "chkTanggal";
            this.chkTanggal.Size = new System.Drawing.Size(54, 20);
            this.chkTanggal.TabIndex = 12;
            this.chkTanggal.Text = "Aktif";
            this.chkTanggal.UseVisualStyleBackColor = true;
            this.chkTanggal.CheckedChanged += new System.EventHandler(this.chkTanggal_CheckedChanged);
            // 
            // btnApply
            // 
            this.btnApply.Location = new System.Drawing.Point(60, 230);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(75, 23);
            this.btnApply.TabIndex = 13;
            this.btnApply.Text = "Terapkan";
            this.btnApply.UseVisualStyleBackColor = true;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(141, 230);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(75, 23);
            this.btnReset.TabIndex = 14;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(222, 230);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 15;
            this.btnCancel.Text = "Batal";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // ProductFilterForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 270);
            this.ControlBox = true;
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.chkTanggal);
            this.Controls.Add(this.dtpTanggal);
            this.Controls.Add(this.lblTanggal);
            this.Controls.Add(this.cmbUnit);
            this.Controls.Add(this.lblUnit);
            this.Controls.Add(this.txtHargaMax);
            this.Controls.Add(this.lblHargaMax);
            this.Controls.Add(this.txtHargaMin);
            this.Controls.Add(this.lblHargaMin);
            this.Controls.Add(this.cmbSortBy);
            this.Controls.Add(this.lblSortBy);
            this.Controls.Add(this.cmbKategori);
            this.Controls.Add(this.lblKategori);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ProductFilterForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Filter Produk";
            this.Load += new System.EventHandler(this.ProductFilterForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lblKategori;
        private System.Windows.Forms.ComboBox cmbKategori;
        private System.Windows.Forms.Label lblSortBy;
        private System.Windows.Forms.ComboBox cmbSortBy;
        private System.Windows.Forms.Label lblHargaMin;
        private System.Windows.Forms.TextBox txtHargaMin;
        private System.Windows.Forms.Label lblHargaMax;
        private System.Windows.Forms.TextBox txtHargaMax;
        private System.Windows.Forms.Label lblUnit;
        private System.Windows.Forms.ComboBox cmbUnit;
        private System.Windows.Forms.Label lblTanggal;
        private System.Windows.Forms.DateTimePicker dtpTanggal;
        private System.Windows.Forms.CheckBox chkTanggal;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnCancel;
    }
}

namespace StockEase
{
	partial class StockMutationListForm
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.dtFrom = new System.Windows.Forms.DateTimePicker();
			this.txtSearch = new System.Windows.Forms.TextBox();
			this.buttonCari = new System.Windows.Forms.Button();
			this.dgvMutation = new System.Windows.Forms.DataGridView();
			this.dtTo = new System.Windows.Forms.DateTimePicker();
			this.gradientPanel1 = new Syncfusion.Windows.Forms.Tools.GradientPanel();
			this.cmbType = new System.Windows.Forms.ComboBox();
			this.autoLabel1 = new Syncfusion.Windows.Forms.Tools.AutoLabel();
			this.gradientPanelExport = new Syncfusion.Windows.Forms.Tools.GradientPanel();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			((System.ComponentModel.ISupportInitialize)(this.dgvMutation)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.gradientPanel1)).BeginInit();
			this.gradientPanel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.gradientPanelExport)).BeginInit();
			this.tableLayoutPanel1.SuspendLayout();
			this.SuspendLayout();
			// 
			// dtFrom
			// 
			this.dtFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.dtFrom.Location = new System.Drawing.Point(16, 111);
			this.dtFrom.Name = "dtFrom";
			this.dtFrom.Size = new System.Drawing.Size(276, 22);
			this.dtFrom.TabIndex = 2;
			// 
			// txtSearch
			// 
			this.txtSearch.Location = new System.Drawing.Point(583, 111);
			this.txtSearch.Name = "txtSearch";
			this.txtSearch.Size = new System.Drawing.Size(237, 22);
			this.txtSearch.TabIndex = 3;
			// 
			// buttonCari
			// 
			this.buttonCari.Location = new System.Drawing.Point(826, 110);
			this.buttonCari.Name = "buttonCari";
			this.buttonCari.Size = new System.Drawing.Size(75, 23);
			this.buttonCari.TabIndex = 4;
			this.buttonCari.Text = "Cari";
			this.buttonCari.UseVisualStyleBackColor = true;
			this.buttonCari.Click += new System.EventHandler(this.buttonCari_Click);
			// 
			// dgvMutation
			// 
			this.dgvMutation.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dgvMutation.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvMutation.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvMutation.Location = new System.Drawing.Point(3, 3);
			this.dgvMutation.Name = "dgvMutation";
			this.dgvMutation.RowHeadersWidth = 51;
			this.dgvMutation.RowTemplate.Height = 24;
			this.dgvMutation.Size = new System.Drawing.Size(927, 655);
			this.dgvMutation.TabIndex = 5;
			// 
			// dtTo
			// 
			this.dtTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.dtTo.Location = new System.Drawing.Point(298, 111);
			this.dtTo.Name = "dtTo";
			this.dtTo.Size = new System.Drawing.Size(279, 22);
			this.dtTo.TabIndex = 6;
			// 
			// gradientPanel1
			// 
			this.gradientPanel1.Controls.Add(this.cmbType);
			this.gradientPanel1.Controls.Add(this.autoLabel1);
			this.gradientPanel1.Controls.Add(this.dtTo);
			this.gradientPanel1.Controls.Add(this.buttonCari);
			this.gradientPanel1.Controls.Add(this.dtFrom);
			this.gradientPanel1.Controls.Add(this.txtSearch);
			this.gradientPanel1.Dock = System.Windows.Forms.DockStyle.Top;
			this.gradientPanel1.Location = new System.Drawing.Point(0, 0);
			this.gradientPanel1.Name = "gradientPanel1";
			this.gradientPanel1.Size = new System.Drawing.Size(1415, 154);
			this.gradientPanel1.TabIndex = 7;
			this.gradientPanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.gradientPanel1_Paint);
			// 
			// cmbType
			// 
			this.cmbType.FormattingEnabled = true;
			this.cmbType.Location = new System.Drawing.Point(907, 109);
			this.cmbType.Name = "cmbType";
			this.cmbType.Size = new System.Drawing.Size(121, 24);
			this.cmbType.TabIndex = 8;
			// 
			// autoLabel1
			// 
			this.autoLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.autoLabel1.Location = new System.Drawing.Point(16, 20);
			this.autoLabel1.Name = "autoLabel1";
			this.autoLabel1.Size = new System.Drawing.Size(203, 36);
			this.autoLabel1.TabIndex = 7;
			this.autoLabel1.Text = "Daftar Mutasi";
			// 
			// gradientPanelExport
			// 
			this.gradientPanelExport.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.gradientPanelExport.BackColor = System.Drawing.SystemColors.Control;
			this.gradientPanelExport.Location = new System.Drawing.Point(936, 3);
			this.gradientPanelExport.Name = "gradientPanelExport";
			this.gradientPanelExport.Size = new System.Drawing.Size(476, 655);
			this.gradientPanelExport.TabIndex = 8;
			// 
			// tableLayoutPanel1
			// 
			this.tableLayoutPanel1.ColumnCount = 2;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 66F));
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34F));
			this.tableLayoutPanel1.Controls.Add(this.dgvMutation, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.gradientPanelExport, 1, 0);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 154);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 1;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
			this.tableLayoutPanel1.Size = new System.Drawing.Size(1415, 661);
			this.tableLayoutPanel1.TabIndex = 9;
			// 
			// HalamanMutasi
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1415, 815);
			this.Controls.Add(this.tableLayoutPanel1);
			this.Controls.Add(this.gradientPanel1);
			this.Name = "HalamanMutasi";
			this.Text = "HalamanMutasi";
			((System.ComponentModel.ISupportInitialize)(this.dgvMutation)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.gradientPanel1)).EndInit();
			this.gradientPanel1.ResumeLayout(false);
			this.gradientPanel1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.gradientPanelExport)).EndInit();
			this.tableLayoutPanel1.ResumeLayout(false);
			this.ResumeLayout(false);

		}

		#endregion
		private System.Windows.Forms.DateTimePicker dtFrom;
		private System.Windows.Forms.TextBox txtSearch;
		private System.Windows.Forms.Button buttonCari;
		private System.Windows.Forms.DataGridView dgvMutation;
		private System.Windows.Forms.DateTimePicker dtTo;
		private Syncfusion.Windows.Forms.Tools.GradientPanel gradientPanel1;
		private Syncfusion.Windows.Forms.Tools.GradientPanel gradientPanelExport;
		private Syncfusion.Windows.Forms.Tools.AutoLabel autoLabel1;
		private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
		private System.Windows.Forms.ComboBox cmbType;
	}
}
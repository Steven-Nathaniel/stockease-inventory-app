namespace StockEase
{
	partial class ProductListForm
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
			this.components = new System.ComponentModel.Container();
			this.panel1 = new System.Windows.Forms.Panel();
			this.button3 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.label1 = new System.Windows.Forms.Label();
			this.txtSearch = new System.Windows.Forms.TextBox();
			this.dgvProducts = new System.Windows.Forms.DataGridView();
			this.lblTotalProducts = new System.Windows.Forms.Label();
			this.cmsOption = new System.Windows.Forms.ContextMenuStrip(this.components);
			this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.hapusToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.label2 = new System.Windows.Forms.Label();
			this.panel2 = new System.Windows.Forms.Panel();
			this.panel3 = new System.Windows.Forms.Panel();
			this.panel4 = new System.Windows.Forms.Panel();
			this.panel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
			this.cmsOption.SuspendLayout();
			this.panel2.SuspendLayout();
			this.panel3.SuspendLayout();
			this.SuspendLayout();
			// 
			// panel1
			// 
			this.panel1.BackColor = System.Drawing.SystemColors.ControlLight;
			this.panel1.Controls.Add(this.button3);
			this.panel1.Controls.Add(this.button2);
			this.panel1.Controls.Add(this.button1);
			this.panel1.Controls.Add(this.label1);
			this.panel1.Controls.Add(this.txtSearch);
			this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new System.Drawing.Point(15, 65);
			this.panel1.Margin = new System.Windows.Forms.Padding(0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(1557, 51);
			this.panel1.TabIndex = 1;
			this.panel1.Resize += new System.EventHandler(this.panel1_Resize);
			// 
			// button3
			// 
			this.button3.Location = new System.Drawing.Point(534, 12);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(75, 23);
			this.button3.TabIndex = 4;
			this.button3.Text = "Filter";
			this.button3.UseVisualStyleBackColor = true;
			this.button3.Click += new System.EventHandler(this.button3_Click);
			// 
			// button2
			// 
			this.button2.Location = new System.Drawing.Point(450, 12);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(78, 23);
			this.button2.TabIndex = 3;
			this.button2.Text = "+ Produk";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(this.button2_Click);
			// 
			// button1
			// 
			this.button1.Location = new System.Drawing.Point(374, 11);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(70, 23);
			this.button1.TabIndex = 2;
			this.button1.Text = "Cari";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(13, 15);
			this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(34, 16);
			this.label1.TabIndex = 1;
			this.label1.Text = "Cari:";
			this.label1.Click += new System.EventHandler(this.label1_Click);
			// 
			// txtSearch
			// 
			this.txtSearch.Location = new System.Drawing.Point(60, 11);
			this.txtSearch.Margin = new System.Windows.Forms.Padding(4);
			this.txtSearch.Name = "txtSearch";
			this.txtSearch.Size = new System.Drawing.Size(307, 22);
			this.txtSearch.TabIndex = 0;
			this.txtSearch.TextChanged += new System.EventHandler(this.textBoxCari_TextChanged);
			this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown_1);
			// 
			// dgvProducts
			// 
			this.dgvProducts.AllowUserToAddRows = false;
			this.dgvProducts.AllowUserToDeleteRows = false;
			this.dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvProducts.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvProducts.Location = new System.Drawing.Point(15, 126);
			this.dgvProducts.Margin = new System.Windows.Forms.Padding(4, 10, 4, 4);
			this.dgvProducts.Name = "dgvProducts";
			this.dgvProducts.ReadOnly = true;
			this.dgvProducts.RowHeadersVisible = false;
			this.dgvProducts.RowHeadersWidth = 51;
			this.dgvProducts.RowTemplate.Height = 24;
			this.dgvProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.dgvProducts.Size = new System.Drawing.Size(1557, 443);
			this.dgvProducts.TabIndex = 2;
			this.dgvProducts.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProducts_CellContentClick);
			// 
			// lblTotalProducts
			// 
			this.lblTotalProducts.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.lblTotalProducts.Location = new System.Drawing.Point(15, 569);
			this.lblTotalProducts.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblTotalProducts.Name = "lblTotalProducts";
			this.lblTotalProducts.Size = new System.Drawing.Size(1557, 25);
			this.lblTotalProducts.TabIndex = 3;
			this.lblTotalProducts.Text = "Total Produk: 0";
			// 
			// cmsOption
			// 
			this.cmsOption.ImageScalingSize = new System.Drawing.Size(20, 20);
			this.cmsOption.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.editToolStripMenuItem,
            this.hapusToolStripMenuItem});
			this.cmsOption.Name = "cmsOpsi";
			this.cmsOption.Size = new System.Drawing.Size(211, 80);
			this.cmsOption.Opening += new System.ComponentModel.CancelEventHandler(this.cmsOpsi_Opening);
			// 
			// editToolStripMenuItem
			// 
			this.editToolStripMenuItem.Name = "editToolStripMenuItem";
			this.editToolStripMenuItem.Size = new System.Drawing.Size(210, 24);
			this.editToolStripMenuItem.Text = "Edit";
			this.editToolStripMenuItem.Click += new System.EventHandler(this.editToolStripMenuItem_Click);
			// 
			// hapusToolStripMenuItem
			// 
			this.hapusToolStripMenuItem.Name = "hapusToolStripMenuItem";
			this.hapusToolStripMenuItem.Size = new System.Drawing.Size(210, 24);
			this.hapusToolStripMenuItem.Text = "Delete";
			this.hapusToolStripMenuItem.Click += new System.EventHandler(this.hapusToolStripMenuItem_Click);
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.Location = new System.Drawing.Point(17, 14);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(135, 22);
			this.label2.TabIndex = 4;
			this.label2.Text = "Kelola Produk";
			// 
			// panel2
			// 
			this.panel2.BackColor = System.Drawing.SystemColors.ControlLight;
			this.panel2.Controls.Add(this.label2);
			this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
			this.panel2.Location = new System.Drawing.Point(15, 15);
			this.panel2.Margin = new System.Windows.Forms.Padding(20);
			this.panel2.Name = "panel2";
			this.panel2.Padding = new System.Windows.Forms.Padding(5);
			this.panel2.Size = new System.Drawing.Size(1557, 50);
			this.panel2.TabIndex = 5;
			this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
			this.panel2.Resize += new System.EventHandler(this.panel2_Resize);
			// 
			// panel3
			// 
			this.panel3.Controls.Add(this.dgvProducts);
			this.panel3.Controls.Add(this.panel4);
			this.panel3.Controls.Add(this.panel1);
			this.panel3.Controls.Add(this.lblTotalProducts);
			this.panel3.Controls.Add(this.panel2);
			this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panel3.Location = new System.Drawing.Point(0, 0);
			this.panel3.Name = "panel3";
			this.panel3.Padding = new System.Windows.Forms.Padding(15);
			this.panel3.Size = new System.Drawing.Size(1587, 609);
			this.panel3.TabIndex = 5;
			// 
			// panel4
			// 
			this.panel4.Dock = System.Windows.Forms.DockStyle.Top;
			this.panel4.Location = new System.Drawing.Point(15, 116);
			this.panel4.Name = "panel4";
			this.panel4.Size = new System.Drawing.Size(1557, 10);
			this.panel4.TabIndex = 6;
			// 
			// StaffDashBoard
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1587, 609);
			this.Controls.Add(this.panel3);
			this.Margin = new System.Windows.Forms.Padding(4);
			this.Name = "StaffDashBoard";
			this.Text = "StockEase";
			this.Load += new System.EventHandler(this.Form1_Load);
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
			this.cmsOption.ResumeLayout(false);
			this.panel2.ResumeLayout(false);
			this.panel2.PerformLayout();
			this.panel3.ResumeLayout(false);
			this.ResumeLayout(false);

		}

		#endregion
		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox txtSearch;
		private System.Windows.Forms.DataGridView dgvProducts;
		private System.Windows.Forms.Label lblTotalProducts;
		private System.Windows.Forms.ContextMenuStrip cmsOption;
		private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem hapusToolStripMenuItem;
		private System.Windows.Forms.Button button1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Panel panel2;
		private System.Windows.Forms.Panel panel3;
		private System.Windows.Forms.Panel panel4;
		private System.Windows.Forms.Button button2;
		private System.Windows.Forms.Button button3;
	}
}
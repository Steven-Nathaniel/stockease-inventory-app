using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StockEase
{
    // Namespace ini diseragamkan ke StockEase agar konsisten dengan RootNamespace project.
	public partial class StockMutationListForm : Form
	{

		private Label lblTotalMutasiValue;
		private Label lblTotalMasukValue;
		private Label lblTotalKeluarValue;
		private Label lblTotalProdukValue;

		private FlowLayoutPanel summaryFlow;

		// Constructor StockMutationListForm menyiapkan tampilan daftar mutasi dan kartu ringkasan.

		public StockMutationListForm()
		{
			// Form daftar mutasi menyiapkan layout kanan, filter, dan kartu summary.
			// Setup awal dipisahkan agar tampilan lebih mudah dirawat.
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			InitializeComponent();

			dtFrom.Value = DateTime.Today.AddDays(-7);
			dtTo.Value = DateTime.Today;

			PrepareFilterControls();

			SetupRightPaneLayout80_20();
			BuildSummaryCards();

			LoadData();
		}

		// Mengatur layout panel kanan pada daftar mutasi.

		private void SetupRightPaneLayout80_20()
		{
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			// Lepas dulu dgv dan panel summary dari parent lama
			if (dgvMutation.Parent != null)
				dgvMutation.Parent.Controls.Remove(dgvMutation);

			if (gradientPanelExport.Parent != null)
				gradientPanelExport.Parent.Controls.Remove(gradientPanelExport);

			// Panel utama area tabel + summary
			Panel contentPanel = new Panel();
			contentPanel.Name = "panelContentMutation";

			int left = 25;
			int top = buttonCari.Bottom + 15;

			contentPanel.Location = new Point(left, top);
			contentPanel.Size = new Size(
				this.ClientSize.Width - left - 25,
				this.ClientSize.Height - top - 20
			);

			contentPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			contentPanel.BackColor = Color.Transparent;

			TableLayoutPanel layout = new TableLayoutPanel();
			layout.Dock = DockStyle.Fill;
			layout.ColumnCount = 2;
			layout.RowCount = 1;
			layout.Padding = Padding.Empty;
			layout.Margin = Padding.Empty;

			layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 80F));
			layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
			layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

			dgvMutation.Dock = DockStyle.Fill;
			dgvMutation.Margin = new Padding(0, 0, 10, 0);

			gradientPanelExport.Dock = DockStyle.Fill;
			gradientPanelExport.Margin = new Padding(10, 0, 0, 0);

			layout.Controls.Add(dgvMutation, 0, 0);
			layout.Controls.Add(gradientPanelExport, 1, 0);

			contentPanel.Controls.Add(layout);
			this.Controls.Add(contentPanel);

			contentPanel.BringToFront();
		}

		// Membangun kartu ringkasan pada tampilan daftar mutasi.

		private void BuildSummaryCards()
		{
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			gradientPanelExport.Controls.Clear();

			TableLayoutPanel container = new TableLayoutPanel();
			container.Dock = DockStyle.Fill;
			container.ColumnCount = 1;
			container.RowCount = 2;
			container.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
			container.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

			Label lblTitle = new Label();
			lblTitle.Text = "Summary Mutasi";
			lblTitle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
			lblTitle.ForeColor = Color.Black;
			lblTitle.Dock = DockStyle.Fill;
			lblTitle.TextAlign = ContentAlignment.MiddleLeft;
			lblTitle.Padding = new Padding(15, 0, 0, 0);

			summaryFlow = new FlowLayoutPanel();
			summaryFlow.Dock = DockStyle.Fill;
			summaryFlow.FlowDirection = FlowDirection.TopDown;
			summaryFlow.WrapContents = false;
			summaryFlow.AutoScroll = true;
			summaryFlow.Padding = new Padding(15, 10, 15, 10);

			summaryFlow.Controls.Add(CreateSummaryCard("Total Mutasi", out lblTotalMutasiValue));
			summaryFlow.Controls.Add(CreateSummaryCard("Qty Masuk", out lblTotalMasukValue));
			summaryFlow.Controls.Add(CreateSummaryCard("Qty Keluar", out lblTotalKeluarValue));
			summaryFlow.Controls.Add(CreateSummaryCard("Produk Terlibat", out lblTotalProdukValue));

			summaryFlow.Resize += (s, e) =>
			{
				foreach (Control control in summaryFlow.Controls)
				{
					control.Width = summaryFlow.ClientSize.Width - 30;
				}
			};

			container.Controls.Add(lblTitle, 0, 0);
			container.Controls.Add(summaryFlow, 0, 1);

			gradientPanelExport.Controls.Add(container);
		}

		// Membuat satu kartu ringkasan berdasarkan judul dan nilai.

		private Panel CreateSummaryCard(string title, out Label valueLabel)
		{
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			Panel card = new Panel();
			card.BackColor = Color.White;
			card.Width = 220;
			card.Height = 90;
			card.Margin = new Padding(0, 0, 0, 12);
			card.Padding = new Padding(12);

			Label lblTitle = new Label();
			lblTitle.Text = title;
			lblTitle.Font = new Font("Segoe UI", 9, FontStyle.Regular);
			lblTitle.ForeColor = Color.DimGray;
			lblTitle.Dock = DockStyle.Top;
			lblTitle.Height = 25;

			valueLabel = new Label();
			valueLabel.Text = "0";
			valueLabel.Font = new Font("Segoe UI", 18, FontStyle.Bold);
			valueLabel.ForeColor = Color.Black;
			valueLabel.Dock = DockStyle.Fill;
			valueLabel.TextAlign = ContentAlignment.MiddleLeft;

			card.Controls.Add(valueLabel);
			card.Controls.Add(lblTitle);

			card.Paint += (s, e) =>
			{
				ControlPaint.DrawBorder(e.Graphics, card.ClientRectangle,
					Color.LightGray, ButtonBorderStyle.Solid);
			};

			return card;
		}

		// Menyiapkan kontrol filter daftar mutasi.

		private void PrepareFilterControls()
		{
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			if (cmbType.Items.Count == 0)
			{
				cmbType.Items.AddRange(new string[] { "All", "IN", "OUT" });
			}

			if (cmbType.SelectedIndex < 0)
			{
				cmbType.SelectedIndex = 0;
			}

			cmbType.SelectedIndexChanged += (s, e) =>
			{
				LoadData();
			};

			txtSearch.KeyDown += (s, e) =>
			{
				if (e.KeyCode == Keys.Enter)
				{
					LoadData();
					e.SuppressKeyPress = true;
				}
			};
		}

		// Mengatur format DataGridView mutasi stok agar tanggal, angka, dan kolom mudah dibaca.

		private void FormatMutationGrid()
		{
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			dgvMutation.Dock = DockStyle.Fill;
			dgvMutation.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dgvMutation.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dgvMutation.MultiSelect = false;
			dgvMutation.ReadOnly = true;
			dgvMutation.AllowUserToAddRows = false;
			dgvMutation.AllowUserToDeleteRows = false;
			dgvMutation.RowHeadersVisible = false;
			dgvMutation.BackgroundColor = Color.White;
			dgvMutation.BorderStyle = BorderStyle.FixedSingle;

			dgvMutation.ColumnHeadersHeight = 32;
			dgvMutation.RowTemplate.Height = 28;

			if (dgvMutation.Columns.Contains("ID"))
			{
				dgvMutation.Columns["ID"].Visible = false;
			}

			if (dgvMutation.Columns.Contains("ProductName"))
			{
				dgvMutation.Columns["ProductName"].HeaderText = "Product Name";
				dgvMutation.Columns["ProductName"].FillWeight = 260;
				dgvMutation.Columns["ProductName"].DisplayIndex = 0;
			}

			if (dgvMutation.Columns.Contains("Type"))
			{
				dgvMutation.Columns["Type"].HeaderText = "Type";
				dgvMutation.Columns["Type"].FillWeight = 80;
				dgvMutation.Columns["Type"].DisplayIndex = 1;
			}

			if (dgvMutation.Columns.Contains("Quantity"))
			{
				dgvMutation.Columns["Quantity"].HeaderText = "Qty";
				dgvMutation.Columns["Quantity"].FillWeight = 80;
				dgvMutation.Columns["Quantity"].DisplayIndex = 2;
				dgvMutation.Columns["Quantity"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				dgvMutation.Columns["Quantity"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
			}

			if (dgvMutation.Columns.Contains("BeforeStock"))
			{
				dgvMutation.Columns["BeforeStock"].HeaderText = "Before Stock";
				dgvMutation.Columns["BeforeStock"].FillWeight = 100;
				dgvMutation.Columns["BeforeStock"].DisplayIndex = 3;
				dgvMutation.Columns["BeforeStock"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			}

			if (dgvMutation.Columns.Contains("AfterStock"))
			{
				dgvMutation.Columns["AfterStock"].HeaderText = "After Stock";
				dgvMutation.Columns["AfterStock"].FillWeight = 100;
				dgvMutation.Columns["AfterStock"].DisplayIndex = 4;
				dgvMutation.Columns["AfterStock"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			}

			if (dgvMutation.Columns.Contains("CreatedDate"))
			{
				dgvMutation.Columns["CreatedDate"].HeaderText = "Date";
				dgvMutation.Columns["CreatedDate"].FillWeight = 140;
				dgvMutation.Columns["CreatedDate"].DisplayIndex = 5;
				dgvMutation.Columns["CreatedDate"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
			}
		}

		// Memperbarui nilai kartu ringkasan mutasi.

		private void UpdateSummaryCards(DataTable dt)
		{
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			int totalMutasi = dt.Rows.Count;
			decimal totalMasuk = 0;
			decimal totalKeluar = 0;

			HashSet<string> produkTerlibat = new HashSet<string>();

			foreach (DataRow row in dt.Rows)
			{
				string type = row["Type"] == DBNull.Value ? "" : row["Type"].ToString();
				decimal qty = row["Quantity"] == DBNull.Value ? 0 : Convert.ToDecimal(row["Quantity"]);
				string productName = row["ProductName"] == DBNull.Value ? "" : row["ProductName"].ToString();

				if (!string.IsNullOrWhiteSpace(productName))
				{
					produkTerlibat.Add(productName);
				}

				if (type.Equals("IN", StringComparison.OrdinalIgnoreCase))
				{
					totalMasuk += qty;
				}
				else if (type.Equals("OUT", StringComparison.OrdinalIgnoreCase))
				{
					totalKeluar += qty;
				}
			}

			lblTotalMutasiValue.Text = totalMutasi.ToString("N0");
			lblTotalMasukValue.Text = totalMasuk.ToString("N0");
			lblTotalKeluarValue.Text = totalKeluar.ToString("N0");
			lblTotalProdukValue.Text = produkTerlibat.Count.ToString("N0");
		}

		// Menangani event buttonCari_Click dari kontrol UI.

		private void buttonCari_Click(object sender, EventArgs e)
		{
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			LoadData();
		}

		// Memuat ulang data dari repository ke DataGridView agar tampilan mengikuti data terbaru.

		private void LoadData()
		{
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			if (dtFrom.Value.Date > dtTo.Value.Date)
			{
				MessageBox.Show("Tanggal awal tidak boleh lebih besar dari tanggal akhir.",
					"Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			string connectionString = @"Server=localhost\SQLEXPRESS;Database=StockEase_Part1;Trusted_Connection=True;TrustServerCertificate=True;";

			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				conn.Open();

				string query = @"
            SELECT 
                sm.mutationId AS ID,
                p.productName AS ProductName,
                sm.movementType AS Type,
                sm.quantity AS Quantity,
				sm.beforeStock As BeforeStock,
				sm.afterStock as AfterStock,
                sm.createdDate AS CreatedDate
            FROM StockMutation sm
            JOIN Products p ON sm.ProductId = p.ProductId
            WHERE sm.createdDate >= @From 
              AND sm.createdDate < @To
        ";

				if (cmbType.SelectedItem != null && cmbType.SelectedItem.ToString() != "All")
				{
					query += " AND sm.movementType = @movementType";
				}

				if (!string.IsNullOrWhiteSpace(txtSearch.Text))
				{
					query += " AND p.productName LIKE @Search";
				}

				query += " ORDER BY sm.createdDate DESC";

				using (SqlCommand cmd = new SqlCommand(query, conn))
				{
					cmd.Parameters.Add("@From", SqlDbType.DateTime).Value = dtFrom.Value.Date;
					cmd.Parameters.Add("@To", SqlDbType.DateTime).Value = dtTo.Value.Date.AddDays(1);

					if (cmbType.SelectedItem != null && cmbType.SelectedItem.ToString() != "All")
					{
						cmd.Parameters.Add("@movementType", SqlDbType.VarChar).Value = cmbType.SelectedItem.ToString();
					}

					if (!string.IsNullOrWhiteSpace(txtSearch.Text))
					{
						cmd.Parameters.Add("@Search", SqlDbType.VarChar).Value = "%" + txtSearch.Text.Trim() + "%";
					}

					SqlDataAdapter adapter = new SqlDataAdapter(cmd);
					DataTable dt = new DataTable();
					adapter.Fill(dt);

					dgvMutation.DataSource = dt;

					FormatMutationGrid();
					UpdateSummaryCards(dt);
				}
			}
		}

		// Menangani event dgvMutation_CellFormatting dari kontrol UI.

		private void dgvMutation_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
		{
		    // Method form ini menangani interaksi user pada tampilan WinForms.
		    // Validasi sederhana dan pemanggilan repository dilakukan sebelum tampilan diperbarui.

			if (e.RowIndex < 0 || e.Value == null)
				return;

			if (dgvMutation.Columns[e.ColumnIndex].Name == "Type")
			{
				string type = e.Value.ToString();

				if (type.Equals("IN", StringComparison.OrdinalIgnoreCase))
				{
					e.CellStyle.ForeColor = Color.Green;
					e.CellStyle.Font = new Font(dgvMutation.Font, FontStyle.Bold);
				}
				else if (type.Equals("OUT", StringComparison.OrdinalIgnoreCase))
				{
					e.CellStyle.ForeColor = Color.Red;
					e.CellStyle.Font = new Font(dgvMutation.Font, FontStyle.Bold);
				}
			}
		}

		// Menangani event gradientPanel1_Paint dari kontrol UI.

		private void gradientPanel1_Paint(object sender, PaintEventArgs e)
		{

		}
	}
}

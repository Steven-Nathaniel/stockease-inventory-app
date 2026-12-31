using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace StockEase
{
    public partial class ProductDetailForm : Form
    {
        private int _productId;
        private readonly string connectionString = @"Server=localhost\SQLEXPRESS;Database=StockEase_Part1;Trusted_Connection=True;TrustServerCertificate=True;";

        public ProductDetailForm()
        {
            InitializeComponent();
        }

        public ProductDetailForm(int productId) : this()
        {
            _productId = productId;
        }

        private void ProductDetailForm_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || _productId <= 0)
            {
                return;
            }

            LoadProductInfo();
            LoadStock();
            LoadMutationHistory();
        }

        private void LoadProductInfo()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
                    SELECT productName, productCode, unit
                    FROM Products
                    WHERE productId = @productId";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@productId", _productId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblName.Text = Convert.ToString(reader["productName"]);
                            lblCode.Text = Convert.ToString(reader["productCode"]);
                            lblUnit.Text = Convert.ToString(reader["unit"]);
                        }
                    }
                }
            }
        }

        private void LoadStock()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
                    SELECT quantity
                    FROM Stock
                    WHERE productId = @productId";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@productId", _productId);

                    object result = cmd.ExecuteScalar();
                    lblStock.Text = result != null && result != DBNull.Value ? Convert.ToString(result) : "0";
                }
            }
        }

        private void LoadMutationHistory()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
                    SELECT 
                        movementType,
                        quantity,
                        beforeStock,
                        afterStock,
                        createdDate
                    FROM StockMutation
                    WHERE productId = @productId
                    ORDER BY createdDate DESC";

                using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                {
                    adapter.SelectCommand.Parameters.AddWithValue("@productId", _productId);

                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvHistory.DataSource = dt;
                    FormatHistoryGrid();
                }
            }
        }

        private void FormatHistoryGrid()
        {
            if (dgvHistory.Columns.Contains("movementType"))
                dgvHistory.Columns["movementType"].HeaderText = "Tipe Mutasi";

            if (dgvHistory.Columns.Contains("quantity"))
                dgvHistory.Columns["quantity"].HeaderText = "Qty";

            if (dgvHistory.Columns.Contains("beforeStock"))
                dgvHistory.Columns["beforeStock"].HeaderText = "Stok Sebelum";

            if (dgvHistory.Columns.Contains("afterStock"))
                dgvHistory.Columns["afterStock"].HeaderText = "Stok Sesudah";

            if (dgvHistory.Columns.Contains("createdDate"))
                dgvHistory.Columns["createdDate"].HeaderText = "Tanggal";
        }

        private void dgvHistory_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            DataGridViewColumn column = dgvHistory.Columns[e.ColumnIndex];
            if (column == null || column.Name != "movementType" || e.Value == null)
                return;

            string movementType = Convert.ToString(e.Value);
            if (movementType == "IN")
            {
                e.CellStyle.ForeColor = Color.Green;
                e.CellStyle.Font = new Font(dgvHistory.Font, FontStyle.Bold);
            }
            else if (movementType == "OUT")
            {
                e.CellStyle.ForeColor = Color.Firebrick;
                e.CellStyle.Font = new Font(dgvHistory.Font, FontStyle.Bold);
            }
        }
    }
}

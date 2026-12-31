using System.Drawing;
using System.Windows.Forms;
using Syncfusion.Windows.Forms.Chart;

namespace StockEase
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel rootLayout;
        private TableLayoutPanel mainLayout;
        private Label lblTotalStock;
        private Label lblTotalIn;
        private Label lblTotalOut;
        private Label lblNetMovement;
        private ComboBox cmbFilter;
        private ChartControl chartMovement;
        private ChartControl chartStockStatus;
        private DataGridView dgvLowStock;
        private DataGridView dgvTopCritical;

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
            this.rootLayout = new System.Windows.Forms.TableLayoutPanel();
            this.mainLayout = new System.Windows.Forms.TableLayoutPanel();
            this.lblTotalStock = new System.Windows.Forms.Label();
            this.lblTotalIn = new System.Windows.Forms.Label();
            this.lblTotalOut = new System.Windows.Forms.Label();
            this.lblNetMovement = new System.Windows.Forms.Label();
            this.cmbFilter = new System.Windows.Forms.ComboBox();
            this.chartMovement = new Syncfusion.Windows.Forms.Chart.ChartControl();
            this.chartStockStatus = new Syncfusion.Windows.Forms.Chart.ChartControl();
            this.dgvLowStock = new System.Windows.Forms.DataGridView();
            this.dgvTopCritical = new System.Windows.Forms.DataGridView();
            System.Windows.Forms.TableLayoutPanel topLayout = new System.Windows.Forms.TableLayoutPanel();
            System.Windows.Forms.Panel cardTotalStock = new System.Windows.Forms.Panel();
            System.Windows.Forms.Label titleTotalStock = new System.Windows.Forms.Label();
            System.Windows.Forms.Panel cardTotalIn = new System.Windows.Forms.Panel();
            System.Windows.Forms.Label titleTotalIn = new System.Windows.Forms.Label();
            System.Windows.Forms.Panel cardTotalOut = new System.Windows.Forms.Panel();
            System.Windows.Forms.Label titleTotalOut = new System.Windows.Forms.Label();
            System.Windows.Forms.Panel cardNetMovement = new System.Windows.Forms.Panel();
            System.Windows.Forms.Label titleNetMovement = new System.Windows.Forms.Label();
            System.Windows.Forms.Panel cardFilter = new System.Windows.Forms.Panel();
            System.Windows.Forms.Label titleFilter = new System.Windows.Forms.Label();
            System.Windows.Forms.Panel panelMovementChart = new System.Windows.Forms.Panel();
            System.Windows.Forms.Label titleMovementChart = new System.Windows.Forms.Label();
            System.Windows.Forms.Panel bodyMovementChart = new System.Windows.Forms.Panel();
            System.Windows.Forms.Panel panelLowStock = new System.Windows.Forms.Panel();
            System.Windows.Forms.Label titleLowStock = new System.Windows.Forms.Label();
            System.Windows.Forms.Panel bodyLowStock = new System.Windows.Forms.Panel();
            System.Windows.Forms.Panel panelCritical = new System.Windows.Forms.Panel();
            System.Windows.Forms.Label titleCritical = new System.Windows.Forms.Label();
            System.Windows.Forms.Panel bodyCritical = new System.Windows.Forms.Panel();
            System.Windows.Forms.Panel panelStockStatus = new System.Windows.Forms.Panel();
            System.Windows.Forms.Label titleStockStatus = new System.Windows.Forms.Label();
            System.Windows.Forms.Panel bodyStockStatus = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLowStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopCritical)).BeginInit();
            this.rootLayout.SuspendLayout();
            topLayout.SuspendLayout();
            this.mainLayout.SuspendLayout();
            cardTotalStock.SuspendLayout();
            cardTotalIn.SuspendLayout();
            cardTotalOut.SuspendLayout();
            cardNetMovement.SuspendLayout();
            cardFilter.SuspendLayout();
            panelMovementChart.SuspendLayout();
            bodyMovementChart.SuspendLayout();
            panelLowStock.SuspendLayout();
            bodyLowStock.SuspendLayout();
            panelCritical.SuspendLayout();
            bodyCritical.SuspendLayout();
            panelStockStatus.SuspendLayout();
            bodyStockStatus.SuspendLayout();
            this.SuspendLayout();
            // 
            // rootLayout
            // 
            this.rootLayout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.rootLayout.ColumnCount = 1;
            this.rootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.Controls.Add(topLayout, 0, 0);
            this.rootLayout.Controls.Add(this.mainLayout, 0, 1);
            this.rootLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rootLayout.Location = new System.Drawing.Point(0, 0);
            this.rootLayout.Name = "rootLayout";
            this.rootLayout.Padding = new System.Windows.Forms.Padding(18);
            this.rootLayout.RowCount = 2;
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 125F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.Size = new System.Drawing.Size(1282, 874);
            this.rootLayout.TabIndex = 0;
            // 
            // topLayout
            // 
            topLayout.ColumnCount = 5;
            topLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            topLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            topLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            topLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            topLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            topLayout.Controls.Add(cardTotalStock, 0, 0);
            topLayout.Controls.Add(cardTotalIn, 1, 0);
            topLayout.Controls.Add(cardTotalOut, 2, 0);
            topLayout.Controls.Add(cardNetMovement, 3, 0);
            topLayout.Controls.Add(cardFilter, 4, 0);
            topLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            topLayout.Location = new System.Drawing.Point(18, 18);
            topLayout.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            topLayout.Name = "topLayout";
            topLayout.RowCount = 1;
            topLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            topLayout.Size = new System.Drawing.Size(1246, 113);
            topLayout.TabIndex = 0;
            // 
            // cardTotalStock
            // 
            cardTotalStock.BackColor = System.Drawing.Color.White;
            cardTotalStock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            cardTotalStock.Controls.Add(this.lblTotalStock);
            cardTotalStock.Controls.Add(titleTotalStock);
            cardTotalStock.Dock = System.Windows.Forms.DockStyle.Fill;
            cardTotalStock.Location = new System.Drawing.Point(0, 0);
            cardTotalStock.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            cardTotalStock.Name = "cardTotalStock";
            cardTotalStock.Padding = new System.Windows.Forms.Padding(16);
            cardTotalStock.Size = new System.Drawing.Size(237, 113);
            cardTotalStock.TabIndex = 0;
            // 
            // titleTotalStock
            // 
            titleTotalStock.Dock = System.Windows.Forms.DockStyle.Top;
            titleTotalStock.Font = new System.Drawing.Font("Segoe UI", 9F);
            titleTotalStock.ForeColor = System.Drawing.Color.DimGray;
            titleTotalStock.Location = new System.Drawing.Point(16, 16);
            titleTotalStock.Name = "titleTotalStock";
            titleTotalStock.Size = new System.Drawing.Size(203, 26);
            titleTotalStock.TabIndex = 0;
            titleTotalStock.Text = "Total Stock";
            // 
            // lblTotalStock
            // 
            this.lblTotalStock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalStock.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTotalStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.lblTotalStock.Location = new System.Drawing.Point(16, 42);
            this.lblTotalStock.Name = "lblTotalStock";
            this.lblTotalStock.Size = new System.Drawing.Size(203, 53);
            this.lblTotalStock.TabIndex = 1;
            this.lblTotalStock.Text = "0";
            this.lblTotalStock.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cardTotalIn
            // 
            cardTotalIn.BackColor = System.Drawing.Color.White;
            cardTotalIn.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            cardTotalIn.Controls.Add(this.lblTotalIn);
            cardTotalIn.Controls.Add(titleTotalIn);
            cardTotalIn.Dock = System.Windows.Forms.DockStyle.Fill;
            cardTotalIn.Location = new System.Drawing.Point(249, 0);
            cardTotalIn.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            cardTotalIn.Name = "cardTotalIn";
            cardTotalIn.Padding = new System.Windows.Forms.Padding(16);
            cardTotalIn.Size = new System.Drawing.Size(237, 113);
            cardTotalIn.TabIndex = 1;
            // 
            // titleTotalIn
            // 
            titleTotalIn.Dock = System.Windows.Forms.DockStyle.Top;
            titleTotalIn.Font = new System.Drawing.Font("Segoe UI", 9F);
            titleTotalIn.ForeColor = System.Drawing.Color.DimGray;
            titleTotalIn.Location = new System.Drawing.Point(16, 16);
            titleTotalIn.Name = "titleTotalIn";
            titleTotalIn.Size = new System.Drawing.Size(203, 26);
            titleTotalIn.TabIndex = 0;
            titleTotalIn.Text = "Stock In";
            // 
            // lblTotalIn
            // 
            this.lblTotalIn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalIn.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTotalIn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.lblTotalIn.Location = new System.Drawing.Point(16, 42);
            this.lblTotalIn.Name = "lblTotalIn";
            this.lblTotalIn.Size = new System.Drawing.Size(203, 53);
            this.lblTotalIn.TabIndex = 1;
            this.lblTotalIn.Text = "0";
            this.lblTotalIn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cardTotalOut
            // 
            cardTotalOut.BackColor = System.Drawing.Color.White;
            cardTotalOut.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            cardTotalOut.Controls.Add(this.lblTotalOut);
            cardTotalOut.Controls.Add(titleTotalOut);
            cardTotalOut.Dock = System.Windows.Forms.DockStyle.Fill;
            cardTotalOut.Location = new System.Drawing.Point(498, 0);
            cardTotalOut.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            cardTotalOut.Name = "cardTotalOut";
            cardTotalOut.Padding = new System.Windows.Forms.Padding(16);
            cardTotalOut.Size = new System.Drawing.Size(237, 113);
            cardTotalOut.TabIndex = 2;
            // 
            // titleTotalOut
            // 
            titleTotalOut.Dock = System.Windows.Forms.DockStyle.Top;
            titleTotalOut.Font = new System.Drawing.Font("Segoe UI", 9F);
            titleTotalOut.ForeColor = System.Drawing.Color.DimGray;
            titleTotalOut.Location = new System.Drawing.Point(16, 16);
            titleTotalOut.Name = "titleTotalOut";
            titleTotalOut.Size = new System.Drawing.Size(203, 26);
            titleTotalOut.TabIndex = 0;
            titleTotalOut.Text = "Stock Out";
            // 
            // lblTotalOut
            // 
            this.lblTotalOut.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalOut.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTotalOut.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.lblTotalOut.Location = new System.Drawing.Point(16, 42);
            this.lblTotalOut.Name = "lblTotalOut";
            this.lblTotalOut.Size = new System.Drawing.Size(203, 53);
            this.lblTotalOut.TabIndex = 1;
            this.lblTotalOut.Text = "0";
            this.lblTotalOut.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cardNetMovement
            // 
            cardNetMovement.BackColor = System.Drawing.Color.White;
            cardNetMovement.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            cardNetMovement.Controls.Add(this.lblNetMovement);
            cardNetMovement.Controls.Add(titleNetMovement);
            cardNetMovement.Dock = System.Windows.Forms.DockStyle.Fill;
            cardNetMovement.Location = new System.Drawing.Point(747, 0);
            cardNetMovement.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            cardNetMovement.Name = "cardNetMovement";
            cardNetMovement.Padding = new System.Windows.Forms.Padding(16);
            cardNetMovement.Size = new System.Drawing.Size(237, 113);
            cardNetMovement.TabIndex = 3;
            // 
            // titleNetMovement
            // 
            titleNetMovement.Dock = System.Windows.Forms.DockStyle.Top;
            titleNetMovement.Font = new System.Drawing.Font("Segoe UI", 9F);
            titleNetMovement.ForeColor = System.Drawing.Color.DimGray;
            titleNetMovement.Location = new System.Drawing.Point(16, 16);
            titleNetMovement.Name = "titleNetMovement";
            titleNetMovement.Size = new System.Drawing.Size(203, 26);
            titleNetMovement.TabIndex = 0;
            titleNetMovement.Text = "Net Movement";
            // 
            // lblNetMovement
            // 
            this.lblNetMovement.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNetMovement.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblNetMovement.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.lblNetMovement.Location = new System.Drawing.Point(16, 42);
            this.lblNetMovement.Name = "lblNetMovement";
            this.lblNetMovement.Size = new System.Drawing.Size(203, 53);
            this.lblNetMovement.TabIndex = 1;
            this.lblNetMovement.Text = "0";
            this.lblNetMovement.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cardFilter
            // 
            cardFilter.BackColor = System.Drawing.Color.White;
            cardFilter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            cardFilter.Controls.Add(this.cmbFilter);
            cardFilter.Controls.Add(titleFilter);
            cardFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            cardFilter.Location = new System.Drawing.Point(996, 0);
            cardFilter.Margin = new System.Windows.Forms.Padding(0);
            cardFilter.Name = "cardFilter";
            cardFilter.Padding = new System.Windows.Forms.Padding(16);
            cardFilter.Size = new System.Drawing.Size(250, 113);
            cardFilter.TabIndex = 4;
            // 
            // titleFilter
            // 
            titleFilter.Dock = System.Windows.Forms.DockStyle.Top;
            titleFilter.Font = new System.Drawing.Font("Segoe UI", 9F);
            titleFilter.ForeColor = System.Drawing.Color.DimGray;
            titleFilter.Location = new System.Drawing.Point(16, 16);
            titleFilter.Name = "titleFilter";
            titleFilter.Size = new System.Drawing.Size(216, 26);
            titleFilter.TabIndex = 0;
            titleFilter.Text = "Filter Period";
            // 
            // cmbFilter
            // 
            this.cmbFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.cmbFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilter.FormattingEnabled = true;
            this.cmbFilter.Items.AddRange(new object[] {
            "Today",
            "Last 7 Days",
            "Last 30 Days",
            "All Time"});
            this.cmbFilter.Location = new System.Drawing.Point(16, 42);
            this.cmbFilter.Name = "cmbFilter";
            this.cmbFilter.Size = new System.Drawing.Size(216, 28);
            this.cmbFilter.TabIndex = 1;
            // 
            // mainLayout
            // 
            this.mainLayout.BackColor = System.Drawing.Color.Transparent;
            this.mainLayout.ColumnCount = 2;
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62F));
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.mainLayout.Controls.Add(panelMovementChart, 0, 0);
            this.mainLayout.Controls.Add(panelLowStock, 1, 0);
            this.mainLayout.Controls.Add(panelCritical, 0, 1);
            this.mainLayout.Controls.Add(panelStockStatus, 1, 1);
            this.mainLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainLayout.Location = new System.Drawing.Point(18, 143);
            this.mainLayout.Margin = new System.Windows.Forms.Padding(0);
            this.mainLayout.Name = "mainLayout";
            this.mainLayout.RowCount = 2;
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 62F));
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.mainLayout.Size = new System.Drawing.Size(1246, 713);
            this.mainLayout.TabIndex = 1;
            // 
            // panelMovementChart
            // 
            panelMovementChart.BackColor = System.Drawing.Color.White;
            panelMovementChart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            panelMovementChart.Controls.Add(bodyMovementChart);
            panelMovementChart.Controls.Add(titleMovementChart);
            panelMovementChart.Dock = System.Windows.Forms.DockStyle.Fill;
            panelMovementChart.Location = new System.Drawing.Point(0, 0);
            panelMovementChart.Margin = new System.Windows.Forms.Padding(0, 0, 12, 12);
            panelMovementChart.Name = "panelMovementChart";
            panelMovementChart.Padding = new System.Windows.Forms.Padding(12);
            panelMovementChart.Size = new System.Drawing.Size(760, 430);
            panelMovementChart.TabIndex = 0;
            // 
            // titleMovementChart
            // 
            titleMovementChart.Dock = System.Windows.Forms.DockStyle.Top;
            titleMovementChart.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            titleMovementChart.Location = new System.Drawing.Point(12, 12);
            titleMovementChart.Name = "titleMovementChart";
            titleMovementChart.Size = new System.Drawing.Size(734, 34);
            titleMovementChart.TabIndex = 0;
            titleMovementChart.Text = "Stock Movement";
            titleMovementChart.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // bodyMovementChart
            // 
            bodyMovementChart.BackColor = System.Drawing.Color.White;
            bodyMovementChart.Controls.Add(this.chartMovement);
            bodyMovementChart.Dock = System.Windows.Forms.DockStyle.Fill;
            bodyMovementChart.Location = new System.Drawing.Point(12, 46);
            bodyMovementChart.Name = "bodyMovementChart";
            bodyMovementChart.Size = new System.Drawing.Size(734, 370);
            bodyMovementChart.TabIndex = 1;
            // 
            // chartMovement
            // 
            this.chartMovement.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartMovement.Location = new System.Drawing.Point(0, 0);
            this.chartMovement.Name = "chartMovement";
            this.chartMovement.PrimaryXAxis.Title = "Date";
            this.chartMovement.PrimaryYAxis.Title = "Quantity";
            this.chartMovement.Size = new System.Drawing.Size(734, 370);
            this.chartMovement.TabIndex = 0;
            // 
            // panelLowStock
            // 
            panelLowStock.BackColor = System.Drawing.Color.White;
            panelLowStock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            panelLowStock.Controls.Add(bodyLowStock);
            panelLowStock.Controls.Add(titleLowStock);
            panelLowStock.Dock = System.Windows.Forms.DockStyle.Fill;
            panelLowStock.Location = new System.Drawing.Point(772, 0);
            panelLowStock.Margin = new System.Windows.Forms.Padding(0, 0, 12, 12);
            panelLowStock.Name = "panelLowStock";
            panelLowStock.Padding = new System.Windows.Forms.Padding(12);
            panelLowStock.Size = new System.Drawing.Size(462, 430);
            panelLowStock.TabIndex = 1;
            // 
            // titleLowStock
            // 
            titleLowStock.Dock = System.Windows.Forms.DockStyle.Top;
            titleLowStock.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            titleLowStock.Location = new System.Drawing.Point(12, 12);
            titleLowStock.Name = "titleLowStock";
            titleLowStock.Size = new System.Drawing.Size(436, 34);
            titleLowStock.TabIndex = 0;
            titleLowStock.Text = "Low Stock Products";
            titleLowStock.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // bodyLowStock
            // 
            bodyLowStock.BackColor = System.Drawing.Color.White;
            bodyLowStock.Controls.Add(this.dgvLowStock);
            bodyLowStock.Dock = System.Windows.Forms.DockStyle.Fill;
            bodyLowStock.Location = new System.Drawing.Point(12, 46);
            bodyLowStock.Name = "bodyLowStock";
            bodyLowStock.Size = new System.Drawing.Size(436, 370);
            bodyLowStock.TabIndex = 1;
            // 
            // dgvLowStock
            // 
            this.dgvLowStock.AllowUserToAddRows = false;
            this.dgvLowStock.AllowUserToDeleteRows = false;
            this.dgvLowStock.AutoGenerateColumns = true;
            this.dgvLowStock.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLowStock.BackgroundColor = System.Drawing.Color.White;
            this.dgvLowStock.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvLowStock.ColumnHeadersHeight = 34;
            this.dgvLowStock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLowStock.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvLowStock.Location = new System.Drawing.Point(0, 0);
            this.dgvLowStock.MultiSelect = false;
            this.dgvLowStock.Name = "dgvLowStock";
            this.dgvLowStock.ReadOnly = true;
            this.dgvLowStock.RowHeadersVisible = false;
            this.dgvLowStock.RowHeadersWidth = 51;
            this.dgvLowStock.RowTemplate.Height = 30;
            this.dgvLowStock.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLowStock.Size = new System.Drawing.Size(436, 370);
            this.dgvLowStock.TabIndex = 0;
            // 
            // panelCritical
            // 
            panelCritical.BackColor = System.Drawing.Color.White;
            panelCritical.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            panelCritical.Controls.Add(bodyCritical);
            panelCritical.Controls.Add(titleCritical);
            panelCritical.Dock = System.Windows.Forms.DockStyle.Fill;
            panelCritical.Location = new System.Drawing.Point(0, 442);
            panelCritical.Margin = new System.Windows.Forms.Padding(0, 0, 12, 12);
            panelCritical.Name = "panelCritical";
            panelCritical.Padding = new System.Windows.Forms.Padding(12);
            panelCritical.Size = new System.Drawing.Size(760, 259);
            panelCritical.TabIndex = 2;
            // 
            // titleCritical
            // 
            titleCritical.Dock = System.Windows.Forms.DockStyle.Top;
            titleCritical.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            titleCritical.Location = new System.Drawing.Point(12, 12);
            titleCritical.Name = "titleCritical";
            titleCritical.Size = new System.Drawing.Size(734, 34);
            titleCritical.TabIndex = 0;
            titleCritical.Text = "Top 5 Critical Products";
            titleCritical.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // bodyCritical
            // 
            bodyCritical.BackColor = System.Drawing.Color.White;
            bodyCritical.Controls.Add(this.dgvTopCritical);
            bodyCritical.Dock = System.Windows.Forms.DockStyle.Fill;
            bodyCritical.Location = new System.Drawing.Point(12, 46);
            bodyCritical.Name = "bodyCritical";
            bodyCritical.Size = new System.Drawing.Size(734, 199);
            bodyCritical.TabIndex = 1;
            // 
            // dgvTopCritical
            // 
            this.dgvTopCritical.AllowUserToAddRows = false;
            this.dgvTopCritical.AllowUserToDeleteRows = false;
            this.dgvTopCritical.AutoGenerateColumns = true;
            this.dgvTopCritical.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTopCritical.BackgroundColor = System.Drawing.Color.White;
            this.dgvTopCritical.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTopCritical.ColumnHeadersHeight = 34;
            this.dgvTopCritical.Cursor = System.Windows.Forms.Cursors.Hand;
            this.dgvTopCritical.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTopCritical.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvTopCritical.Location = new System.Drawing.Point(0, 0);
            this.dgvTopCritical.MultiSelect = false;
            this.dgvTopCritical.Name = "dgvTopCritical";
            this.dgvTopCritical.ReadOnly = true;
            this.dgvTopCritical.RowHeadersVisible = false;
            this.dgvTopCritical.RowHeadersWidth = 51;
            this.dgvTopCritical.RowTemplate.Height = 30;
            this.dgvTopCritical.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTopCritical.Size = new System.Drawing.Size(734, 199);
            this.dgvTopCritical.TabIndex = 0;
            this.dgvTopCritical.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTopCritical_CellClick);
            // 
            // panelStockStatus
            // 
            panelStockStatus.BackColor = System.Drawing.Color.White;
            panelStockStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            panelStockStatus.Controls.Add(bodyStockStatus);
            panelStockStatus.Controls.Add(titleStockStatus);
            panelStockStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            panelStockStatus.Location = new System.Drawing.Point(772, 442);
            panelStockStatus.Margin = new System.Windows.Forms.Padding(0, 0, 12, 12);
            panelStockStatus.Name = "panelStockStatus";
            panelStockStatus.Padding = new System.Windows.Forms.Padding(12);
            panelStockStatus.Size = new System.Drawing.Size(462, 259);
            panelStockStatus.TabIndex = 3;
            // 
            // titleStockStatus
            // 
            titleStockStatus.Dock = System.Windows.Forms.DockStyle.Top;
            titleStockStatus.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            titleStockStatus.Location = new System.Drawing.Point(12, 12);
            titleStockStatus.Name = "titleStockStatus";
            titleStockStatus.Size = new System.Drawing.Size(436, 34);
            titleStockStatus.TabIndex = 0;
            titleStockStatus.Text = "Stock Status Overview";
            titleStockStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // bodyStockStatus
            // 
            bodyStockStatus.BackColor = System.Drawing.Color.White;
            bodyStockStatus.Controls.Add(this.chartStockStatus);
            bodyStockStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            bodyStockStatus.Location = new System.Drawing.Point(12, 46);
            bodyStockStatus.Name = "bodyStockStatus";
            bodyStockStatus.Size = new System.Drawing.Size(436, 199);
            bodyStockStatus.TabIndex = 1;
            // 
            // chartStockStatus
            // 
            this.chartStockStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartStockStatus.Location = new System.Drawing.Point(0, 0);
            this.chartStockStatus.Name = "chartStockStatus";
            this.chartStockStatus.PrimaryXAxis.Title = "Status";
            this.chartStockStatus.PrimaryYAxis.Title = "Total Products";
            this.chartStockStatus.Size = new System.Drawing.Size(436, 199);
            this.chartStockStatus.TabIndex = 0;
            // 
            // DashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1282, 874);
            this.Controls.Add(this.rootLayout);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "DashboardForm";
            this.Text = "Dashboard";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.DashboardForm_Load);
            this.cmbFilter.SelectedIndex = 1;
            this.cmbFilter.SelectedIndexChanged += new System.EventHandler(this.cmbFilter_SelectedIndexChanged);
            this.rootLayout.ResumeLayout(false);
            topLayout.ResumeLayout(false);
            this.mainLayout.ResumeLayout(false);
            cardTotalStock.ResumeLayout(false);
            cardTotalIn.ResumeLayout(false);
            cardTotalOut.ResumeLayout(false);
            cardNetMovement.ResumeLayout(false);
            cardFilter.ResumeLayout(false);
            panelMovementChart.ResumeLayout(false);
            bodyMovementChart.ResumeLayout(false);
            panelLowStock.ResumeLayout(false);
            bodyLowStock.ResumeLayout(false);
            panelCritical.ResumeLayout(false);
            bodyCritical.ResumeLayout(false);
            panelStockStatus.ResumeLayout(false);
            bodyStockStatus.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLowStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopCritical)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion
    }
}

using System.Drawing;
using System.Windows.Forms;

namespace StockEase
{
    partial class ReportExportForm
    {
        private System.ComponentModel.IContainer components = null;

        private TableLayoutPanel mainLayout;
        private Panel panelLeftMenu;
        private Panel panelRightContent;
        private Panel panelHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblKeyword;
        private TextBox txtKeyword;
        private Label lblReportType;
        private ComboBox cmbReportType;
        private Label lblStockStatus;
        private ComboBox cmbStockStatus;
        private Label lblSortBy;
        private ComboBox cmbSortBy;
        private Label lblDateRange;
        private Label lblStartDate;
        private DateTimePicker dtpStartDate;
        private Label lblEndDate;
        private DateTimePicker dtpEndDate;
        private Label lblMovementType;
        private ComboBox cmbMovementType;
        private Label lblFilterHint;
        private Label lblExportFormat;
        private ComboBox cmbExportFormat;
        private Button btnPreviewReport;
        private Button btnExportPdf;
        private Button btnReadTxtFile;
        private Button btnResetFilter;
        private Label lblRecordCount;
        private Label lblViewerTitle;
        private CrystalDecisions.Windows.Forms.CrystalReportViewer crystalReportViewer1;
        private DataGridView dgvPreviewData;
        private RichTextBox txtTxtFilePreview;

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
            this.mainLayout = new System.Windows.Forms.TableLayoutPanel();
            this.panelLeftMenu = new System.Windows.Forms.Panel();
            this.lblRecordCount = new System.Windows.Forms.Label();
            this.btnResetFilter = new System.Windows.Forms.Button();
            this.cmbExportFormat = new System.Windows.Forms.ComboBox();
            this.lblExportFormat = new System.Windows.Forms.Label();
            this.btnExportPdf = new System.Windows.Forms.Button();
            this.btnReadTxtFile = new System.Windows.Forms.Button();
            this.btnPreviewReport = new System.Windows.Forms.Button();
            this.lblFilterHint = new System.Windows.Forms.Label();
            this.cmbMovementType = new System.Windows.Forms.ComboBox();
            this.lblMovementType = new System.Windows.Forms.Label();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.lblEndDate = new System.Windows.Forms.Label();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.lblStartDate = new System.Windows.Forms.Label();
            this.lblDateRange = new System.Windows.Forms.Label();
            this.cmbSortBy = new System.Windows.Forms.ComboBox();
            this.lblSortBy = new System.Windows.Forms.Label();
            this.cmbStockStatus = new System.Windows.Forms.ComboBox();
            this.lblStockStatus = new System.Windows.Forms.Label();
            this.cmbReportType = new System.Windows.Forms.ComboBox();
            this.lblReportType = new System.Windows.Forms.Label();
            this.txtKeyword = new System.Windows.Forms.TextBox();
            this.lblKeyword = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelRightContent = new System.Windows.Forms.Panel();
            this.dgvPreviewData = new System.Windows.Forms.DataGridView();
            this.txtTxtFilePreview = new System.Windows.Forms.RichTextBox();
            this.crystalReportViewer1 = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblViewerTitle = new System.Windows.Forms.Label();
            this.mainLayout.SuspendLayout();
            this.panelLeftMenu.SuspendLayout();
            this.panelRightContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPreviewData)).BeginInit();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainLayout
            // 
            this.mainLayout.ColumnCount = 2;
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 350F));
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainLayout.Controls.Add(this.panelLeftMenu, 0, 0);
            this.mainLayout.Controls.Add(this.panelRightContent, 1, 0);
            this.mainLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainLayout.Location = new System.Drawing.Point(0, 0);
            this.mainLayout.Name = "mainLayout";
            this.mainLayout.RowCount = 1;
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainLayout.Size = new System.Drawing.Size(1280, 760);
            this.mainLayout.TabIndex = 0;
            // 
            // panelLeftMenu
            // 
            this.panelLeftMenu.AutoScroll = true;
            this.panelLeftMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(49)))), ((int)(((byte)(66)))));
            this.panelLeftMenu.Controls.Add(this.lblRecordCount);
            this.panelLeftMenu.Controls.Add(this.btnResetFilter);
            this.panelLeftMenu.Controls.Add(this.cmbExportFormat);
            this.panelLeftMenu.Controls.Add(this.lblExportFormat);
            this.panelLeftMenu.Controls.Add(this.btnExportPdf);
            this.panelLeftMenu.Controls.Add(this.btnReadTxtFile);
            this.panelLeftMenu.Controls.Add(this.btnPreviewReport);
            this.panelLeftMenu.Controls.Add(this.lblFilterHint);
            this.panelLeftMenu.Controls.Add(this.cmbMovementType);
            this.panelLeftMenu.Controls.Add(this.lblMovementType);
            this.panelLeftMenu.Controls.Add(this.dtpEndDate);
            this.panelLeftMenu.Controls.Add(this.lblEndDate);
            this.panelLeftMenu.Controls.Add(this.dtpStartDate);
            this.panelLeftMenu.Controls.Add(this.lblStartDate);
            this.panelLeftMenu.Controls.Add(this.lblDateRange);
            this.panelLeftMenu.Controls.Add(this.cmbSortBy);
            this.panelLeftMenu.Controls.Add(this.lblSortBy);
            this.panelLeftMenu.Controls.Add(this.cmbStockStatus);
            this.panelLeftMenu.Controls.Add(this.lblStockStatus);
            this.panelLeftMenu.Controls.Add(this.cmbReportType);
            this.panelLeftMenu.Controls.Add(this.lblReportType);
            this.panelLeftMenu.Controls.Add(this.txtKeyword);
            this.panelLeftMenu.Controls.Add(this.lblKeyword);
            this.panelLeftMenu.Controls.Add(this.lblSubtitle);
            this.panelLeftMenu.Controls.Add(this.lblTitle);
            this.panelLeftMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelLeftMenu.Location = new System.Drawing.Point(0, 0);
            this.panelLeftMenu.Margin = new System.Windows.Forms.Padding(0);
            this.panelLeftMenu.Name = "panelLeftMenu";
            this.panelLeftMenu.Padding = new System.Windows.Forms.Padding(24);
            this.panelLeftMenu.Size = new System.Drawing.Size(350, 760);
            this.panelLeftMenu.TabIndex = 0;
            // 
            // lblRecordCount
            // 
            this.lblRecordCount.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblRecordCount.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblRecordCount.Location = new System.Drawing.Point(31, 938);
            this.lblRecordCount.Name = "lblRecordCount";
            this.lblRecordCount.Size = new System.Drawing.Size(284, 28);
            this.lblRecordCount.TabIndex = 23;
            this.lblRecordCount.Text = "Data: 0 item";
            this.lblRecordCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnResetFilter
            // 
            this.btnResetFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnResetFilter.FlatAppearance.BorderSize = 0;
            this.btnResetFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetFilter.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnResetFilter.ForeColor = System.Drawing.Color.White;
            this.btnResetFilter.Location = new System.Drawing.Point(31, 882);
            this.btnResetFilter.Name = "btnResetFilter";
            this.btnResetFilter.Size = new System.Drawing.Size(284, 42);
            this.btnResetFilter.TabIndex = 22;
            this.btnResetFilter.Text = "Reset Filter";
            this.btnResetFilter.UseVisualStyleBackColor = false;
            this.btnResetFilter.Click += new System.EventHandler(this.btnResetFilter_Click);
            // 
            // cmbExportFormat
            // 
            this.cmbExportFormat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbExportFormat.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbExportFormat.FormattingEnabled = true;
            this.cmbExportFormat.Items.AddRange(new object[] {
            "PDF Report",
            "CSV Product List",
            "TXT Report"});
            this.cmbExportFormat.Location = new System.Drawing.Point(31, 673);
            this.cmbExportFormat.Name = "cmbExportFormat";
            this.cmbExportFormat.Size = new System.Drawing.Size(284, 31);
            this.cmbExportFormat.TabIndex = 19;
            this.cmbExportFormat.SelectedIndexChanged += new System.EventHandler(this.cmbExportFormat_SelectedIndexChanged);
            // 
            // lblExportFormat
            // 
            this.lblExportFormat.AutoSize = true;
            this.lblExportFormat.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblExportFormat.ForeColor = System.Drawing.Color.White;
            this.lblExportFormat.Location = new System.Drawing.Point(28, 648);
            this.lblExportFormat.Name = "lblExportFormat";
            this.lblExportFormat.Size = new System.Drawing.Size(118, 21);
            this.lblExportFormat.TabIndex = 18;
            this.lblExportFormat.Text = "Export Format";
            // 
            // btnExportPdf
            // 
            this.btnExportPdf.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnExportPdf.FlatAppearance.BorderSize = 0;
            this.btnExportPdf.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportPdf.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExportPdf.ForeColor = System.Drawing.Color.White;
            this.btnExportPdf.Location = new System.Drawing.Point(31, 774);
            this.btnExportPdf.Name = "btnExportPdf";
            this.btnExportPdf.Size = new System.Drawing.Size(284, 42);
            this.btnExportPdf.TabIndex = 21;
            this.btnExportPdf.Text = "Export File";
            this.btnExportPdf.UseVisualStyleBackColor = false;
            this.btnExportPdf.Click += new System.EventHandler(this.btnExportPdf_Click);
            // 
            // btnReadTxtFile
            // 
            this.btnReadTxtFile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(162)))), ((int)(((byte)(184)))));
            this.btnReadTxtFile.FlatAppearance.BorderSize = 0;
            this.btnReadTxtFile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReadTxtFile.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnReadTxtFile.ForeColor = System.Drawing.Color.White;
            this.btnReadTxtFile.Location = new System.Drawing.Point(31, 828);
            this.btnReadTxtFile.Name = "btnReadTxtFile";
            this.btnReadTxtFile.Size = new System.Drawing.Size(284, 42);
            this.btnReadTxtFile.TabIndex = 24;
            this.btnReadTxtFile.Text = "Read / Preview TXT File";
            this.btnReadTxtFile.UseVisualStyleBackColor = false;
            this.btnReadTxtFile.Click += new System.EventHandler(this.btnReadTxtFile_Click);
            // 
            // btnPreviewReport
            // 
            this.btnPreviewReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(103)))), ((int)(((byte)(242)))));
            this.btnPreviewReport.FlatAppearance.BorderSize = 0;
            this.btnPreviewReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPreviewReport.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnPreviewReport.ForeColor = System.Drawing.Color.White;
            this.btnPreviewReport.Location = new System.Drawing.Point(31, 720);
            this.btnPreviewReport.Name = "btnPreviewReport";
            this.btnPreviewReport.Size = new System.Drawing.Size(284, 42);
            this.btnPreviewReport.TabIndex = 20;
            this.btnPreviewReport.Text = "Preview Report";
            this.btnPreviewReport.UseVisualStyleBackColor = false;
            this.btnPreviewReport.Click += new System.EventHandler(this.btnPreviewReport_Click);
            // 
            // lblFilterHint
            // 
            this.lblFilterHint.Font = new System.Drawing.Font("Segoe UI", 8.8F);
            this.lblFilterHint.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblFilterHint.Location = new System.Drawing.Point(31, 590);
            this.lblFilterHint.Name = "lblFilterHint";
            this.lblFilterHint.Size = new System.Drawing.Size(284, 54);
            this.lblFilterHint.TabIndex = 17;
            this.lblFilterHint.Text = "Pilih jenis report, lalu klik Preview Report.";
            // 
            // cmbMovementType
            // 
            this.cmbMovementType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMovementType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbMovementType.FormattingEnabled = true;
            this.cmbMovementType.Items.AddRange(new object[] {
            "ALL",
            "IN",
            "OUT"});
            this.cmbMovementType.Location = new System.Drawing.Point(31, 543);
            this.cmbMovementType.Name = "cmbMovementType";
            this.cmbMovementType.Size = new System.Drawing.Size(284, 31);
            this.cmbMovementType.TabIndex = 16;
            // 
            // lblMovementType
            // 
            this.lblMovementType.AutoSize = true;
            this.lblMovementType.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblMovementType.ForeColor = System.Drawing.Color.White;
            this.lblMovementType.Location = new System.Drawing.Point(28, 518);
            this.lblMovementType.Name = "lblMovementType";
            this.lblMovementType.Size = new System.Drawing.Size(133, 21);
            this.lblMovementType.TabIndex = 15;
            this.lblMovementType.Text = "Movement Type";
            // 
            // dtpEndDate
            // 
            this.dtpEndDate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEndDate.Location = new System.Drawing.Point(184, 472);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Size = new System.Drawing.Size(131, 29);
            this.dtpEndDate.TabIndex = 14;
            // 
            // lblEndDate
            // 
            this.lblEndDate.AutoSize = true;
            this.lblEndDate.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblEndDate.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblEndDate.Location = new System.Drawing.Point(181, 449);
            this.lblEndDate.Name = "lblEndDate";
            this.lblEndDate.Size = new System.Drawing.Size(72, 20);
            this.lblEndDate.TabIndex = 13;
            this.lblEndDate.Text = "End Date";
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStartDate.Location = new System.Drawing.Point(31, 472);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(132, 29);
            this.dtpStartDate.TabIndex = 12;
            // 
            // lblStartDate
            // 
            this.lblStartDate.AutoSize = true;
            this.lblStartDate.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblStartDate.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblStartDate.Location = new System.Drawing.Point(28, 449);
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.Size = new System.Drawing.Size(80, 20);
            this.lblStartDate.TabIndex = 11;
            this.lblStartDate.Text = "Start Date";
            // 
            // lblDateRange
            // 
            this.lblDateRange.AutoSize = true;
            this.lblDateRange.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDateRange.ForeColor = System.Drawing.Color.White;
            this.lblDateRange.Location = new System.Drawing.Point(28, 421);
            this.lblDateRange.Name = "lblDateRange";
            this.lblDateRange.Size = new System.Drawing.Size(98, 21);
            this.lblDateRange.TabIndex = 10;
            this.lblDateRange.Text = "Date Range";
            // 
            // cmbSortBy
            // 
            this.cmbSortBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSortBy.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbSortBy.FormattingEnabled = true;
            this.cmbSortBy.Items.AddRange(new object[] {
            "Product Name",
            "Quantity Ascending",
            "Quantity Descending",
            "Price Ascending",
            "Price Descending"});
            this.cmbSortBy.Location = new System.Drawing.Point(31, 374);
            this.cmbSortBy.Name = "cmbSortBy";
            this.cmbSortBy.Size = new System.Drawing.Size(284, 31);
            this.cmbSortBy.TabIndex = 9;
            // 
            // lblSortBy
            // 
            this.lblSortBy.AutoSize = true;
            this.lblSortBy.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSortBy.ForeColor = System.Drawing.Color.White;
            this.lblSortBy.Location = new System.Drawing.Point(28, 349);
            this.lblSortBy.Name = "lblSortBy";
            this.lblSortBy.Size = new System.Drawing.Size(64, 21);
            this.lblSortBy.TabIndex = 8;
            this.lblSortBy.Text = "Sort By";
            // 
            // cmbStockStatus
            // 
            this.cmbStockStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStockStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbStockStatus.FormattingEnabled = true;
            this.cmbStockStatus.Items.AddRange(new object[] {
            "All",
            "Available",
            "Low Stock"});
            this.cmbStockStatus.Location = new System.Drawing.Point(31, 303);
            this.cmbStockStatus.Name = "cmbStockStatus";
            this.cmbStockStatus.Size = new System.Drawing.Size(284, 31);
            this.cmbStockStatus.TabIndex = 7;
            // 
            // lblStockStatus
            // 
            this.lblStockStatus.AutoSize = true;
            this.lblStockStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStockStatus.ForeColor = System.Drawing.Color.White;
            this.lblStockStatus.Location = new System.Drawing.Point(28, 278);
            this.lblStockStatus.Name = "lblStockStatus";
            this.lblStockStatus.Size = new System.Drawing.Size(103, 21);
            this.lblStockStatus.TabIndex = 6;
            this.lblStockStatus.Text = "Stock Status";
            // 
            // cmbReportType
            // 
            this.cmbReportType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReportType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbReportType.FormattingEnabled = true;
            this.cmbReportType.Items.AddRange(new object[] {
            "Inventory Report",
            "Low Stock Report",
            "Stock Mutation Report",
            "Dashboard Summary Report"});
            this.cmbReportType.Location = new System.Drawing.Point(31, 232);
            this.cmbReportType.Name = "cmbReportType";
            this.cmbReportType.Size = new System.Drawing.Size(284, 31);
            this.cmbReportType.TabIndex = 5;
            this.cmbReportType.SelectedIndexChanged += new System.EventHandler(this.cmbReportType_SelectedIndexChanged);
            // 
            // lblReportType
            // 
            this.lblReportType.AutoSize = true;
            this.lblReportType.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblReportType.ForeColor = System.Drawing.Color.White;
            this.lblReportType.Location = new System.Drawing.Point(28, 207);
            this.lblReportType.Name = "lblReportType";
            this.lblReportType.Size = new System.Drawing.Size(101, 21);
            this.lblReportType.TabIndex = 4;
            this.lblReportType.Text = "Report Type";
            // 
            // txtKeyword
            // 
            this.txtKeyword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtKeyword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtKeyword.Location = new System.Drawing.Point(31, 162);
            this.txtKeyword.Name = "txtKeyword";
            this.txtKeyword.Size = new System.Drawing.Size(284, 30);
            this.txtKeyword.TabIndex = 3;
            // 
            // lblKeyword
            // 
            this.lblKeyword.AutoSize = true;
            this.lblKeyword.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblKeyword.ForeColor = System.Drawing.Color.White;
            this.lblKeyword.Location = new System.Drawing.Point(28, 137);
            this.lblKeyword.Name = "lblKeyword";
            this.lblKeyword.Size = new System.Drawing.Size(77, 21);
            this.lblKeyword.TabIndex = 2;
            this.lblKeyword.Text = "Keyword";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblSubtitle.Location = new System.Drawing.Point(28, 72);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(286, 50);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Preview inventory, low stock, mutation, and dashboard reports with Crystal Report" +
    ".";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(24, 24);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(218, 41);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Export Report";
            // 
            // panelRightContent
            // 
            this.panelRightContent.BackColor = System.Drawing.Color.White;
            this.panelRightContent.Controls.Add(this.txtTxtFilePreview);
            this.panelRightContent.Controls.Add(this.dgvPreviewData);
            this.panelRightContent.Controls.Add(this.crystalReportViewer1);
            this.panelRightContent.Controls.Add(this.panelHeader);
            this.panelRightContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRightContent.Location = new System.Drawing.Point(350, 0);
            this.panelRightContent.Margin = new System.Windows.Forms.Padding(0);
            this.panelRightContent.Name = "panelRightContent";
            this.panelRightContent.Padding = new System.Windows.Forms.Padding(16);
            this.panelRightContent.Size = new System.Drawing.Size(930, 760);
            this.panelRightContent.TabIndex = 1;
            // 
            // txtTxtFilePreview
            // 
            this.txtTxtFilePreview.BackColor = System.Drawing.Color.White;
            this.txtTxtFilePreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTxtFilePreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTxtFilePreview.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtTxtFilePreview.Location = new System.Drawing.Point(16, 68);
            this.txtTxtFilePreview.Name = "txtTxtFilePreview";
            this.txtTxtFilePreview.ReadOnly = true;
            this.txtTxtFilePreview.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Both;
            this.txtTxtFilePreview.Size = new System.Drawing.Size(898, 676);
            this.txtTxtFilePreview.TabIndex = 3;
            this.txtTxtFilePreview.Text = "";
            this.txtTxtFilePreview.Visible = false;
            this.txtTxtFilePreview.WordWrap = false;
            // 
            // dgvPreviewData
            // 
            this.dgvPreviewData.AllowUserToAddRows = false;
            this.dgvPreviewData.AllowUserToDeleteRows = false;
            this.dgvPreviewData.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPreviewData.BackgroundColor = System.Drawing.Color.White;
            this.dgvPreviewData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPreviewData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPreviewData.Location = new System.Drawing.Point(16, 68);
            this.dgvPreviewData.Name = "dgvPreviewData";
            this.dgvPreviewData.ReadOnly = true;
            this.dgvPreviewData.RowHeadersWidth = 51;
            this.dgvPreviewData.RowTemplate.Height = 24;
            this.dgvPreviewData.Size = new System.Drawing.Size(898, 676);
            this.dgvPreviewData.TabIndex = 2;
            this.dgvPreviewData.Visible = false;
            this.dgvPreviewData.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPreviewData_CellContentClick);
            // 
            // crystalReportViewer1
            // 
            this.crystalReportViewer1.ActiveViewIndex = -1;
            this.crystalReportViewer1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crystalReportViewer1.Cursor = System.Windows.Forms.Cursors.Default;
            this.crystalReportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.crystalReportViewer1.Location = new System.Drawing.Point(16, 68);
            this.crystalReportViewer1.Name = "crystalReportViewer1";
            this.crystalReportViewer1.Size = new System.Drawing.Size(898, 676);
            this.crystalReportViewer1.TabIndex = 1;
            this.crystalReportViewer1.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.White;
            this.panelHeader.Controls.Add(this.lblViewerTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(16, 16);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(898, 52);
            this.panelHeader.TabIndex = 0;
            // 
            // lblViewerTitle
            // 
            this.lblViewerTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblViewerTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblViewerTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(49)))), ((int)(((byte)(66)))));
            this.lblViewerTitle.Location = new System.Drawing.Point(0, 0);
            this.lblViewerTitle.Name = "lblViewerTitle";
            this.lblViewerTitle.Size = new System.Drawing.Size(898, 52);
            this.lblViewerTitle.TabIndex = 0;
            this.lblViewerTitle.Text = "Crystal Report Preview";
            this.lblViewerTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ReportExportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 760);
            this.Controls.Add(this.mainLayout);
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.Name = "ReportExportForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Export Report";
            this.mainLayout.ResumeLayout(false);
            this.panelLeftMenu.ResumeLayout(false);
            this.panelLeftMenu.PerformLayout();
            this.panelRightContent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPreviewData)).EndInit();
            this.panelHeader.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
    }
}

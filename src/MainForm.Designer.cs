using System;
using System.Windows.Forms;

namespace StockEase
{
	partial class MainForm
	{
		private System.ComponentModel.IContainer components = null;

		private MenuStrip menuStripMain;
		private ToolStripMenuItem dashboardToolStripMenuItem;
		private ToolStripMenuItem productToolStripMenuItem;
		private ToolStripMenuItem productListToolStripMenuItem;
		private ToolStripMenuItem stockToolStripMenuItem;
		private ToolStripMenuItem stockMutationToolStripMenuItem;
		private ToolStripMenuItem stockMutationListToolStripMenuItem;
		private ToolStripMenuItem reportToolStripMenuItem;
		private ToolStripMenuItem exportReportToolStripMenuItem;
		private ToolStripMenuItem accountToolStripMenuItem;
		private ToolStripMenuItem logoutToolStripMenuItem;
		private ToolStripMenuItem exitToolStripMenuItem;
		private ToolStripMenuItem helpToolStripMenuItem;
		private ToolStripMenuItem aboutToolStripMenuItem;

		private Panel panelTopBar;
		private Label lblAppTitle;
		private Label lblRoleInfo;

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
			this.menuStripMain = new System.Windows.Forms.MenuStrip();
			this.dashboardToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.productToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.productListToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.stockToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.stockMutationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.stockMutationListToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.reportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.exportReportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.accountToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.logoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.panelTopBar = new System.Windows.Forms.Panel();
			this.lblRoleInfo = new System.Windows.Forms.Label();
			this.lblAppTitle = new System.Windows.Forms.Label();
			this.userManagementToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.manageUserToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.menuStripMain.SuspendLayout();
			this.panelTopBar.SuspendLayout();
			this.SuspendLayout();
			// 
			// menuStripMain
			// 
			this.menuStripMain.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.menuStripMain.ImageScalingSize = new System.Drawing.Size(20, 20);
			this.menuStripMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.dashboardToolStripMenuItem,
            this.productToolStripMenuItem,
            this.stockToolStripMenuItem,
            this.reportToolStripMenuItem,
            this.accountToolStripMenuItem,
            this.helpToolStripMenuItem,
            this.userManagementToolStripMenuItem});
			this.menuStripMain.Location = new System.Drawing.Point(0, 0);
			this.menuStripMain.Name = "menuStripMain";
			this.menuStripMain.Padding = new System.Windows.Forms.Padding(6, 3, 0, 3);
			this.menuStripMain.Size = new System.Drawing.Size(1200, 33);
			this.menuStripMain.TabIndex = 0;
			this.menuStripMain.Text = "menuStripMain";
			// 
			// dashboardToolStripMenuItem
			// 
			this.dashboardToolStripMenuItem.Name = "dashboardToolStripMenuItem";
			this.dashboardToolStripMenuItem.Size = new System.Drawing.Size(107, 27);
			this.dashboardToolStripMenuItem.Text = "Dashboard";
			this.dashboardToolStripMenuItem.Click += new System.EventHandler(this.dashboardToolStripMenuItem_Click);
			// 
			// productToolStripMenuItem
			// 
			this.productToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.productListToolStripMenuItem});
			this.productToolStripMenuItem.Name = "productToolStripMenuItem";
			this.productToolStripMenuItem.Size = new System.Drawing.Size(84, 27);
			this.productToolStripMenuItem.Text = "Product";
			// 
			// productListToolStripMenuItem
			// 
			this.productListToolStripMenuItem.Name = "productListToolStripMenuItem";
			this.productListToolStripMenuItem.Size = new System.Drawing.Size(196, 28);
			this.productListToolStripMenuItem.Text = "Product List";
			this.productListToolStripMenuItem.Click += new System.EventHandler(this.productListToolStripMenuItem_Click);
			// 
			// stockToolStripMenuItem
			// 
			this.stockToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.stockMutationToolStripMenuItem,
            this.stockMutationListToolStripMenuItem});
			this.stockToolStripMenuItem.Name = "stockToolStripMenuItem";
			this.stockToolStripMenuItem.Size = new System.Drawing.Size(64, 27);
			this.stockToolStripMenuItem.Text = "Stock";
			// 
			// stockMutationToolStripMenuItem
			// 
			this.stockMutationToolStripMenuItem.Name = "stockMutationToolStripMenuItem";
			this.stockMutationToolStripMenuItem.Size = new System.Drawing.Size(239, 28);
			this.stockMutationToolStripMenuItem.Text = "Stock Mutation";
			this.stockMutationToolStripMenuItem.Click += new System.EventHandler(this.stockMutationToolStripMenuItem_Click);
			// 
			// stockMutationListToolStripMenuItem
			// 
			this.stockMutationListToolStripMenuItem.Name = "stockMutationListToolStripMenuItem";
			this.stockMutationListToolStripMenuItem.Size = new System.Drawing.Size(239, 28);
			this.stockMutationListToolStripMenuItem.Text = "Stock Mutation List";
			this.stockMutationListToolStripMenuItem.Click += new System.EventHandler(this.stockMutationListToolStripMenuItem_Click);
			// 
			// reportToolStripMenuItem
			// 
			this.reportToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.exportReportToolStripMenuItem});
			this.reportToolStripMenuItem.Name = "reportToolStripMenuItem";
			this.reportToolStripMenuItem.Size = new System.Drawing.Size(75, 27);
			this.reportToolStripMenuItem.Text = "Report";
			// 
			// exportReportToolStripMenuItem
			// 
			this.exportReportToolStripMenuItem.Name = "exportReportToolStripMenuItem";
			this.exportReportToolStripMenuItem.Size = new System.Drawing.Size(199, 28);
			this.exportReportToolStripMenuItem.Text = "Export Report";
			this.exportReportToolStripMenuItem.Click += new System.EventHandler(this.exportReportToolStripMenuItem_Click);
			// 
			// accountToolStripMenuItem
			// 
			this.accountToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.logoutToolStripMenuItem,
            this.exitToolStripMenuItem});
			this.accountToolStripMenuItem.Name = "accountToolStripMenuItem";
			this.accountToolStripMenuItem.Size = new System.Drawing.Size(87, 27);
			this.accountToolStripMenuItem.Text = "Account";
			// 
			// logoutToolStripMenuItem
			// 
			this.logoutToolStripMenuItem.Name = "logoutToolStripMenuItem";
			this.logoutToolStripMenuItem.Size = new System.Drawing.Size(148, 28);
			this.logoutToolStripMenuItem.Text = "Logout";
			this.logoutToolStripMenuItem.Click += new System.EventHandler(this.logoutToolStripMenuItem_Click);
			// 
			// exitToolStripMenuItem
			// 
			this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
			this.exitToolStripMenuItem.Size = new System.Drawing.Size(148, 28);
			this.exitToolStripMenuItem.Text = "Exit";
			this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
			// 
			// helpToolStripMenuItem
			// 
			this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aboutToolStripMenuItem});
			this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
			this.helpToolStripMenuItem.Size = new System.Drawing.Size(59, 27);
			this.helpToolStripMenuItem.Text = "Help";
			// 
			// aboutToolStripMenuItem
			// 
			this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
			this.aboutToolStripMenuItem.Size = new System.Drawing.Size(224, 28);
			this.aboutToolStripMenuItem.Text = "About";
			this.aboutToolStripMenuItem.Click += new System.EventHandler(this.aboutToolStripMenuItem_Click);
			// 
			// panelTopBar
			// 
			this.panelTopBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(65)))));
			this.panelTopBar.Controls.Add(this.lblRoleInfo);
			this.panelTopBar.Controls.Add(this.lblAppTitle);
			this.panelTopBar.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelTopBar.Location = new System.Drawing.Point(0, 33);
			this.panelTopBar.Name = "panelTopBar";
			this.panelTopBar.Size = new System.Drawing.Size(1200, 60);
			this.panelTopBar.TabIndex = 1;
			// 
			// lblRoleInfo
			// 
			this.lblRoleInfo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.lblRoleInfo.AutoSize = true;
			this.lblRoleInfo.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.lblRoleInfo.ForeColor = System.Drawing.Color.White;
			this.lblRoleInfo.Location = new System.Drawing.Point(1060, 20);
			this.lblRoleInfo.Name = "lblRoleInfo";
			this.lblRoleInfo.Size = new System.Drawing.Size(61, 23);
			this.lblRoleInfo.TabIndex = 1;
			this.lblRoleInfo.Text = "Role: -";
			// 
			// lblAppTitle
			// 
			this.lblAppTitle.AutoSize = true;
			this.lblAppTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
			this.lblAppTitle.ForeColor = System.Drawing.Color.White;
			this.lblAppTitle.Location = new System.Drawing.Point(20, 13);
			this.lblAppTitle.Name = "lblAppTitle";
			this.lblAppTitle.Size = new System.Drawing.Size(143, 37);
			this.lblAppTitle.TabIndex = 0;
			this.lblAppTitle.Text = "StockEase";
			// 
			// userManagementToolStripMenuItem
			// 
			this.userManagementToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.manageUserToolStripMenuItem});
			this.userManagementToolStripMenuItem.Name = "userManagementToolStripMenuItem";
			this.userManagementToolStripMenuItem.Size = new System.Drawing.Size(165, 27);
			this.userManagementToolStripMenuItem.Text = "User Management";
			// 
			// manageUserToolStripMenuItem
			// 
			this.manageUserToolStripMenuItem.Name = "manageUserToolStripMenuItem";
			this.manageUserToolStripMenuItem.Size = new System.Drawing.Size(224, 28);
			this.manageUserToolStripMenuItem.Text = "Manage User";
			this.manageUserToolStripMenuItem.Click += new System.EventHandler(this.manageUserToolStripMenuItem_Click);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1200, 700);
			this.Controls.Add(this.panelTopBar);
			this.Controls.Add(this.menuStripMain);
			this.IsMdiContainer = true;
			this.MainMenuStrip = this.menuStripMain;
			this.Name = "MainForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "StockEase";
			this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			this.Load += new System.EventHandler(this.MainForm_Load);
			this.menuStripMain.ResumeLayout(false);
			this.menuStripMain.PerformLayout();
			this.panelTopBar.ResumeLayout(false);
			this.panelTopBar.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

        #endregion

        private ToolStripMenuItem userManagementToolStripMenuItem;
        private ToolStripMenuItem manageUserToolStripMenuItem;
    }
}
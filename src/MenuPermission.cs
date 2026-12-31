namespace StockEase
{
    //Class ini berfungsi untuk mengatur dan membatasi hak akses setiap jenis user
    internal class MenuPermission
    {
        public bool CanViewDashboard { get; set; }

        public bool CanViewProductList { get; set; }
        public bool CanEditProduct { get; set; }
        public bool CanFilterProduct { get; set; }

        public bool CanCreateStockMutation { get; set; }
        public bool CanViewStockMutationList { get; set; }

        public bool CanViewReport { get; set; }
        public bool CanExportReport { get; set; }

        public bool CanManageUser { get; set; }

        public bool CanLogout { get; set; }
        public bool CanExit { get; set; }
        public bool CanViewAbout { get; set; }
    }
}

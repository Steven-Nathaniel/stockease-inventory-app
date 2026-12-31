using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace StockEase
{
    // Namespace ini diseragamkan ke StockEase agar konsisten dengan RootNamespace project.
	internal class Stock
	{
		private int productId;
		private int stockId;
		private int quantity;
		private DateTime lastUpdated;

		// Constructor stok menyimpan relasi produk, id stok, jumlah terakhir, dan waktu pembaruan stok.

		public Stock(int productId, int stockId, int quantity, DateTime lastUpdated)
		{
		    // Constructor/model ini menyimpan nilai dari database atau form ke property objek.
		    // Objek tersebut dipakai agar data dapat dipindahkan antar form dan repository dengan struktur jelas.

			this.ProductId = productId;
			this.stockId = stockId;
			this.Quantity = quantity;
			this.LastUpdated = lastUpdated;
		}

		public int ProductId
		{
			get { return productId; }
			set { productId = value; }
		}
		public int StockId
		{
			get { return stockId; }
			set { stockId = value; }
		}

		public int Quantity
		{
			get { return quantity; }
			set { quantity = value; }
		}

		public DateTime LastUpdated
		{
			get { return lastUpdated; }
			set { lastUpdated = value; }
		}
		//public int StockId
		//{
		//	get { return stockId; }
		//	set { stockId = value; }
		//}
	}
}

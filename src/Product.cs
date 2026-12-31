using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace StockEase
{
    // Namespace ini diseragamkan ke StockEase agar konsisten dengan RootNamespace project.

	public class Product
	{
		private int productId;
		private string productCode;
		private string barcode;
		private string productName;
		private string categoryId;
		private decimal costPrice;
		private decimal sellingPrice;
		private string unit;
		private string description;
		private bool isActive;
		private DateTime createdDate;
		private DateTime modifiedDate;

		// Constructor produk menyimpan identitas produk, harga, kategori, unit, status aktif, dan metadata waktu.

		public Product(int productId, string productCode, string productName, string categoryId, decimal costPrice, 
			decimal sellingPrice, string unit, string description, bool isActive, DateTime createdDate, DateTime modifiedDate, string barcode)
		{
		    // Constructor/model ini menyimpan nilai dari database atau form ke property objek.
		    // Objek tersebut dipakai agar data dapat dipindahkan antar form dan repository dengan struktur jelas.

			this.productId = productId;
			this.productCode = productCode;
			this.productName = productName;
			this.categoryId = categoryId;
			this.costPrice = costPrice;
			this.sellingPrice = sellingPrice;
			this.unit = unit;
			this.description = description;
			this.isActive = isActive;
			this.createdDate = createdDate; 
			this.modifiedDate = modifiedDate;
			this.barcode = barcode;
		}
		public int ProductId { 
			get { return productId; } 
			set { productId = value; }
		}
		public string ProductCode { 
			get { return productCode; } 
			set { productCode = value; }
		}
		public string Barcode { 
			get { return barcode; } 
			set { barcode = value; }
		}

		public string ProductName { 
			get { return productName; } 
			set { productName = value; }
		}			
		public string CategoryId { 
			get { return categoryId; } 
			set { categoryId = value; }
		}		
		public decimal CostPrice { 
			get { return costPrice; } 
			set { costPrice = value; }
		}	
		public decimal SellingPrice { 
			get { return sellingPrice; } 
			set { sellingPrice = value; }
		}
		public string Unit { 
			get { return unit; } 
			set { unit = value; }
		}	
		public string Description { 
			get { return description; } 
			set { description = value; }
		}	
		public bool IsActive { 
			get { return isActive; } 
			set { isActive = value; }
		}
		public DateTime CreatedDate { 
			get { return createdDate; } 
			set { createdDate = value; }
		}
		public DateTime ModifiedDate { 
			get { return modifiedDate; } 
			set { modifiedDate = value; }
		}
	}
}

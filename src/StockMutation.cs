using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace StockEase
{
    // Namespace ini diseragamkan ke StockEase agar konsisten dengan RootNamespace project.
	internal class StockMutation
	{
		private int mutationId;
		private int productId;
		private string movementType;
		private int quantity;
		private int beforeStock;
		private int afterStock;
		private string reference;
		private string notes;
		private DateTime createdDate;
		
		// Constructor mutasi stok menyimpan detail perubahan stok dari sebelum sampai sesudah transaksi.
		
		public StockMutation(int productId, string movementType, int quantity, int beforeStock, int afterStock, string rerefrence, string notes,DateTime createDate) {
		    // Constructor/model ini menyimpan nilai dari database atau form ke property objek.
		    // Objek tersebut dipakai agar data dapat dipindahkan antar form dan repository dengan struktur jelas.
 
			this.ProductId = productId;
			this.MovementType = movementType;
			this.Quantity = quantity;	
			this.BeforeStock = beforeStock;
			this.AfterStock = afterStock;
			this.Reference = rerefrence;
			this.Notes = notes;
			this.CreatedDate = createDate;
		}

		public int MutationId { get => mutationId; set => mutationId = value; }
		public int ProductId { get => productId; set => productId = value; }
		public string MovementType { get => movementType; set => movementType = value; }
		public int Quantity { get => quantity; set => quantity = value; }
		public int BeforeStock { get => beforeStock; set => beforeStock = value; }
		public int AfterStock { get => afterStock; set => afterStock = value;}
		public string Reference { get => reference; set => reference = value;} 
		public string Notes { get => notes; set => notes = value; }
		public DateTime CreatedDate { get => createdDate; set => createdDate = value; }

	}
}

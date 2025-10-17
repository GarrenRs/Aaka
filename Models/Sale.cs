
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LocalSalesInventoryPro.Models;

public class Sale
{
	[Key]
	public int Id { get; set; }

	public string InvoiceNumber { get; set; } = string.Empty;

	public DateTime SaleDate { get; set; } = DateTime.Now;

	public decimal TotalAmount { get; set; }

	public decimal DiscountAmount { get; set; }

	public decimal FinalAmount { get; set; }

	public decimal ProfitAmount { get; set; }

	public string? CustomerName { get; set; }

	public string? Notes { get; set; }

	public List<SaleItem> Items { get; set; } = new();
}

public class SaleItem
{
	[Key]
	public int Id { get; set; }

	public int SaleId { get; set; }

	[ForeignKey("SaleId")]
	public Sale? Sale { get; set; }

	public int ProductId { get; set; }

	[ForeignKey("ProductId")]
	public Product? Product { get; set; }

	public string ProductName { get; set; } = string.Empty;

	public int Quantity { get; set; }

	public decimal UnitPrice { get; set; }

	public decimal UnitCost { get; set; }

	public decimal TotalPrice => Quantity * UnitPrice;

	public decimal TotalProfit => Quantity * (UnitPrice - UnitCost);
}

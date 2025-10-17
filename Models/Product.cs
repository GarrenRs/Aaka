
using System.ComponentModel.DataAnnotations;

namespace LocalSalesInventoryPro.Models;

public class Product
{
	[Key]
	public int Id { get; set; }

	[Required]
	public string Name { get; set; } = string.Empty;

	public string? Description { get; set; }

	public string? Barcode { get; set; }

	[Required]
	public decimal Price { get; set; }

	[Required]
	public decimal Cost { get; set; }

	public int Quantity { get; set; }

	public int MinimumQuantity { get; set; } = 10;

	public string? Category { get; set; }

	public string? ImagePath { get; set; }

	public DateTime CreatedAt { get; set; } = DateTime.Now;

	public DateTime? UpdatedAt { get; set; }

	public bool IsActive { get; set; } = true;

	// خاصية محسوبة للربح
	public decimal Profit => Price - Cost;

	// خاصية محسوبة للتحقق من نقص المخزون
	public bool IsLowStock => Quantity <= MinimumQuantity;
}

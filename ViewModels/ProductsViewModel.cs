
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LocalSalesInventoryPro.Models;
using LocalSalesInventoryPro.Services;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;

namespace LocalSalesInventoryPro.ViewModels;

public partial class ProductsViewModel : ObservableObject
{
	private readonly DatabaseService _db;

	[ObservableProperty]
	private ObservableCollection<Product> products = new();

	[ObservableProperty]
	private Product? selectedProduct;

	[ObservableProperty]
	private string searchText = string.Empty;

	public ProductsViewModel(DatabaseService db)
	{
		_db = db;
		LoadProducts();
	}

	[RelayCommand]
	private async Task LoadProducts()
	{
		var productList = await _db.Products
			.Where(p => p.IsActive)
			.OrderByDescending(p => p.CreatedAt)
			.ToListAsync();

		Products = new ObservableCollection<Product>(productList);
	}

	[RelayCommand]
	private async Task SearchProducts()
	{
		if (string.IsNullOrWhiteSpace(SearchText))
		{
			await LoadProducts();
			return;
		}

		var results = await _db.Products
			.Where(p => p.IsActive && 
				(p.Name.Contains(SearchText) || 
				 p.Barcode != null && p.Barcode.Contains(SearchText)))
			.ToListAsync();

		Products = new ObservableCollection<Product>(results);
	}

	[RelayCommand]
	private async Task AddProduct()
	{
		var newProduct = new Product
		{
			Name = "منتج جديد",
			Price = 0,
			Cost = 0,
			Quantity = 0
		};

		_db.Products.Add(newProduct);
		await _db.SaveChangesAsync();
		await LoadProducts();
	}

	[RelayCommand]
	private async Task DeleteProduct(Product product)
	{
		if (product != null)
		{
			product.IsActive = false;
			await _db.SaveChangesAsync();
			await LoadProducts();
		}
	}

	[RelayCommand]
	private async Task SaveProduct(Product product)
	{
		if (product != null)
		{
			product.UpdatedAt = DateTime.Now;
			await _db.SaveChangesAsync();
			await LoadProducts();
		}
	}
}

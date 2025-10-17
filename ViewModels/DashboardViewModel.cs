
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LocalSalesInventoryPro.Services;
using Microsoft.EntityFrameworkCore;

namespace LocalSalesInventoryPro.ViewModels;

public partial class DashboardViewModel : ObservableObject
{
	private readonly DatabaseService _db;

	[ObservableProperty]
	private decimal totalSales;

	[ObservableProperty]
	private decimal totalProfit;

	[ObservableProperty]
	private int lowStockCount;

	[ObservableProperty]
	private int totalProducts;

	[ObservableProperty]
	private decimal todaySales;

	public DashboardViewModel(DatabaseService db)
	{
		_db = db;
		LoadDashboardData();
	}

	[RelayCommand]
	private async Task LoadDashboardData()
	{
		// إجمالي المبيعات
		TotalSales = await _db.Sales.SumAsync(s => (decimal?)s.FinalAmount) ?? 0;

		// إجمالي الأرباح
		TotalProfit = await _db.Sales.SumAsync(s => (decimal?)s.ProfitAmount) ?? 0;

		// عدد المنتجات قليلة المخزون
		LowStockCount = await _db.Products.CountAsync(p => p.IsLowStock && p.IsActive);

		// إجمالي المنتجات
		TotalProducts = await _db.Products.CountAsync(p => p.IsActive);

		// مبيعات اليوم
		var today = DateTime.Today;
		TodaySales = await _db.Sales
			.Where(s => s.SaleDate.Date == today)
			.SumAsync(s => (decimal?)s.FinalAmount) ?? 0;
	}
}

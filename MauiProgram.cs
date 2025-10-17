
using CommunityToolkit.Maui;
using LocalSalesInventoryPro.Services;
using LocalSalesInventoryPro.ViewModels;
using LocalSalesInventoryPro.Views;
using Microsoft.Extensions.Logging;
using SkiaSharp.Views.Maui.Controls.Hosting;

namespace LocalSalesInventoryPro;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.UseMauiCommunityToolkit()
			.UseSkiaSharp()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("Cairo-Regular.ttf", "CairoRegular");
				fonts.AddFont("Cairo-Bold.ttf", "CairoBold");
				fonts.AddFont("Cairo-SemiBold.ttf", "CairoSemiBold");
				fonts.AddFont("Tajawal-Regular.ttf", "TajawalRegular");
				fonts.AddFont("Tajawal-Bold.ttf", "TajawalBold");
			});

		// Services
		builder.Services.AddSingleton<DatabaseService>();
		builder.Services.AddSingleton<SettingsService>();
		builder.Services.AddSingleton<ThemeService>();
		builder.Services.AddSingleton<BackupService>();

		// ViewModels
		builder.Services.AddTransient<DashboardViewModel>();
		builder.Services.AddTransient<ProductsViewModel>();
		builder.Services.AddTransient<POSViewModel>();
		builder.Services.AddTransient<InventoryViewModel>();
		builder.Services.AddTransient<ReportsViewModel>();
		builder.Services.AddTransient<SettingsViewModel>();

		// Views
		builder.Services.AddTransient<DashboardPage>();
		builder.Services.AddTransient<ProductsPage>();
		builder.Services.AddTransient<POSPage>();
		builder.Services.AddTransient<InventoryPage>();
		builder.Services.AddTransient<ReportsPage>();
		builder.Services.AddTransient<SettingsPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}

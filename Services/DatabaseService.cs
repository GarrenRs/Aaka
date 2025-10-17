
using LocalSalesInventoryPro.Models;
using Microsoft.EntityFrameworkCore;

namespace LocalSalesInventoryPro.Services;

public class DatabaseService : DbContext
{
	public DbSet<Product> Products { get; set; }
	public DbSet<Sale> Sales { get; set; }
	public DbSet<SaleItem> SaleItems { get; set; }
	public DbSet<Supplier> Suppliers { get; set; }
	public DbSet<AppSettings> Settings { get; set; }

	public DatabaseService()
	{
		Database.EnsureCreated();
		SeedData();
	}

	protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
	{
		var dbPath = Path.Combine(FileSystem.AppDataDirectory, "salesinventory.db");
		optionsBuilder.UseSqlite($"Data Source={dbPath}");
	}

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);

		// تكوين العلاقات
		modelBuilder.Entity<Sale>()
			.HasMany(s => s.Items)
			.WithOne(i => i.Sale)
			.HasForeignKey(i => i.SaleId)
			.OnDelete(DeleteBehavior.Cascade);

		// فهرسة
		modelBuilder.Entity<Product>()
			.HasIndex(p => p.Barcode);

		modelBuilder.Entity<Sale>()
			.HasIndex(s => s.InvoiceNumber);
	}

	private void SeedData()
	{
		if (!Settings.Any())
		{
			Settings.Add(new AppSettings());
			SaveChanges();
		}

		if (!Products.Any())
		{
			var sampleProducts = new List<Product>
			{
				new() { Name = "لابتوب Dell", Barcode = "1001", Price = 3500, Cost = 3000, Quantity = 15, Category = "أجهزة إلكترونية" },
				new() { Name = "ماوس لاسلكي", Barcode = "1002", Price = 150, Cost = 100, Quantity = 50, Category = "ملحقات" },
				new() { Name = "لوحة مفاتيح ميكانيكية", Barcode = "1003", Price = 350, Cost = 250, Quantity = 30, Category = "ملحقات" },
				new() { Name = "شاشة 27 بوصة", Barcode = "1004", Price = 1200, Cost = 900, Quantity = 8, MinimumQuantity = 5, Category = "شاشات" },
				new() { Name = "سماعات بلوتوث", Barcode = "1005", Price = 250, Cost = 180, Quantity = 25, Category = "صوتيات" }
			};

			Products.AddRange(sampleProducts);
			SaveChanges();
		}
	}
}

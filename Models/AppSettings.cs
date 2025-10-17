
using System.ComponentModel.DataAnnotations;

namespace LocalSalesInventoryPro.Models;

public class AppSettings
{
	[Key]
	public int Id { get; set; }

	public string BusinessName { get; set; } = "Local Sales & Inventory Pro";

	public string Language { get; set; } = "ar";

	public string Currency { get; set; } = "SAR";

	public bool IsDarkMode { get; set; } = false;

	public bool AutoBackup { get; set; } = true;

	public int BackupIntervalDays { get; set; } = 7;

	public DateTime? LastBackupDate { get; set; }

	public string? BackupPath { get; set; }
}

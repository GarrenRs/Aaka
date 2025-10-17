
using LocalSalesInventoryPro.Models;

namespace LocalSalesInventoryPro.Services;

public class SettingsService
{
	private readonly DatabaseService _db;

	public SettingsService(DatabaseService db)
	{
		_db = db;
	}

	public AppSettings GetSettings()
	{
		return _db.Settings.FirstOrDefault() ?? new AppSettings();
	}

	public void SaveSettings(AppSettings settings)
	{
		var existing = _db.Settings.FirstOrDefault();
		if (existing != null)
		{
			existing.BusinessName = settings.BusinessName;
			existing.Language = settings.Language;
			existing.Currency = settings.Currency;
			existing.IsDarkMode = settings.IsDarkMode;
			existing.AutoBackup = settings.AutoBackup;
			existing.BackupIntervalDays = settings.BackupIntervalDays;
			existing.BackupPath = settings.BackupPath;
			
			_db.SaveChanges();
		}
	}

	public void UpdateTheme(bool isDark)
	{
		var settings = GetSettings();
		settings.IsDarkMode = isDark;
		SaveSettings(settings);
	}
}


namespace LocalSalesInventoryPro.Services;

public class BackupService
{
	private readonly DatabaseService _db;
	private readonly SettingsService _settingsService;

	public BackupService(DatabaseService db, SettingsService settingsService)
	{
		_db = db;
		_settingsService = settingsService;
	}

	public async Task<bool> CreateBackup()
	{
		try
		{
			var dbPath = Path.Combine(FileSystem.AppDataDirectory, "salesinventory.db");
			var backupFolder = Path.Combine(FileSystem.AppDataDirectory, "Backups");
			
			if (!Directory.Exists(backupFolder))
				Directory.CreateDirectory(backupFolder);

			var backupFileName = $"backup_{DateTime.Now:yyyyMMdd_HHmmss}.db";
			var backupPath = Path.Combine(backupFolder, backupFileName);

			File.Copy(dbPath, backupPath, true);

			var settings = _settingsService.GetSettings();
			settings.LastBackupDate = DateTime.Now;
			settings.BackupPath = backupPath;
			_settingsService.SaveSettings(settings);

			return true;
		}
		catch
		{
			return false;
		}
	}

	public async Task CheckAutoBackup()
	{
		var settings = _settingsService.GetSettings();
		if (settings.AutoBackup && 
		    (settings.LastBackupDate == null || 
		     (DateTime.Now - settings.LastBackupDate.Value).Days >= settings.BackupIntervalDays))
		{
			await CreateBackup();
		}
	}
}

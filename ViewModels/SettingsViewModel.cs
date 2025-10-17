
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LocalSalesInventoryPro.Services;

namespace LocalSalesInventoryPro.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
	private readonly ThemeService _themeService;
	private readonly BackupService _backupService;

	public SettingsViewModel(ThemeService themeService, BackupService backupService)
	{
		_themeService = themeService;
		_backupService = backupService;
	}

	[RelayCommand]
	private void ToggleTheme()
	{
		_themeService.ToggleTheme();
	}

	[RelayCommand]
	private async Task CreateBackup()
	{
		await _backupService.CreateBackup();
	}
}

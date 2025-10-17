
namespace LocalSalesInventoryPro.Services;

public class ThemeService
{
	private readonly SettingsService _settingsService;

	public ThemeService(SettingsService settingsService)
	{
		_settingsService = settingsService;
	}

	public void ApplySavedTheme()
	{
		var settings = _settingsService.GetSettings();
		Application.Current!.UserAppTheme = settings.IsDarkMode ? AppTheme.Dark : AppTheme.Light;
	}

	public void ToggleTheme()
	{
		var isDark = Application.Current!.UserAppTheme == AppTheme.Dark;
		Application.Current.UserAppTheme = isDark ? AppTheme.Light : AppTheme.Dark;
		_settingsService.UpdateTheme(!isDark);
	}
}

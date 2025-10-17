using LocalSalesInventoryPro.Services;

namespace LocalSalesInventoryPro;

public partial class App : Application
{
    private readonly SettingsService _settingsService;
    private readonly ThemeService _themeService;

    public App(SettingsService settingsService, ThemeService themeService)
    {
        InitializeComponent();
        _settingsService = settingsService;
        _themeService = themeService;

        // تطبيق الثيم المحفوظ
        _themeService.ApplySavedTheme();

        MainPage = new AppShell();
    }
}


using LocalSalesInventoryPro.ViewModels;

namespace LocalSalesInventoryPro.Views;

public partial class SettingsPage : ContentPage
{
	public SettingsPage(SettingsViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}

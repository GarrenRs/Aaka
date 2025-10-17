
using LocalSalesInventoryPro.ViewModels;

namespace LocalSalesInventoryPro.Views;

public partial class DashboardPage : ContentPage
{
	public DashboardPage(DashboardViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}


using LocalSalesInventoryPro.ViewModels;

namespace LocalSalesInventoryPro.Views;

public partial class POSPage : ContentPage
{
	public POSPage(POSViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}

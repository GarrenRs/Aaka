
using LocalSalesInventoryPro.ViewModels;

namespace LocalSalesInventoryPro.Views;

public partial class ProductsPage : ContentPage
{
	public ProductsPage(ProductsViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}

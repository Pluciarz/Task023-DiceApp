using mobilna.ViewModels;

namespace mobilna.Views;

public partial class ResultPage : ContentPage
{
	public ResultPage(ResultViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}
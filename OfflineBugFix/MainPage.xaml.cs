namespace OfflineBugFix;

using OfflineBugFix.ViewModels;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();

		var services = Application.Current?.Handler?.MauiContext?.Services;
		BindingContext = services?.GetService<MainPageViewModel>();
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		if (BindingContext is MainPageViewModel vm)
			vm.LoadCommand.Execute(null);
	}
}

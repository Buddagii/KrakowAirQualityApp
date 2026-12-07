using KrakowAirQualityApp.ViewModels;

namespace KrakowAirQualityApp;

public partial class MainPage : ContentPage
{
    private readonly AirQualityViewModel _viewModel;

    public MainPage(AirQualityViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.RefreshCommand.ExecuteAsync(null);
    }
}

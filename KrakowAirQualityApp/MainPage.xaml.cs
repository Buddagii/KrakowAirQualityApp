
using System.ComponentModel;
using Microsoft.Maui.ApplicationModel;
using KrakowAirQualityApp.Controls;
using KrakowAirQualityApp.ViewModels;

namespace KrakowAirQualityApp;

public partial class MainPage : ContentPage
{
    private readonly AirQualityViewModel _viewModel;
    private readonly AqiGaugeDrawable _gauge;

    public MainPage(AirQualityViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = _viewModel;

        _gauge = new AqiGaugeDrawable();
        AqiGauge.Drawable = _gauge;

        _viewModel.PropertyChanged += ViewModel_PropertyChanged;

        UpdateGauge();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await _viewModel.RefreshCommand.ExecuteAsync(null);
    }

    private void ViewModel_PropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(AirQualityViewModel.EuropeanAqi))
        {
            MainThread.BeginInvokeOnMainThread(UpdateGauge);
        }
    }

    private void UpdateGauge()
    {
        int? aqi = _viewModel.EuropeanAqi;

        _gauge.Aqi = aqi;
        AqiGauge.Invalidate();

        if (!aqi.HasValue)
        {
            FaceLabel.Text = "☁️";
            AqiStatusLabel.Text = "Waiting for data";
            AqiStatusLabel.TextColor = Color.FromArgb("#718C9A");
            AqiStatusBorder.BackgroundColor = Color.FromArgb("#EDF1F4");
            return;
        }

        if (aqi.Value <= 20)
        {
            FaceLabel.Text = "😊";
            AqiStatusLabel.Text = "Good air quality";
            AqiStatusLabel.TextColor = Color.FromArgb("#318D78");
            AqiStatusBorder.BackgroundColor = Color.FromArgb("#E7F5F1");
        }
        else if (aqi.Value <= 40)
        {
            FaceLabel.Text = "🙂";
            AqiStatusLabel.Text = "Fair air quality";
            AqiStatusLabel.TextColor = Color.FromArgb("#6C9744");
            AqiStatusBorder.BackgroundColor = Color.FromArgb("#F0F7DF");
        }
        else if (aqi.Value <= 60)
        {
            FaceLabel.Text = "😐";
            AqiStatusLabel.Text = "Moderate air quality";
            AqiStatusLabel.TextColor = Color.FromArgb("#B18A2A");
            AqiStatusBorder.BackgroundColor = Color.FromArgb("#FFF5D9");
        }
        else if (aqi.Value <= 80)
        {
            FaceLabel.Text = "😟";
            AqiStatusLabel.Text = "Poor air quality";
            AqiStatusLabel.TextColor = Color.FromArgb("#CA7D35");
            AqiStatusBorder.BackgroundColor = Color.FromArgb("#FFF0DF");
        }
        else if (aqi.Value <= 100)
        {
            FaceLabel.Text = "😷";
            AqiStatusLabel.Text = "Very poor air quality";
            AqiStatusLabel.TextColor = Color.FromArgb("#CC6262");
            AqiStatusBorder.BackgroundColor = Color.FromArgb("#FCE7E7");
        }
        else
        {
            FaceLabel.Text = "😷";
            AqiStatusLabel.Text = "Extremely poor air quality";
            AqiStatusLabel.TextColor = Color.FromArgb("#9662A0");
            AqiStatusBorder.BackgroundColor = Color.FromArgb("#F3E7F7");
        }
    }
}

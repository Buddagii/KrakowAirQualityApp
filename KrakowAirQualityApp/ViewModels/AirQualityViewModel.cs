
using System;
using System.Net.Http;
using System.Net.Sockets;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Networking;
using KrakowAirQualityApp.Services;

namespace KrakowAirQualityApp.ViewModels;

public partial class AirQualityViewModel : ObservableObject
{
    private readonly AirQualityService _service;
    private int _requestVersion;

    [ObservableProperty]
    private string _selectedCity = "Kraków";

    [ObservableProperty]
    private double? _pm10;

    [ObservableProperty]
    private double? _pm25;

    [ObservableProperty]
    private int? _europeanAqi;

    [ObservableProperty]
    private double? _uvIndex;

    [ObservableProperty]
    private string _statusMessage = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RefreshCommand))]
    private bool _isBusy;

    public AirQualityViewModel(AirQualityService service)
    {
        _service = service;
    }

    private bool CanRefresh() => !IsBusy;

    partial void OnSelectedCityChanged(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return;
        }

        _ = LoadAirQualityAsync();
    }

    [RelayCommand(CanExecute = nameof(CanRefresh))]
    private async Task Refresh()
    {
        await LoadAirQualityAsync();
    }

    private async Task LoadAirQualityAsync()
    {
        int requestVersion = ++_requestVersion;
        string city = SelectedCity;

        if (string.IsNullOrWhiteSpace(city))
        {
            return;
        }

        Pm10 = null;
        Pm25 = null;
        EuropeanAqi = null;
        UvIndex = null;

        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            IsBusy = false;
            StatusMessage = "No internet connection.";
            return;
        }

        IsBusy = true;
        StatusMessage = $"Loading data for {city}...";

        try
        {
            var data = await _service.GetAirQualityAsync(city);

            if (requestVersion != _requestVersion)
            {
                return;
            }

            if (data?.Current == null)
            {
                StatusMessage = "No air quality data available.";
                return;
            }

            Pm10 = data.Current.Pm10;
            Pm25 = data.Current.Pm25;
            EuropeanAqi = data.Current.EuropeanAqi;
            UvIndex = data.Current.UvIndex;

            StatusMessage = $"Data loaded for {city}.";
        }
        catch (HttpRequestException ex)
        {
            if (requestVersion == _requestVersion)
            {
                StatusMessage =
                    Connectivity.Current.NetworkAccess != NetworkAccess.Internet ||
                    ex.InnerException is SocketException
                        ? "No internet connection."
                        : "Cannot connect to the server.";
            }
        }
        catch (TaskCanceledException)
        {
            if (requestVersion == _requestVersion)
            {
                StatusMessage =
                    Connectivity.Current.NetworkAccess != NetworkAccess.Internet
                        ? "No internet connection."
                        : "Request timed out. Please try again.";
            }
        }
        catch (Exception)
        {
            if (requestVersion == _requestVersion)
            {
                StatusMessage = "An error occurred while loading data.";
            }
        }
        finally
        {
            if (requestVersion == _requestVersion)
            {
                IsBusy = false;
            }
        }
    }
}

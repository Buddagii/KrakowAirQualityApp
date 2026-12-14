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

    [RelayCommand(CanExecute = nameof(CanRefresh))]
    private async Task Refresh()
    {
        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            StatusMessage = "No internet connection.";
            return;
        }

        IsBusy = true;
        StatusMessage = "Loading air quality data...";

        try
        {
            var data = await _service.GetAirQualityAsync();

            if (data?.Current == null)
            {
                StatusMessage = "No air quality data available.";
                return;
            }

            Pm10 = data.Current.Pm10;
            Pm25 = data.Current.Pm25;
            EuropeanAqi = data.Current.EuropeanAqi;
            UvIndex = data.Current.UvIndex;

            StatusMessage = "Data loaded successfully.";
        }
        catch (HttpRequestException ex) when (ex.InnerException is SocketException)
        {
            StatusMessage = "No internet connection.";
        }
        catch (HttpRequestException)
        {
            StatusMessage = "Cannot connect to the server.";
        }
        catch (TaskCanceledException)
        {
            StatusMessage = Connectivity.Current.NetworkAccess != NetworkAccess.Internet
                ? "No internet connection."
                : "Request timed out. Please try again.";
        }
        catch (Exception)
        {
            StatusMessage = "An error occurred while loading data.";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
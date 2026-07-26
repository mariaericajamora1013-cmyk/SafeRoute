using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SafeRoute.Interfaces;
using SafeRoute.Models;

namespace SafeRoute.ViewModels;

public partial class DashboardViewModel : ObservableObject
{
    private readonly ILocationService locationService;
    private readonly IGeocodingService geocodingService;


    public DashboardViewModel(
        ILocationService locationService,
        IGeocodingService geocodingService)
    {
        this.locationService = locationService;
        this.geocodingService = geocodingService;
    }



    // Destination typed by user
    [ObservableProperty]
    private string destination = string.Empty;



    // Current GPS location
    [ObservableProperty]
    private LocationModel? currentLocation;



    // Route information
    [ObservableProperty]
    private RouteModel? route;



    // Weather information
    [ObservableProperty]
    private WeatherModel? weather;



    // Safety information
    [ObservableProperty]
    private SafetyModel? safety;



    // =========================
    // GET CURRENT LOCATION
    // =========================

    [RelayCommand]
    private async Task LoadLocation()
    {
        CurrentLocation =
            await locationService.GetCurrentLocationAsync();
    }



    // =========================
    // SEARCH DESTINATION
    // =========================

    [RelayCommand]
    private async Task SearchDestination()
    {
        if (string.IsNullOrWhiteSpace(Destination))
            return;



        // Convert text into a location
        var destinationLocation =
            await geocodingService.SearchLocationAsync(Destination);



        if (destinationLocation == null)
            return;



        // Temporary route calculation
        // Later we replace this with a real routing API

        Route = new RouteModel
        {
            StartLocation =
                CurrentLocation?.Address ?? "Unknown location",


            Destination =
                destinationLocation.Address,


            DistanceKm = 380,


            TravelHours = 8,


            TravelMinutes = 20,


            TrafficStatus = "Moderate Traffic"
        };



        // Temporary weather data
        Weather = new WeatherModel
        {
            Condition = "Sunny",
            Temperature = 31,
            Humidity = 70,
            WindSpeed = 12
        };



        // Temporary safety data
        Safety = new SafetyModel
        {
            Level = "Safe",
            Message =
                $"No danger detected going to {Destination}"
        };
    }
}
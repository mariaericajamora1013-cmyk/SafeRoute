using SafeRoute.Services;
using SafeRoute.ViewModels;

namespace SafeRoute.Views;

public partial class DashboardPage : ContentPage
{
    public DashboardPage()
    {
        InitializeComponent();

        BindingContext = new DashboardViewModel(
            new LocationService(),
            new GeocodingService());
    }


    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await ((DashboardViewModel)BindingContext)
            .LoadLocationCommand
            .ExecuteAsync(null);
    }
}
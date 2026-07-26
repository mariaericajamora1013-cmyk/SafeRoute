using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Devices.Sensors;
using SafeRoute.Interfaces;
using SafeRoute.Models;

namespace SafeRoute.Services;

public class LocationService : ILocationService
{
    public async Task<LocationModel> GetCurrentLocationAsync()
    {
        try
        {
            var permission =
                await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

            if (permission != PermissionStatus.Granted)
            {
                return new LocationModel
                {
                    Address = "Location permission denied"
                };
            }

            var location =
                await Geolocation.Default.GetLocationAsync(
                    new GeolocationRequest
                    {
                        DesiredAccuracy = GeolocationAccuracy.High,
                        Timeout = TimeSpan.FromSeconds(10)
                    });

            if (location == null)
            {
                return new LocationModel
                {
                    Address = "No location found"
                };
            }

            // Reverse Geocoding
            var placemarks = await Geocoding.Default.GetPlacemarksAsync(
                location.Latitude,
                location.Longitude);

            var place = placemarks?.FirstOrDefault();

            string address = "Unknown location";

            if (place != null)
            {
                address = string.Join(", ",
                    new[]
                    {
                        $"{place.SubThoroughfare} {place.Thoroughfare}".Trim(),
                        place.Locality,
                        place.AdminArea,
                        place.CountryName
                    }.Where(x => !string.IsNullOrWhiteSpace(x)));
            }

            return new LocationModel
            {
                Latitude = location.Latitude,
                Longitude = location.Longitude,
                Address = address
            };
        }
        catch (Exception ex)
        {
            return new LocationModel
            {
                Address = ex.Message
            };
        }
    }
}
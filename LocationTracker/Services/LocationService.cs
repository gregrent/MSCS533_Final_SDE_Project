using LocationTracker.Models;
using Microsoft.Maui.Devices.Sensors;

namespace LocationTracker.Services;

public class LocationService
{
    private readonly LocationDatabase _db;

    public LocationService(LocationDatabase db)
    {
        _db = db;
    }

    public async Task TrackLocationAsync()
    {
        try
        {
            var location = await Geolocation.GetLastKnownLocationAsync();

            if (location != null)
            {
                var entry = new LocationEntry
                {
                    Latitude = location.Latitude,
                    Longitude = location.Longitude,
                    Timestamp = DateTime.UtcNow
                };

                await _db.SaveLocationAsync(entry);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Location error: {ex.Message}");
        }
    }
}

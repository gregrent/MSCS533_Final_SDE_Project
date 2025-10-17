using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;
using LocationTracker.Services;
using Microsoft.Maui.Graphics;
using LocationTracker.Models;

namespace LocationTracker.Views;

public partial class HeatMapPage : ContentPage
{
    private readonly LocationDatabase _db;

    public HeatMapPage(LocationDatabase db)
    {
        InitializeComponent();
        _db = db;

        Loaded += async (_, _) => await LoadHeatMapAsync();
    }

    private async Task LoadHeatMapAsync()
    {
        var locations = await _db.GetLocationsAsync();

        foreach (var loc in locations)
        {
            var circle = new Circle
            {
                Center = new Location(loc.Latitude, loc.Longitude),
                Radius = new Distance(50),
                StrokeColor = Colors.Red,
                StrokeWidth = 1,
                FillColor = new Color(1f, 0f, 0f, 0.3f) // Red with transparency
            };

            MapView.MapElements.Add(circle);
        }

        if (locations.Count > 0)
        {
            var last = locations.Last();
            MapView.MoveToRegion(MapSpan.FromCenterAndRadius(new Location(last.Latitude, last.Longitude), Distance.FromKilometers(1)));
        }
    }
}

using LocationTracker.Services;
using LocationTracker.Views;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .UseMauiMaps();

        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "locations.db");

        builder.Services.AddSingleton(new LocationDatabase(dbPath));
        builder.Services.AddSingleton<LocationService>();
        builder.Services.AddSingleton<HeatMapPage>();

        return builder.Build();
    }
}

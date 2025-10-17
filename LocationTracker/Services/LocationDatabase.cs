using SQLite;
using LocationTracker.Models;

namespace LocationTracker.Services;

public class LocationDatabase
{
    private readonly SQLiteAsyncConnection _database;

    public LocationDatabase(string dbPath)
    {
        _database = new SQLiteAsyncConnection(dbPath);
        _database.CreateTableAsync<LocationEntry>().Wait();
    }

    public Task<int> SaveLocationAsync(LocationEntry entry)
    {
        return _database.InsertAsync(entry);
    }

    public Task<List<LocationEntry>> GetLocationsAsync()
    {
        return _database.Table<LocationEntry>().ToListAsync();
    }
}

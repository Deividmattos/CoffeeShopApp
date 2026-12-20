
using SQLite;
using CoffeeShopApp.Models;

namespace CoffeeShopApp.Data;

public class AppDatabase
{
    private readonly SQLiteAsyncConnection _database;

    public AppDatabase()
    {
        string databasePath = Path.Combine(
            FileSystem.AppDataDirectory,
            "CoffeeShopApp.db3");

        _database = new SQLiteAsyncConnection(databasePath);
    }

    public async Task InitializeAsync()
    {
        await _database.CreateTableAsync<User>();
    }

    public async Task<int> AddUserAsync(User user)
    {
        await InitializeAsync();

        return await _database.InsertAsync(user);
    }

    public async Task<User?> GetUserByEmailAsync(string email)
    {
        await InitializeAsync();

        return await _database.Table<User>()
            .Where(user => user.Email == email)
            .FirstOrDefaultAsync();
    }
}

using SQLite;
using StockVal.Models;
namespace StockVal.Data;

public static class Database
{
    public const decimal MonthlyAmount = 500m;   // change this for your group
    static SQLiteAsyncConnection? db;

    // Opens the database file (and creates the tables the first time)
    public static async Task<SQLiteAsyncConnection> Open()
    {
        if (db != null) return db;
        string path = Path.Combine(FileSystem.AppDataDirectory, "stokvel.db3");
        var connection = new SQLiteAsyncConnection(path);
        await connection.CreateTableAsync<Member>();
        await connection.CreateTableAsync<Contribution>();
        await connection.CreateTableAsync<Payout>();
        db = connection;
        return db;
    }

    public static async Task<List<Member>> Members()
    {
        var connection = await Open();

        var members = await connection
            .Table<Member>()
            .OrderBy(m => m.Turn)
            .ToListAsync();

        return members;
    }
    public static async Task<List<Contribution>> Contributions()
    {
        var connection = await Open();

        var contributions = await connection
            .Table<Contribution>()
            .ToListAsync();

        return contributions;
    }

    public static async Task<List<Payout>> Payouts()
    {
        var connection = await Open();

        var payouts = await connection
            .Table<Payout>()
            .ToListAsync();

        return payouts;
    }

    // Once money has moved, the member list and order are locked
    public static async Task<bool> CycleStarted() => (await Contributions()).Count > 0;
}


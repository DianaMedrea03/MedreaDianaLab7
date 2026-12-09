using SQLite;
using MedreaDianaLab7.Models;

namespace MedreaDianaLab7.Data;

public class ShoppingListDatabase
{
    private SQLiteAsyncConnection? database;

    private async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        if (database is not null)
            return database;

        var db = new SQLiteAsyncConnection(Constants.DatabasePath, Constants.Flags);
        await db.CreateTableAsync<ShopList>();
        database = db;
        return db;
    }
    public async Task<List<ShopList>> SearchShopListsAsync(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return await GetShopListsAsync();

        var db = await GetConnectionAsync();

        return await db.Table<ShopList>()
                       .Where(s => s.Description.Contains(text))
                       .OrderByDescending(s => s.Date)
                       .ToListAsync();
    }

    public async Task<List<ShopList>> GetShopListsAsync()
    {
        var db = await GetConnectionAsync();
        return await db.Table<ShopList>()
                       .OrderByDescending(s => s.Date)
                       .ToListAsync();
    }

    public async Task<ShopList?> GetShopListAsync(int id)
    {
        var db = await GetConnectionAsync();
        return await db.Table<ShopList>()
                       .Where(s => s.ID == id)
                       .FirstOrDefaultAsync();
    }

    public async Task<int> SaveShopListAsync(ShopList slist)
    {
        var db = await GetConnectionAsync();
        return slist.ID != 0
            ? await db.UpdateAsync(slist)
            : await db.InsertAsync(slist);
    }

    public async Task<int> DeleteShopListAsync(ShopList slist)
    {
        var db = await GetConnectionAsync();
        return await db.DeleteAsync(slist);
    }
}
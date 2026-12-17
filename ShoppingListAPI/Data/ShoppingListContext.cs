using Microsoft.EntityFrameworkCore;
namespace ShoppingListAPI.Data;

public class ShoppingListContext(DbContextOptions<ShoppingListContext> options) : DbContext(options)
{
    public DbSet<ShoppingListAPI.Models.ShopList> ShopList { get; set; } = default!;
}

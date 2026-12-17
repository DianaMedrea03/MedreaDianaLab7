using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShoppingListAPI.Data;
using ShoppingListAPI.Models;

namespace ShoppingListAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ShopListsController : ControllerBase
{
    private readonly ShoppingListContext _context;

    public ShopListsController(ShoppingListContext context)
    {
        _context = context;
    }

    // GET - afișarea listelor
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ShopList>>> GetShopLists()
    {
        return await _context.ShopList.ToListAsync();
    }

    // Sarcina 1 - Căutarea listelor pe server
    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<ShopList>>> SearchShopLists(string text)
    {
        return await _context.ShopList
            .Where(s => s.Description.Contains(text))
            .ToListAsync();
    }

    // GET - afișarea unei liste după ID
    [HttpGet("{id}")]
    public async Task<ActionResult<ShopList>> GetShopList(int id)
    {
        var shoplist = await _context.ShopList.FindAsync(id);

        if (shoplist == null)
        {
            return NotFound();
        }

        return shoplist;
    }

    // PUT - modificarea unei liste
    [HttpPut("{id}")]
    public async Task<IActionResult> PutShopList(int? id, ShopList shoplist)
    {
        if (id != shoplist.ID)
        {
            return BadRequest();
        }

        // Sarcina 2 - verificarea descrierilor unice
        if (await _context.ShopList.AnyAsync(s =>
            s.Description == shoplist.Description &&
            s.ID != shoplist.ID))
        {
            return Conflict("Există deja o listă cu această descriere.");
        }

        _context.Entry(shoplist).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ShopListExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST - adăugarea unei liste
    [HttpPost]
    public async Task<ActionResult<ShopList>> PostShopList(ShopList shoplist)
    {
        // Sarcina 2 - verificarea descrierilor unice
        if (await _context.ShopList.AnyAsync(s =>
            s.Description == shoplist.Description))
        {
            return Conflict("Există deja o listă cu această descriere.");
        }

        _context.ShopList.Add(shoplist);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetShopList",
            new { id = shoplist.ID }, shoplist);
    }

    // DELETE - ștergerea unei liste
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteShopLgsist(int? id)
    {
        var shoplist = await _context.ShopList.FindAsync(id);

        if (shoplist == null)
        {
            return NotFound();
        }

        _context.ShopList.Remove(shoplist);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool ShopListExists(int? id)
    {
        return _context.ShopList.Any(e => e.ID == id);
    }
}
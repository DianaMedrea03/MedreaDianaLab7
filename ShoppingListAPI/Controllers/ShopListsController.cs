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

    // GET: api/ShopList
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ShopList>>> GetShopLists()
    {
        return await _context.ShopList.ToListAsync();
    }

    // GET: api/ShopList/5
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

    // PUT: api/ShopList/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutShopList(int? id, ShopList shoplist)
    {
        if (id != shoplist.ID)
        {
            return BadRequest();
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

    // POST: api/ShopList
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<ShopList>> PostShopList(ShopList shoplist)
    {
        _context.ShopList.Add(shoplist);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetShopList", new { id = shoplist.ID }, shoplist);
    }

    // DELETE: api/ShopList/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteShopList(int? id)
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

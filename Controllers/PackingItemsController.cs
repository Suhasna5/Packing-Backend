using Microsoft.AspNetCore.Mvc;

namespace packing_checklist_backend.Controllers;

[ApiController]
[Route("api/packing")]
public class PackingItemsController : ControllerBase
{
    private static readonly object Sync = new();

    private static List<PackingItem> _items = new()
    {
        new PackingItem(1, "Passport", 1, false),
        new PackingItem(2, "Socks", 5, false),
        new PackingItem(3, "Toothbrush", 1, false),
        new PackingItem(4, "Hoodie", 1, true)
    };

    [HttpGet]
    public ActionResult<IEnumerable<PackingItem>> GetAll()
    {
        lock (Sync)
        {
            return Ok(_items);
        }
    }

    [HttpPut("{id:int}/toggle")]
    public ActionResult<PackingItem> Toggle(int id, [FromBody] ToggleRequest request)
    {
        lock (Sync)
        {
            var index = _items.FindIndex(x => x.Id == id);
            if (index < 0) return NotFound();

            var updated = _items[index] with { IsPacked = request.IsPacked };
            _items[index] = updated;
            return Ok(updated);
        }
    }

    [HttpPut("bulk")]
    public ActionResult<IEnumerable<PackingItem>> SetAll([FromBody] BulkToggleRequest request)
    {
        lock (Sync)
        {
            _items = _items
                .Select(x => x with { IsPacked = request.IsPacked })
                .ToList();

            return Ok(_items);
        }
    }
}

public record PackingItem(int Id, string ItemName, int Quantity, bool IsPacked);

public record ToggleRequest(bool IsPacked);

public record BulkToggleRequest(bool IsPacked);

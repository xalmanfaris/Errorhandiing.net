using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ItemsController : ControllerBase
{
    private static List<Item> items = new List<Item>
    {
        new Item { Id = 1, Title = "Book", Description = "C# Book" },
        new Item { Id = 2, Title = "Pen", Description = "Blue Pen" }
    };

    [HttpGet]
    public IActionResult GetAllItems()
    {
        try
        {
            return Ok(items); // 200
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    [HttpGet("{id}")]
    public IActionResult GetItemById(int id)
    {
        try
        {
            var item = items.FirstOrDefault(i => i.Id == id);

            if (item == null)
                return NotFound(); 

            return Ok(item); 
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    [HttpPost]
    public IActionResult AddItem(Item item)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState); // 400

            item.Id = items.Max(i => i.Id) + 1;
            items.Add(item);

            return CreatedAtAction(nameof(GetItemById),
                new { id = item.Id }, item); // 201
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    [HttpPut("{id}")]
    public IActionResult UpdateItem(int id, Item updatedItem)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState); // 400

            var item = items.FirstOrDefault(i => i.Id == id);
            if (item == null)
                return NotFound(); // 404

            item.Title = updatedItem.Title;
            item.Description = updatedItem.Description;

            return NoContent(); // 204
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}

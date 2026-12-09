using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Vista.Api.Data;
namespace Vista.Api.Controllers;
[ApiController]
[Route("api/[controller]")]
public class TrainerCategoriesController : ControllerBase
{
    private readonly TrainersDbContext _context;
    public TrainerCategoriesController(TrainersDbContext context)
    {
        _context = context;
    }
    [HttpGet]
    public async Task<IActionResult> GetLinks()
    {
        var links = await _context.TrainerCategories.AsNoTracking()
            .Select(x => new { x.TrainerId, x.CategoryCode }).ToListAsync();
        return Ok(links);
    }
    [HttpGet("{trainerId:int}/{categoryCode}")]
    public async Task<IActionResult> GetLink(int trainerId, string categoryCode)
    {
        var link = await _context.TrainerCategories
            .FindAsync(trainerId, categoryCode);
        if (link is null) return NotFound();
        return Ok(new { link.TrainerId, link.CategoryCode });
    }
    [HttpPost]
    public async Task<IActionResult> PostLink(TrainerCategory request)
    {
        if (!await _context.Trainers.AnyAsync(t => t.TrainerId == request.TrainerId)
            || !await _context.Categories.AnyAsync(c => c.CategoryCode == request.CategoryCode))
            return BadRequest("Unknown trainer or category.");
        if (await _context.TrainerCategories
            .AnyAsync(x => x.TrainerId == request.TrainerId
                && x.CategoryCode == request.CategoryCode))
            return Conflict("This category is already assigned.");
        var link = new TrainerCategory
        {
            TrainerId = request.TrainerId,
            CategoryCode = request.CategoryCode
        };
        _context.TrainerCategories.Add(link);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetLink),
            new { trainerId = link.TrainerId, categoryCode = link.CategoryCode },
            new { link.TrainerId, link.CategoryCode });
    }
    [HttpDelete("{trainerId:int}/{categoryCode}")]
    public async Task<IActionResult> DeleteLink(int trainerId, string categoryCode)
    {
        var link = await _context.TrainerCategories
            .FindAsync(trainerId, categoryCode);
        if (link is null) return NotFound();
        _context.TrainerCategories.Remove(link);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}

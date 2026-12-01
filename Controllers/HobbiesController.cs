using FinalProject.Data;
using FinalProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HobbiesController(AppDbContext context) : ControllerBase
{
    [HttpGet("{id?}")]
    public async Task<ActionResult<IEnumerable<Hobby>>> Get(int? id)
    {
        if (id is null or 0)
        {
            return await context.Hobbies
                .AsNoTracking()
                .OrderBy(item => item.Id)
                .Take(5)
                .ToListAsync();
        }

        var hobby = await context.Hobbies
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id.Value);

        return hobby is null ? NotFound() : Ok(hobby);
    }

    [HttpPost]
    public async Task<ActionResult<Hobby>> Create(Hobby hobby)
    {
        context.Hobbies.Add(hobby);
        await context.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { id = hobby.Id }, hobby);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Hobby hobby)
    {
        if (id != hobby.Id)
        {
            return BadRequest();
        }

        if (!await context.Hobbies.AnyAsync(item => item.Id == id))
        {
            return NotFound();
        }

        context.Entry(hobby).State = EntityState.Modified;
        await context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var hobby = await context.Hobbies.FindAsync(id);
        if (hobby is null)
        {
            return NotFound();
        }

        context.Hobbies.Remove(hobby);
        await context.SaveChangesAsync();

        return NoContent();
    }
}

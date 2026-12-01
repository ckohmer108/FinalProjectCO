using FinalProject.Data;
using FinalProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentProfilesController(AppDbContext context) : ControllerBase
{
    [HttpGet("{id?}")]
    public async Task<ActionResult<IEnumerable<StudentProfile>>> Get(int? id)
    {
        if (id is null or 0)
        {
            return await context.StudentProfiles
                .AsNoTracking()
                .OrderBy(student => student.Id)
                .Take(5)
                .ToListAsync();
        }

        var profile = await context.StudentProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(student => student.Id == id.Value);

        return profile is null ? NotFound() : Ok(profile);
    }

    [HttpPost]
    public async Task<ActionResult<StudentProfile>> Create(StudentProfile profile)
    {
        context.StudentProfiles.Add(profile);
        await context.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { id = profile.Id }, profile);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, StudentProfile profile)
    {
        if (id != profile.Id)
        {
            return BadRequest();
        }

        if (!await context.StudentProfiles.AnyAsync(student => student.Id == id))
        {
            return NotFound();
        }

        context.Entry(profile).State = EntityState.Modified;
        await context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var profile = await context.StudentProfiles.FindAsync(id);
        if (profile is null)
        {
            return NotFound();
        }

        context.StudentProfiles.Remove(profile);
        await context.SaveChangesAsync();

        return NoContent();
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartFoodStreet.Api.Data;
using SmartFoodStreet.Api.Models;

namespace SmartFoodStreet.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PoisController : ControllerBase
{
    private readonly AppDbContext _context;

    public PoisController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Poi>>> GetPois()
    {
        return await _context.Pois.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Poi>> GetPoi(int id)
    {
        var poi = await _context.Pois.FindAsync(id);

        if (poi == null)
            return NotFound();

        return poi;
    }

    [HttpPost]
    public async Task<ActionResult<Poi>> PostPoi(Poi poi)
    {
        _context.Pois.Add(poi);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetPoi), new { id = poi.Id }, poi);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutPoi(int id, Poi poi)
    {
        if (id != poi.Id)
            return BadRequest();

        _context.Entry(poi).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePoi(int id)
    {
        var poi = await _context.Pois.FindAsync(id);
        if (poi == null)
            return NotFound();

        _context.Pois.Remove(poi);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
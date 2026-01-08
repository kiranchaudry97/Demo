using Microsoft.AspNetCore.Mvc;
using Demo.Web.Data;
using Demo.Models;
using Microsoft.EntityFrameworkCore;

namespace Demo.Web.Controllers;

// BooksController biedt basis CRUD voor boeken.
// Korte uitleg (NL):
// - Levert endpoints om boeken te bevragen en bij te werken.
// - In productie: bescherm create/update/delete met autorisatie (admin).
[ApiController]
[Route("api/boeken")]
public class BooksController : ControllerBase
{
    private readonly AppDbContext _db;

    public BooksController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var boeken = await _db.Boeken.OrderBy(b => b.Titel).ToListAsync();
        return Ok(boeken);
    }

    // Create, Update, Delete endpoints hieronder zijn admin-only in productie.

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var boek = await _db.Boeken.FindAsync(id);
        if (boek == null) return NotFound();
        return Ok(boek);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Boek boek)
    {
        if (boek == null) return BadRequest();
        // Server generates the Id to ensure consistency (ignore client-supplied Id)
        boek.Id = Guid.NewGuid();
        _db.Boeken.Add(boek);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = boek.Id }, boek);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] Boek boek)
    {
        if (boek == null || id != boek.Id) return BadRequest();
        var existing = await _db.Boeken.FindAsync(id);
        if (existing == null) return NotFound();
        existing.Titel = boek.Titel;
        existing.Prijs = boek.Prijs;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var existing = await _db.Boeken.FindAsync(id);
        if (existing == null) return NotFound();
        _db.Boeken.Remove(existing);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // Toelichting (NL): deze endpoints zijn basis CRUD voor boeken.
    // In productie: zorg dat alleen geautoriseerde admin-accounts deze kunnen aanroepen.
}

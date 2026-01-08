using Microsoft.AspNetCore.Mvc;
using Demo.Web.Data;
using Demo.Models;
using Microsoft.EntityFrameworkCore;

namespace Demo.Web.Controllers;

// CustomersController biedt basis CRUD voor klanten.
// Korte uitleg (NL):
// - Endpoints voor het ophalen, aanmaken, bijwerken en verwijderen van klanten.
// - In productie: beperk toegang en valideer velden (bijv. unieke e-mail).
[ApiController]
[Route("api/klanten")]
public class CustomersController : ControllerBase
{
    private readonly AppDbContext _db;

    public CustomersController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var klanten = await _db.Klanten.OrderBy(k => k.Naam).ToListAsync();
        return Ok(klanten);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var klant = await _db.Klanten.FindAsync(id);
        if (klant == null) return NotFound();
        return Ok(klant);
    }

    // De create/update/delete endpoints worden gebruikt door admin UI.

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Klant klant)
    {
        if (klant == null) return BadRequest();
        // Server generates the Id to ensure consistency (ignore client-supplied Id)
        klant.Id = Guid.NewGuid();
        _db.Klanten.Add(klant);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = klant.Id }, klant);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] Klant klant)
    {
        if (klant == null || id != klant.Id) return BadRequest();
        var existing = await _db.Klanten.FindAsync(id);
        if (existing == null) return NotFound();
        existing.Naam = klant.Naam;
        existing.Email = klant.Email;
        existing.Adres = klant.Adres;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var existing = await _db.Klanten.FindAsync(id);
        if (existing == null) return NotFound();
        _db.Klanten.Remove(existing);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // Toelichting (NL): basis CRUD voor klanten. In productie: beperk toegang via rollen en validatie (bijv. unieke email).
}

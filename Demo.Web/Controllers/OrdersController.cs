using Microsoft.AspNetCore.Mvc;

using Demo.Models;
using Demo.Web.Services;
using Demo.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace Demo.Web.Controllers;

// OrdersController behandelt het plaatsen van orders door de verkoper (admin).
// Korte uitleg (NL):
// - Valideert de inkomende OrderCreateDto
// - Laadt bestaande Klant en Boek uit de database (geen aanmaak/aanpassing van klant/boek door deze flow)
// - Slaat de order op en start de verwerking (RabbitMQ + SAP)
[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly OrderOrchestrator _orchestrator;
    private readonly ApiKeyService _apiKeys;
    private readonly ValidationService _validation;
    private readonly AppDbContext _db;

    public OrdersController(OrderOrchestrator orchestrator, ApiKeyService apiKeys, ValidationService validation, AppDbContext db)
    {
        _orchestrator = orchestrator;
        _apiKeys = apiKeys;
        _validation = validation;
        _db = db;
    }

    [HttpPost]
    public async Task<IActionResult> PlaatsOrder(
        [FromHeader(Name = "X-API-KEY")] string apiKey,
        [FromBody] OrderCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(apiKey) || !_apiKeys.IsGeldig(apiKey))
            return Unauthorized(new { message = "Ongeldige API key" });
        // validate dto
        if (dto == null)
            return BadRequest(new { message = "Invalid payload" });

        if (dto.Aantal <= 0)
            return BadRequest(new { message = "Aantal moet groter zijn dan 0" });

        // load klant and boek from DB
        var klant = await _db.Klanten.FirstOrDefaultAsync(k => k.Id == dto.KlantId);
        if (klant == null)
            return BadRequest(new { message = "Klant niet gevonden" });

        var boek = await _db.Boeken.FirstOrDefaultAsync(b => b.Id == dto.BoekId);
        if (boek == null)
            return BadRequest(new { message = "Boek niet gevonden" });

        var order = new Order
        {
            Id = Guid.NewGuid(),
            AangemaaktOp = DateTime.UtcNow,
            Aantal = dto.Aantal,
            Boek = boek,
            Klant = klant,
            BoekId = boek.Id,
            KlantId = klant.Id,
            TotaalPrijs = boek.Prijs * dto.Aantal
        };

        // persist order
        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        // validate domain order if needed
        try
        {
            _validation.Valideer(order);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }

        var result = await _orchestrator.VerwerkOrder(order);
        return Ok(result);
    }
}

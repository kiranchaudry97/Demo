using Microsoft.AspNetCore.Mvc;
using Demo.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Web.Controllers;

using Microsoft.AspNetCore.Authorization;

// Beheer endpoints voor fallback opslag (alleen admin).
// Korte uitleg (NL):
// - Laat admin toe om opgeslagen fallback orders, idocs en SAP-statussen te inspecteren.
[ApiController]
[Route("api/fallback")]
[Authorize(Policy = "AdminPolicy")]
public class FallbackController : ControllerBase
{
    private readonly SqliteFallbackQueueService _fallback;

    public FallbackController(SqliteFallbackQueueService fallback)
    {
        _fallback = fallback;
    }

    [HttpGet("orders")]
    public IActionResult GetOrders()
    {
        var list = _fallback.GetPendingOrders();
        return Ok(list);
    }

    [HttpGet("orders/{id}")]
    public IActionResult GetOrder(string id)
    {
        if (_fallback.TryGetOrderPayload(id, out var json))
            return Ok(new { messageId = id, payload = json });
        return NotFound();
    }

    [HttpGet("idocs/{belnr}")]
    public IActionResult GetIdoc(string belnr)
    {
        if (_fallback.TryGetIdoc(belnr, out var xml))
            return Ok(new { belnr = belnr, xml = xml });
        return NotFound();
    }

    [HttpGet("sap/{belnr}")]
    public IActionResult GetSapStatus(string belnr)
    {
        if (_fallback.TryGetSapStatus(belnr, out var status))
            return Ok(new { belnr = belnr, status = status });
        return NotFound();
    }
}

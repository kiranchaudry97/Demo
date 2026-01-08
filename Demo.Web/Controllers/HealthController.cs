// HealthController biedt een eenvoudige health endpoint voor de service.
// Korte uitleg (NL):
// - Controleert afhankelijkheden (RabbitMQ connectie, fallback backlog) om snel inzicht te geven in de service status.
// - Kan worden gebruikt door monitoring/ops.
using Microsoft.AspNetCore.Mvc;
using Demo.Web.Services;
using Microsoft.AspNetCore.Authorization;

namespace Demo.Web.Controllers;

[ApiController]
[Route("health")]
public class HealthController : ControllerBase
{
    private readonly RabbitMqConnectionHolder _holder;
    private readonly SqliteFallbackQueueService _fallback;

    public HealthController(RabbitMqConnectionHolder holder, SqliteFallbackQueueService fallback)
    {
        _holder = holder;
        _fallback = fallback;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Get()
    {
        var rabbitOk = false;
        try
        {
            var conn = _holder.GetConnection();
            rabbitOk = conn != null;
        }
        catch { }

        var pending = _fallback.GetPendingOrders().Count;

        return Ok(new { rabbit = rabbitOk ? "ok" : "down", pendingFallback = pending });
    }
}

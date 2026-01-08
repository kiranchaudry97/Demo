// OrderOrchestrator coördineert de verwerking van orders.
// Korte uitleg (NL):
// - Verwerkt een order door deze te publiceren naar RabbitMQ en tegelijk een iDoc naar SAP te sturen.
// - Voert beide acties parallel uit en verzamelt resultaten in een `OrderResponse`.
// - Gebruik deze service om hogere-level orkestratie logica te scheiden van controllers.
using System.Threading.Tasks;
using Demo.Models;

namespace Demo.Web.Services;

public class OrderOrchestrator
{
    private readonly RabbitMqProducer _rabbit;
    private readonly SapIdocService _sap;

    public OrderOrchestrator(RabbitMqProducer rabbit, SapIdocService sap)
    {
        _rabbit = rabbit;
        _sap = sap;
    }

    public async Task<OrderResponse> VerwerkOrder(Order order)
    {
        // Orkestratie: publiceer naar RabbitMQ en stuur iDoc naar SAP (parallel)
        var rabbitTask = _rabbit.Publiceer(order);
        var sapTask = _sap.StuurNaarSap(order);

        await Task.WhenAll(rabbitTask, sapTask);

        return new OrderResponse
        {
            SalesforceOrderId = rabbitTask.Result,
            SapStatus = sapTask.Result,
            Bericht = "Order verwerkt"
        };
    }
}

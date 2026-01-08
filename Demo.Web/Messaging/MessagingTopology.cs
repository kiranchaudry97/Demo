using System;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Demo.Web.Messaging;

// Centralized topology initialization for RabbitMQ (exchanges, queues, bindings, DLX).
// Declares durable exchanges/queues and bindings idempotently at startup.
public class MessagingTopology
{
    private readonly Demo.Web.Services.RabbitMqConnectionHolder _holder;
    private readonly IConfiguration _configuration;
    private readonly ILogger<MessagingTopology> _logger;

    public MessagingTopology(Demo.Web.Services.RabbitMqConnectionHolder holder, IConfiguration configuration, ILogger<MessagingTopology> logger)
    {
        _holder = holder;
        _configuration = configuration;
        _logger = logger;
    }

    public void Initialize()
    {
        try
        {
            dynamic? conn = _holder.GetConnection();
            if (conn == null)
            {
                _logger.LogWarning("MessagingTopology: no RabbitMQ connection available, skipping topology initialization.");
                return;
            }

            using dynamic channel = conn.CreateModel();

            // Read optional names from configuration
            var section = _configuration.GetSection("RabbitMQ:Topology");
            var exchange = section["Exchange"] ?? "orders.exchange";
            var dlx = section["DeadLetterExchange"] ?? "orders.dlx";
            var deadQueue = section["DeadLetterQueue"] ?? "orders.dead";
            var salesforceQueue = section["SalesforceQueue"] ?? "salesforce_orders";
            var sapQueue = section["SapQueue"] ?? "sap_idoc_requests";
            var salesforceRouting = section["SalesforceRoutingKey"] ?? "orders.salesforce";
            var sapRouting = section["SapRoutingKey"] ?? "orders.sap";

            // Declare exchanges
            channel.ExchangeDeclare((string)exchange, "topic", true, false, null);
            channel.ExchangeDeclare((string)dlx, "fanout", true, false, null);

            // Declare dead-letter queue and bind to DLX
            channel.QueueDeclare((string)deadQueue, true, false, false, null);
            channel.QueueBind((string)deadQueue, (string)dlx, "", null);

            // Common queue arguments: use DLX so failed messages are routed to dead queue
            var args = new Dictionary<string, object?>
            {
                { "x-dead-letter-exchange", dlx }
            };

            // Declare queues and bind to main exchange
            channel.QueueDeclare((string)salesforceQueue, true, false, false, args);
            channel.QueueBind((string)salesforceQueue, (string)exchange, (string)salesforceRouting, null);

            channel.QueueDeclare((string)sapQueue, true, false, false, args);
            channel.QueueBind((string)sapQueue, (string)exchange, (string)sapRouting, null);

            _logger.LogInformation("Messaging topology initialized: exchange={Exchange}, queues=[{Sf},{Sap}], dlx={Dlx}", exchange, salesforceQueue, sapQueue, dlx);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to initialize messaging topology");
        }
    }
}
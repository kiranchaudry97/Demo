// RabbitMqProducer publiceert berichten naar RabbitMQ.
// Korte uitleg (NL):
// - Serialiseert orders naar JSON en plaatst ze op een queue.
// - Gebruikt een retry policy (Polly) en valt terug naar fallback storage bij falen.
using System;
using System.Text.Json;
using System.IO;
using System.Threading.Tasks;
using Demo.Models;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Polly;
using System;
using System.IO;

namespace Demo.Web.Services;

public class RabbitMqProducer
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<RabbitMqProducer> _logger;
    private readonly RabbitMqConnectionHolder _holder;
    private readonly SqliteFallbackQueueService _fallback;

    public RabbitMqProducer(IConfiguration configuration, ILogger<RabbitMqProducer> logger, RabbitMqConnectionHolder holder, SqliteFallbackQueueService fallback)
    {
        _configuration = configuration;
        _logger = logger;
        _holder = holder;
        _fallback = fallback;
    }

    public async Task<string> Publiceer(Order order)
    {
        var json = JsonSerializer.Serialize(order, new JsonSerializerOptions { WriteIndented = false });
        var messageId = Guid.NewGuid().ToString();

        var policy = Policy.Handle<Exception>().WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)), (ex, ts) =>
        {
            _logger.LogWarning(ex, "Retry due to exception: waiting {Delay}", ts);
        });

        try
        {
            await policy.ExecuteAsync(async () =>
            {
                var section = _configuration.GetSection("RabbitMQ");
                var queue = section["Queue"] ?? "salesforce_orders";

                dynamic? connection = _holder.GetConnection();
                if (connection == null)
                    throw new InvalidOperationException("No RabbitMQ connection available");

                using dynamic channel = connection.CreateModel();
                channel.QueueDeclare((string)queue, true, false, false, null);

                byte[] body = Encoding.UTF8.GetBytes(json);
                dynamic props = channel.CreateBasicProperties();
                props.Persistent = true;
                props.MessageId = messageId;

                channel.BasicPublish(string.Empty, (string)queue, props, body);
            });

            _logger.LogInformation("Published message to RabbitMQ (MessageId={MessageId})", messageId);
            return messageId;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Publishing failed after retries, falling back to file");
            try
            {
                _fallback.EnqueueOrder(messageId, json);
                return messageId;
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}

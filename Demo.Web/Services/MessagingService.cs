using System;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;

namespace Demo.Web.Services;

// MessagingService is een kleine wrapper om berichten naar RabbitMQ te publiceren.
// Korte uitleg (NL):
// - Publiceert JSON-berichten naar een opgegeven queue.
// - Bij falen valt terug naar de sqlite fallback opslag.
public class MessagingService
{
    private readonly RabbitMqConnectionHolder _holder;
    private readonly SqliteFallbackQueueService _fallback;
    private readonly ILogger<MessagingService> _logger;
    private readonly IConfiguration _configuration;

    public MessagingService(RabbitMqConnectionHolder holder, SqliteFallbackQueueService fallback, ILogger<MessagingService> logger, IConfiguration configuration)
    {
        _holder = holder;
        _fallback = fallback;
        _logger = logger;
        _configuration = configuration;
    }

    public async Task<string> PublishAsync<T>(string queue, T payload)
    {
        var json = JsonSerializer.Serialize(payload);
        var messageId = Guid.NewGuid().ToString();

        try
        {
            dynamic? conn = _holder.GetConnection();
            if (conn == null)
            {
                _logger.LogWarning("No RabbitMQ connection - falling back");
                _fallback.EnqueueOrder(messageId, json);
                return messageId;
            }

            using dynamic channel = conn.CreateModel();
            channel.QueueDeclare((string)queue, true, false, false, null);

            byte[] body = Encoding.UTF8.GetBytes(json);
            dynamic props = channel.CreateBasicProperties();
            props.Persistent = true;
            props.MessageId = messageId;

            channel.BasicPublish(string.Empty, (string)queue, props, body);

            _logger.LogInformation("Published message to queue {Queue} (MessageId={MessageId})", queue, messageId);
            await Task.CompletedTask;
            return messageId;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Publishing failed, falling back to sqlite");
            try
            {
                _fallback.EnqueueOrder(messageId, json);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Fallback enqueue also failed");
            }
            return messageId;
        }
    }
}

// Dit bestand beheert (dynamische) RabbitMQ-verbindingen voor de webservice.
// Korte uitleg (NL):
// - Probeert bij runtime de RabbitMQ.Client assembly te laden en een Connection te maken.
// - Houdt een singleton-achtige verbinding bij en zorgt voor thread-safety.
// - Gebruikt dynamic om compile-time afhankelijkheden te vermijden in de demo-omgeving.
using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Demo.Web.Services;

public class RabbitMqConnectionHolder : IDisposable
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<RabbitMqConnectionHolder> _logger;
    private dynamic? _connection;
    private readonly object _sync = new object();

    public RabbitMqConnectionHolder(IConfiguration configuration, ILogger<RabbitMqConnectionHolder> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public dynamic? GetConnection()
    {
        try
        {
            if (_connection != null)
            {
                try { if (_connection.IsOpen) return _connection; } catch { }
            }

            lock (_sync)
            {
                if (_connection != null)
                {
                    try { if (_connection.IsOpen) return _connection; } catch { }
                }

                try
                {
                    var section = _configuration.GetSection("RabbitMQ");
                    var host = section["Host"] ?? "localhost";
                    var port = int.TryParse(section["Port"], out var p) ? p : 5672;
                    var user = section["User"] ?? "guest";
                    var pass = section["Password"] ?? "guest";

                    var factoryType = Type.GetType("RabbitMQ.Client.ConnectionFactory, RabbitMQ.Client");
                    if (factoryType == null)
                    {
                        _logger.LogWarning("RabbitMQ.Client assembly not found");
                        return null;
                    }

                    dynamic factory = Activator.CreateInstance(factoryType);
                    factory.HostName = host;
                    factory.Port = port;
                    factory.UserName = user;
                    factory.Password = pass;

                    _connection = factory.CreateConnection();
                    _logger.LogInformation("RabbitMQ connection created (dynamic)");
                    return _connection;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to create RabbitMQ connection dynamically");
                    _connection = null;
                    return null;
                }
            }
        }
        catch
        {
            return null;
        }
    }

    public void Dispose()
    {
        try
        {
            try { _connection?.Close(); } catch { }
            try { (_connection as IDisposable)?.Dispose(); } catch { }
        }
        catch { }
    }
}


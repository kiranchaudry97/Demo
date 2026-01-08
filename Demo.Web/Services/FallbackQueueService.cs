// FallbackQueueService is een eenvoudige in-memory fallback opslag (ontwikkelingsdoeleinden).
// Korte uitleg (NL):
// - Houdt mislukte RabbitMQ-berichten en iDocs/statussen tijdelijk bij.
// - Niet geschikt voor productie (gebruik dan een durabele, versleutelde DLQ of database).
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace Demo.Web.Services;

public class FallbackQueueService
{
    // Store failed order messages (messageId -> json)
    private readonly ConcurrentDictionary<string, (string Json, DateTime Created)> _orders = new();

    // Store idoc xmls (belnr -> xml)
    private readonly ConcurrentDictionary<string, string> _idocs = new();

    // Store sap statuses (belnr -> status)
    private readonly ConcurrentDictionary<string, string> _sapStatuses = new();

    public void EnqueueOrder(string messageId, string json)
    {
        _orders[messageId] = (json, DateTime.UtcNow);
    }

    public IReadOnlyDictionary<string, (string Json, DateTime Created)> GetPendingOrders() => _orders;

    public void SaveIdoc(string belnr, string xml)
    {
        _idocs[belnr] = xml;
    }

    public bool TryGetIdoc(string belnr, out string xml) => _idocs.TryGetValue(belnr, out xml);

    public void SetSapStatus(string belnr, string status)
    {
        _sapStatuses[belnr] = status;
    }

    public bool TryGetSapStatus(string belnr, out string status) => _sapStatuses.TryGetValue(belnr, out status);
}

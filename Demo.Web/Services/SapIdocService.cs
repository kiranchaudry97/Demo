// SapIdocService bouwt een ORDERS05-achtige iDoc XML en simuleert versturen naar SAP.
// Korte uitleg (NL):
// - Transformeert een Order naar een iDoc XML-document.
// - Schrijft de iDoc naar de fallback opslag en simuleert SAP verwerking door status updates.
// - Pollt de fallback voor een finale SAP-status en retourneert die.
using System.Threading.Tasks;
using System.Xml.Linq;
using System.IO;
using Demo.Models;

namespace Demo.Web.Services;

public class SapIdocService
{
    private readonly SqliteFallbackQueueService _fallback;

    public SapIdocService(SqliteFallbackQueueService fallback)
    {
        _fallback = fallback;
    }
    // Transform Order to a ORDERS05-like iDoc XML and simulate request-response processing with SAP.
    // Returns final SAP status code as string (e.g. 53 = success, 51 = failure).
    public async Task<string> StuurNaarSap(Order order)
    {
        // Generate a SAP document number (BELNR)
        var sapBelnr = GenerateSapNumber(order);

        // Build a more complete ORDERS05-like XML
        var idoc = new XElement("IDOC",
            new XElement("EDI_DC40",
                new XElement("TABNAM", "EDI_DC40"),
                new XElement("MESTYP", "ORDERS05"),
                new XElement("IDOCTYP", "ORDERS05")
            ),
            new XElement("E1EDK01",
                new XElement("BELNR", sapBelnr),
                new XElement("BSTNK", "WEBORDER"),
                new XElement("AEDAT", order.AangemaaktOp.ToString("yyyyMMdd"))
            ),
            // Partner information (minimal)
            new XElement("E1EDKA1",
                new XElement("PARVW", "AG"),
                new XElement("PARTN", order.Klant?.Id.ToString() ?? string.Empty),
                new XElement("NAME1", order.Klant?.Naam ?? string.Empty)
            ),
            // One or more item segments
            new XElement("E1EDP01",
                new XElement("POSEX", "0001"),
                new XElement("MATNR", order.Boek?.Titel ?? string.Empty),
                new XElement("MENGE", order.Aantal),
                new XElement("NETPR", order.Boek?.Prijs.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? "0"),
                new XElement("WAERK", "EUR")
            )
        );

        var doc = new XDocument(new XDeclaration("1.0", "utf-8", "yes"), idoc);

        try
        {
            // Save iDoc to fallback store instead of file
            var xml = doc.ToString();
            _fallback.SaveIdoc(sapBelnr, xml);
            // initial status 64
            _fallback.SetSapStatus(sapBelnr, "64");

            // Start background simulated SAP processing that will update the status after a delay
            _ = Task.Run(async () =>
            {
                await Task.Delay(500); // simulate transport & processing time
                var simulatedFinal = (order.Aantal > 0 && order.TotaalPrijs > 0) ? "53" : "51";
                _fallback.SetSapStatus(sapBelnr, simulatedFinal);
            });

            // Poll fallback store for status update
            var timeout = TimeSpan.FromSeconds(10);
            var interval = TimeSpan.FromMilliseconds(200);
            var sw = System.Diagnostics.Stopwatch.StartNew();

            while (sw.Elapsed < timeout)
            {
                try
                {
                    if (_fallback.TryGetSapStatus(sapBelnr, out var status))
                    {
                        if (status != "64")
                            return status;
                    }
                }
                catch
                {
                    // ignore transient
                }

                await Task.Delay(interval);
            }

            return "51";
        }
        catch
        {
            return "51";
        }
    }

    private static string GenerateSapNumber(Order order)
    {
        // Create a compact BELNR using timestamp and part of the order id
        var idPart = order.Id.ToString().Split('-')[0];
        return $"SAP{DateTime.UtcNow:yyyyMMddHHmmss}_{idPart}";
    }
}

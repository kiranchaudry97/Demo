using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Models;

public class OrderResponse
{
    // Model voor response na het plaatsen van een order
    // Korte uitleg (NL):
    // - Deze klasse wordt gebruikt om resultaten van de orderverwerking terug te geven
    // - Bevat het externe Salesforce order-id, de SAP-verwerkingsstatus en een bericht of foutomschrijving
    public string SalesforceOrderId { get; set; }

    // SAP status (bijv. "Accepted", "Error", "Pending")
    public string SapStatus { get; set; }

    // Extra bericht of foutmelding gerelateerd aan de verwerking
    public string Bericht { get; set; }

    public OrderResponse() { }
}

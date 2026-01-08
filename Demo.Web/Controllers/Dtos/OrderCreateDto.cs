// DTO voor het aanmaken van een order via de API
// Korte uitleg (NL):
// - Wordt gebruikt door `OrdersController` als payload voor het plaatsen van een order.
// - Bevat referenties naar bestaande `Klant` en `Boek` en het gewenste `Aantal`.
using System;

namespace Demo.Web.Controllers.Dtos;

public class OrderCreateDto
{
    public Guid KlantId { get; set; }
    public Guid BoekId { get; set; }
    public int Aantal { get; set; }
}

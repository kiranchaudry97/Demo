using Demo.Models;

namespace Demo.Web.Services;

// ValidationService valideert domeinregels voor orders.
// Korte uitleg (NL):
// - Wordt gebruikt door OrdersController om te controleren of een order geldig is.
// - Gooi heldere exceptions bij ongeldige data.
public class ValidationService
{
    public void Valideer(Order order)
    {
        if (order == null) throw new ArgumentNullException(nameof(order));
        if (order.Klant == null) throw new ArgumentException("Klant is vereist");
        if (order.Boek == null) throw new ArgumentException("Boek is vereist");
        if (order.Aantal <= 0) throw new ArgumentException("Aantal moet groter zijn dan 0");
        if (order.TotaalPrijs <= 0) throw new ArgumentException("Totaalprijs ongeldig");
    }
}

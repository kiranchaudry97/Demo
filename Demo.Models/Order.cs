using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Models;

public class Order
{
    // Model voor Order
    // Korte uitleg (NL):
    // - Reprensenteert een bestelling gemaakt door een verkoper voor een klant.
    // - Bevat FK's naar Klant en Boek en het totaalbedrag in EUR.
    public Guid Id { get; set; }
    public Klant Klant { get; set; }
    public Boek Boek { get; set; }
    public int Aantal { get; set; }
    public decimal TotaalPrijs { get; set; }
    public DateTime AangemaaktOp { get; set; }

    // FK properties for EF migrations
    public Guid KlantId { get; set; }
    public Guid BoekId { get; set; }

    public Order() { }
}

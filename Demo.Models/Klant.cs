using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Models;

public class Klant
{
    // Model voor Klant
    // Korte uitleg (NL):
    // - Bevat basisinformatie van een klant.
    // - Bewaart geen gevoelige gegevens in onveilige vorm.
    public Guid Id { get; set; }
    public string Naam { get; set; }
    public string Email { get; set; }
    public string Adres { get; set; }

    public Klant() { }
}

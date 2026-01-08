using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Models;

public class Boek
{
    // Model voor Boek
    // Korte uitleg (NL):
    // - Deze klasse representeert een boek met titel en prijs (EUR).
    // - Wordt gebruikt in zowel de MAUI-client als de web API.
    public Guid Id { get; set; }
    public string Titel { get; set; }
    public decimal Prijs { get; set; }

    public Boek() { }
}

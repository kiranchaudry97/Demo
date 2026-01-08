using System;

namespace Demo.Models;

public class OrderCreateDto
{
    // DTO voor het aanmaken van een order
    // Korte uitleg (NL):
    // - Wordt gebruikt door de client (MAUI) om een nieuwe order naar de API te sturen
    // - Bevat alleen de minimale gegevens die nodig zijn om een order aan te maken
    //   (referenties naar klant en boek en het gewenste aantal)
    public Guid KlantId { get; set; }

    // Referentie naar het geselecteerde boek
    public Guid BoekId { get; set; }

    // Aantal exemplaren (positief geheel getal)
    public int Aantal { get; set; }

    public OrderCreateDto() { }
}

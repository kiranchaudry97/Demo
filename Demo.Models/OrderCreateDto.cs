using System;

namespace Demo.Models;

public class OrderCreateDto
{
    public Guid KlantId { get; set; }
    public Guid BoekId { get; set; }
    public int Aantal { get; set; }
}

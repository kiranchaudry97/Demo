using System;

namespace Demo.Web.Controllers.Dtos;

public class OrderCreateDto
{
    public Guid KlantId { get; set; }
    public Guid BoekId { get; set; }
    public int Aantal { get; set; }
}

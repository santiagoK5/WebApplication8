using System;
using System.Collections.Generic;

namespace WebApplication8.Models;

public partial class Domicilio
{
    public long IdDomicilio { get; set; }

    public string? Ciudad { get; set; }

    public string? DireccionEnvio { get; set; }

    public string? EstadoEnvio { get; set; }

    public DateOnly? FechaEnvio { get; set; }

    public long? IdPedido { get; set; }

    public virtual Pedido? IdPedidoNavigation { get; set; }
}

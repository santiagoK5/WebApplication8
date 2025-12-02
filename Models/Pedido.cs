using System;
using System.Collections.Generic;

namespace WebApplication8.Models;

public partial class Pedido
{
    public long IdPedido { get; set; }

    public string? EstadoPedido { get; set; }

    public DateTime Fecha { get; set; }

    public decimal? Total { get; set; }

    public long? IdMetodo { get; set; }

    public long? IdUsuario { get; set; }

    public virtual ICollection<DetallePedido> DetallePedidos { get; set; } = new List<DetallePedido>();

    public virtual Domicilio? Domicilio { get; set; }

    public virtual MetodosPago? IdMetodoNavigation { get; set; }

    public virtual User? IdUsuarioNavigation { get; set; }
}

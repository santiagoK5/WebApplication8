using System;
using System.Collections.Generic;

namespace WebApplication8.Models;

public partial class MetodosPago
{
    public long IdMetodo { get; set; }

    public ulong Activo { get; set; }

    public string? Descripcion { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
}

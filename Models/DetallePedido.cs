using System;
using System.Collections.Generic;

namespace WebApplication8.Models;

public partial class DetallePedido
{
    public long IdDetalle { get; set; }

    public int? Cantidad { get; set; }

    public decimal? PrecioUnitario { get; set; }

    public long? IdPedido { get; set; }

    public long? IdProducto { get; set; }

    public virtual Pedido? IdPedidoNavigation { get; set; }

    public virtual Producto? IdProductoNavigation { get; set; }
}

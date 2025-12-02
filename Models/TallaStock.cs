using System;
using System.Collections.Generic;

namespace WebApplication8.Models;

public partial class TallaStock
{
    public long Id { get; set; }

    public int Stock { get; set; }

    public string? Talla { get; set; }

    public long? ProductoId { get; set; }

    public virtual Producto? Producto { get; set; }
}

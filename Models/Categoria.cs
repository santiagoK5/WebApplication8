using System;
using System.Collections.Generic;

namespace WebApplication8.Models;

public partial class Categoria
{
    public long Id { get; set; }

    public string? NombreCategoria { get; set; }

    public virtual ICollection<Producto> Productos { get; set; } = new List<Producto>();
}

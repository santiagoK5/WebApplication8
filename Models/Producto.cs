using System;
using System.Collections.Generic;

namespace WebApplication8.Models;

public partial class Producto
{
    public long Id { get; set; }

    public ulong Activo { get; set; }

    public string? Descripcion { get; set; }

    public string? EstadoProducto { get; set; }

    public DateOnly? FechaAgregacion { get; set; }

    public string? Imagen { get; set; }

    public string? Nombre { get; set; }

    public double? Precio { get; set; }

    public int? Stock { get; set; }

    public long? CategoriasId { get; set; }

    public long? MarcaId { get; set; }

    public long? VendedorId { get; set; }

    public virtual Categoria? Categorias { get; set; }

    public virtual ICollection<DetallePedido> DetallePedidos { get; set; } = new List<DetallePedido>();

    public virtual Marca? Marca { get; set; }

    public virtual ICollection<TallaStock> TallaStocks { get; set; } = new List<TallaStock>();

    public virtual User? Vendedor { get; set; }
}

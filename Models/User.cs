using System;
using System.Collections.Generic;

namespace WebApplication8.Models;

public partial class User
{
    public long Id { get; set; }

    public string? Address { get; set; }

    public DateTime CreatedAt { get; set; }

    public string? Email { get; set; }

    public ulong IsActive { get; set; }

    public string? Password { get; set; }

    public string Phone { get; set; } = null!;

    public DateTime? UpdatedAt { get; set; }

    public string Username { get; set; } = null!;

    public long? RolId { get; set; }

    public virtual ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();

    public virtual ICollection<Producto> Productos { get; set; } = new List<Producto>();

    public virtual Role? Rol { get; set; }

    public virtual Vendedore? Vendedore { get; set; }
}

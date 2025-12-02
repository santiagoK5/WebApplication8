using System;
using System.Collections.Generic;

namespace WebApplication8.Models;

public partial class Vendedore
{
    public long Id { get; set; }

    public string City { get; set; } = null!;

    public long UserId { get; set; }

    public virtual User User { get; set; } = null!;
}

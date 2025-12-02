using System;
using System.Collections.Generic;

namespace WebApplication8.Models;

public partial class Hallazgo
{
    public long Id { get; set; }

    public string? Descripcion { get; set; }

    public DateTime? Fecha { get; set; }

    public string? Prueba { get; set; }

    public string? Resultado { get; set; }

    public string? Tipo { get; set; }
}

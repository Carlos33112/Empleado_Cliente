using System;
using System.Collections.Generic;

namespace Proyecto_Cliente.Models;

public partial class Cliente
{
    public int Id { get; set; }//

    public string? Nombre { get; set; }

    public string? Apellido { get; set; }

    public string? Correo { get; set; }

    public string? Direccion { get; set; }

    public string? Telefono { get; set; }

    public string? Compania { get; set; }

    public string? Nota { get; set; }

    public DateTime? FechaRegistro { get; set; }
}

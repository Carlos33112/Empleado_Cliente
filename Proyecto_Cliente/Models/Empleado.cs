using System;
using System.Collections.Generic;

namespace Proyecto_Cliente.Models;

public partial class Empleado
{
    public int Id { get; set; }

    public string? Cedula { get; set; } = null!;

    public string? Nombre { get; set; } = null!;

    public string? PrimerApellido { get; set; } = null!;

    public string? SegundoApellido { get; set; } = null!;

    public string? FechaNacimiento { get; set; } = null!;

    public string? Departamento { get; set; } = null!;

    public string? Municipio { get; set; } = null!;

    public string? Direccion { get; set; } = null!;

    public string? Telefono { get; set; }

    public string? Celular { get; set; }

    public string? Correo { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public string? Profesion { get; set; }

    public string? Puesto { get; set; }

    public string? Salario { get; set; }
}

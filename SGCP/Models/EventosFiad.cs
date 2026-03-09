using System;
using System.Collections.Generic;

namespace SGCP.Models;

public partial class EventosFiad
{
    public int IdEvento { get; set; }

    public int IdPeriodo { get; set; }

    public string NombreEvento { get; set; } = null!;

    public DateTime FechaInicio { get; set; }

    public DateTime FechaFin { get; set; }

    public TimeOnly HoraInicio { get; set; }

    public TimeOnly HoraFin { get; set; }

    public string CategoriaEvento { get; set; } = "Académico"; // Académico, Administrativo

    public virtual Periodo IdPeriodoNavigation { get; set; } = null!;
}

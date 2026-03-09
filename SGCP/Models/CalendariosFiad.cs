using System;
using System.Collections.Generic;

namespace SGCP.Models;

public partial class CalendariosFiad
{
    public int IdCalendario { get; set; }

    public string NombreCalendario { get; set; } = null!;

    public string EstadoCalendario { get; set; } = null!;

    public virtual ICollection<Periodo> Periodos { get; set; } = new List<Periodo>();
}

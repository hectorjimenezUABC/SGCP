using System;
using System.Collections.Generic;

namespace SGCP.Models;

public partial class CalendariosFiad
{
    public int IdCalendario { get; set; }

    public string NombreCalendario { get; set; } = null!;

    /// <summary>Año académico del calendario; único entre calendarios (SRS RF-02).</summary>
    public int? Anio { get; set; }

    public string EstadoCalendario { get; set; } = null!;

    public virtual ICollection<Periodo> Periodos { get; set; } = new List<Periodo>();
}

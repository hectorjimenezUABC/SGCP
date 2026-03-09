using System;
using System.Collections.Generic;

namespace SGCP.Models;

public partial class DiasNoHabile
{
    public int IdDiaNoHabil { get; set; }

    public int IdPeriodo { get; set; }

    public DateTime Fecha { get; set; }

    public string Motivo { get; set; } = null!;

    public virtual Periodo IdPeriodoNavigation { get; set; } = null!;
}

using System;
using System.Collections.Generic;

namespace SGCP.Models;

public partial class Periodo
{
    public int Id { get; set; }

    public int IdCalendario { get; set; }

    public string? CicloPeriodo { get; set; }

    public DateTime FechaInicioPeriodo { get; set; }

    public DateTime FechaFinalPeriodo { get; set; }

    public DateTime FechaInicioClases { get; set; }

    public DateTime FechaFinalClases { get; set; }

    public DateTime FechaInicialOrdinarios { get; set; }

    public DateTime FechaFinalOrdinarios { get; set; }

    public DateTime FechaInicialExtraordinarios { get; set; }

    public DateTime FechaFinalExtraordinarios { get; set; }

    public DateTime FechaInicialEncuadres { get; set; }

    public DateTime FechaFinalEncuadres { get; set; }

    public DateTime FechaInicialRsa { get; set; }

    public DateTime FechaFinalRsa { get; set; }

    public DateTime FechaInicialPaad { get; set; }

    public DateTime FechaFinalPaad { get; set; }

    public DateTime FechaInicialIad { get; set; }

    public DateTime FechaFinalIad { get; set; }

    public DateTime FechaInicialEvidencias { get; set; }

    public DateTime FechaFinalEvidencias { get; set; }

    public string EstadoPeriodo { get; set; } = null!;

    public virtual ICollection<DiasNoHabile> DiasNoHabiles { get; set; } = new List<DiasNoHabile>();

    public virtual ICollection<EventosFiad> EventosFiads { get; set; } = new List<EventosFiad>();

    public virtual CalendariosFiad IdCalendarioNavigation { get; set; } = null!;
}

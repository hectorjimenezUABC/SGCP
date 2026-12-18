using SGCP.Models;

namespace SGCP.Domain;

/// <summary>Datos capturados en el formulario de periodo, con fechas opcionales mientras se llenan.</summary>
public class PeriodoBorrador
{
    public int Id { get; set; }
    public int IdCalendario { get; set; }
    public string? CicloPeriodo { get; set; }
    public string? EstadoPeriodo { get; set; }

    public DateTime? FechaInicioPeriodo { get; set; }
    public DateTime? FechaFinalPeriodo { get; set; }
    public DateTime? FechaInicioClases { get; set; }
    public DateTime? FechaFinalClases { get; set; }
    public DateTime? FechaInicialOrdinarios { get; set; }
    public DateTime? FechaFinalOrdinarios { get; set; }
    public DateTime? FechaInicialExtraordinarios { get; set; }
    public DateTime? FechaFinalExtraordinarios { get; set; }
    public DateTime? FechaInicialEncuadres { get; set; }
    public DateTime? FechaFinalEncuadres { get; set; }
    public DateTime? FechaInicialRsa { get; set; }
    public DateTime? FechaFinalRsa { get; set; }
    public DateTime? FechaInicialPaad { get; set; }
    public DateTime? FechaFinalPaad { get; set; }
    public DateTime? FechaInicialIad { get; set; }
    public DateTime? FechaFinalIad { get; set; }
    public DateTime? FechaInicialEvidencias { get; set; }
    public DateTime? FechaFinalEvidencias { get; set; }

    public static PeriodoBorrador Desde(Periodo p) => new()
    {
        Id = p.Id,
        IdCalendario = p.IdCalendario,
        CicloPeriodo = p.CicloPeriodo,
        EstadoPeriodo = p.EstadoPeriodo,
        FechaInicioPeriodo = p.FechaInicioPeriodo,
        FechaFinalPeriodo = p.FechaFinalPeriodo,
        FechaInicioClases = p.FechaInicioClases,
        FechaFinalClases = p.FechaFinalClases,
        FechaInicialOrdinarios = p.FechaInicialOrdinarios,
        FechaFinalOrdinarios = p.FechaFinalOrdinarios,
        FechaInicialExtraordinarios = p.FechaInicialExtraordinarios,
        FechaFinalExtraordinarios = p.FechaFinalExtraordinarios,
        FechaInicialEncuadres = p.FechaInicialEncuadres,
        FechaFinalEncuadres = p.FechaFinalEncuadres,
        FechaInicialRsa = p.FechaInicialRsa,
        FechaFinalRsa = p.FechaFinalRsa,
        FechaInicialPaad = p.FechaInicialPaad,
        FechaFinalPaad = p.FechaFinalPaad,
        FechaInicialIad = p.FechaInicialIad,
        FechaFinalIad = p.FechaFinalIad,
        FechaInicialEvidencias = p.FechaInicialEvidencias,
        FechaFinalEvidencias = p.FechaFinalEvidencias,
    };

    /// <summary>Copia los datos a la entidad. Sólo se llama después de validar.</summary>
    public void AplicarA(Periodo p)
    {
        p.IdCalendario = IdCalendario;
        p.CicloPeriodo = CicloPeriodo!.Trim();
        p.EstadoPeriodo = string.IsNullOrWhiteSpace(EstadoPeriodo) ? EstadosPeriodo.Inactivo : EstadoPeriodo;
        p.FechaInicioPeriodo = FechaInicioPeriodo!.Value;
        p.FechaFinalPeriodo = FechaFinalPeriodo!.Value;
        p.FechaInicioClases = FechaInicioClases!.Value;
        p.FechaFinalClases = FechaFinalClases!.Value;
        p.FechaInicialOrdinarios = FechaInicialOrdinarios!.Value;
        p.FechaFinalOrdinarios = FechaFinalOrdinarios!.Value;
        p.FechaInicialExtraordinarios = FechaInicialExtraordinarios!.Value;
        p.FechaFinalExtraordinarios = FechaFinalExtraordinarios!.Value;
        p.FechaInicialEncuadres = FechaInicialEncuadres!.Value;
        p.FechaFinalEncuadres = FechaFinalEncuadres!.Value;
        p.FechaInicialRsa = FechaInicialRsa!.Value;
        p.FechaFinalRsa = FechaFinalRsa!.Value;
        p.FechaInicialPaad = FechaInicialPaad!.Value;
        p.FechaFinalPaad = FechaFinalPaad!.Value;
        p.FechaInicialIad = FechaInicialIad!.Value;
        p.FechaFinalIad = FechaFinalIad!.Value;
        p.FechaInicialEvidencias = FechaInicialEvidencias!.Value;
        p.FechaFinalEvidencias = FechaFinalEvidencias!.Value;
    }
}

/// <summary>
/// Reglas de consistencia de fechas de un periodo (SRS RF-01, RNF-08, RNF-13).
/// Es una función pura para poder usarse en vivo desde el formulario y probarse sin base de datos.
/// </summary>
public static class ReglasPeriodo
{
    public const int LongitudMaximaCiclo = 50;

    public static List<ErrorValidacion> Validar(PeriodoBorrador b)
    {
        var e = new List<ErrorValidacion>();

        if (b.IdCalendario <= 0)
            e.Add(new("Calendario", "No se ha seleccionado un calendario", "Elija el calendario al que pertenece el periodo"));
        if (string.IsNullOrWhiteSpace(b.CicloPeriodo))
            e.Add(new("Ciclo", "El nombre del periodo está vacío", "Capture el ciclo, por ejemplo 2027-1"));
        else if (b.CicloPeriodo.Trim().Length > LongitudMaximaCiclo)
            e.Add(new("Ciclo", $"El nombre excede {LongitudMaximaCiclo} caracteres", "Use un nombre más corto"));
        if (!string.IsNullOrWhiteSpace(b.EstadoPeriodo) && !EstadosPeriodo.Todos.Contains(b.EstadoPeriodo))
            e.Add(new("Estado", "El estado no es válido", "Elija Inactivo, Activo o Finalizado"));

        Rango(e, "Periodo", b.FechaInicioPeriodo, b.FechaFinalPeriodo, estricto: true);
        Rango(e, "Clases", b.FechaInicioClases, b.FechaFinalClases);
        Rango(e, "Ordinarios", b.FechaInicialOrdinarios, b.FechaFinalOrdinarios);
        Rango(e, "Extraordinarios", b.FechaInicialExtraordinarios, b.FechaFinalExtraordinarios);
        Rango(e, "Encuadres", b.FechaInicialEncuadres, b.FechaFinalEncuadres);
        Rango(e, "RSA", b.FechaInicialRsa, b.FechaFinalRsa);
        Rango(e, "PAAD", b.FechaInicialPaad, b.FechaFinalPaad);
        Rango(e, "IAD", b.FechaInicialIad, b.FechaFinalIad);
        Rango(e, "Evidencias", b.FechaInicialEvidencias, b.FechaFinalEvidencias);

        var ini = b.FechaInicioPeriodo;
        var fin = b.FechaFinalPeriodo;

        // Todas las etapas dentro del periodo.
        DentroDelPeriodo(e, "Clases", b.FechaInicioClases, b.FechaFinalClases, ini, fin);
        DentroDelPeriodo(e, "Ordinarios", b.FechaInicialOrdinarios, b.FechaFinalOrdinarios, ini, fin);
        DentroDelPeriodo(e, "Extraordinarios", b.FechaInicialExtraordinarios, b.FechaFinalExtraordinarios, ini, fin);
        DentroDelPeriodo(e, "Encuadres", b.FechaInicialEncuadres, b.FechaFinalEncuadres, ini, fin);
        DentroDelPeriodo(e, "RSA", b.FechaInicialRsa, b.FechaFinalRsa, ini, fin);
        DentroDelPeriodo(e, "PAAD", b.FechaInicialPaad, b.FechaFinalPaad, ini, fin);
        DentroDelPeriodo(e, "IAD", b.FechaInicialIad, b.FechaFinalIad, ini, fin);
        DentroDelPeriodo(e, "Evidencias", b.FechaInicialEvidencias, b.FechaFinalEvidencias, ini, fin);

        // Orden entre etapas (reglas heredadas de SGCP).
        Despues(e, "Ordinarios", "inicio", b.FechaInicialOrdinarios, "el inicio de clases", b.FechaInicioClases);
        Despues(e, "Extraordinarios", "inicio", b.FechaInicialExtraordinarios, "el fin de ordinarios", b.FechaFinalOrdinarios);
        Despues(e, "RSA", "inicio", b.FechaInicialRsa, "el fin de clases", b.FechaFinalClases);
        Despues(e, "IAD", "inicio", b.FechaInicialIad, "el fin de clases", b.FechaFinalClases);
        Despues(e, "Evidencias", "inicio", b.FechaInicialEvidencias, "el fin de clases", b.FechaFinalClases);
        if (b.FechaFinalPaad is { } fp && b.FechaInicioClases is { } ic && fp > ic)
            e.Add(new("PAAD", "El fin de PAAD es posterior al inicio de clases", "Termine PAAD antes de que inicien las clases"));

        return e;
    }

    private static void Rango(List<ErrorValidacion> e, string etapa, DateTime? inicio, DateTime? fin, bool estricto = false)
    {
        if (inicio is null)
            e.Add(new(etapa, "Falta la fecha de inicio", "Seleccione la fecha en el calendario"));
        if (fin is null)
            e.Add(new(etapa, "Falta la fecha de fin", "Seleccione la fecha en el calendario"));
        if (inicio is { } i && fin is { } f && (estricto ? f <= i : f < i))
            e.Add(new(etapa, "La fecha de fin es anterior a la de inicio", "Elija una fecha de fin posterior a la de inicio"));
    }

    private static void DentroDelPeriodo(List<ErrorValidacion> e, string etapa, DateTime? inicio, DateTime? fin, DateTime? pIni, DateTime? pFin)
    {
        if (pIni is null || pFin is null) return;
        if ((inicio is { } i && i < pIni) || (fin is { } f && f > pFin))
            e.Add(new(etapa, $"Queda fuera del periodo ({pIni:dd/MM/yyyy} a {pFin:dd/MM/yyyy})", "Ajuste las fechas para que estén dentro del periodo"));
    }

    private static void Despues(List<ErrorValidacion> e, string etapa, string cual, DateTime? fecha, string referencia, DateTime? fechaReferencia)
    {
        if (fecha is { } f && fechaReferencia is { } r && f < r)
            e.Add(new(etapa, $"El {cual} es anterior a {referencia} ({r:dd/MM/yyyy})", $"Mueva el {cual} de {etapa} al {r:dd/MM/yyyy} o después"));
    }
}

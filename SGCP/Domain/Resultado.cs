namespace SGCP.Domain;

/// <summary>
/// Error de validación con el campo en conflicto, el motivo y la acción correctiva (SRS RNF-10).
/// </summary>
public sealed record ErrorValidacion(string Campo, string Motivo, string Accion)
{
    public override string ToString() => $"{Campo}: {Motivo}. {Accion}";
}

/// <summary>Resultado de una operación de la capa de servicios.</summary>
public class Resultado
{
    public bool Exito => Errores.Count == 0;
    public List<ErrorValidacion> Errores { get; } = [];
    public string? Mensaje { get; init; }

    public static Resultado Ok(string mensaje) => new() { Mensaje = mensaje };

    public static Resultado Falla(string campo, string motivo, string accion)
    {
        var r = new Resultado();
        r.Errores.Add(new ErrorValidacion(campo, motivo, accion));
        return r;
    }

    public static Resultado Falla(IEnumerable<ErrorValidacion> errores)
    {
        var r = new Resultado();
        r.Errores.AddRange(errores);
        return r;
    }
}

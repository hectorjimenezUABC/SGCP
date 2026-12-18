namespace SGCP.Models;

/// <summary>
/// Registro inmutable de una operación de escritura (SRS RNF-04).
/// La tabla está protegida en SQL Server con un trigger que rechaza UPDATE y DELETE.
/// </summary>
public class AuditoriaRegistro
{
    public long Id { get; set; }

    /// <summary>Fecha y hora UTC de la operación.</summary>
    public DateTime FechaUtc { get; set; }

    /// <summary>Id del usuario de Identity que hizo el cambio.</summary>
    public string UsuarioId { get; set; } = null!;

    public string? UsuarioNombre { get; set; }

    /// <summary>Crear, Modificar o Eliminar.</summary>
    public string Operacion { get; set; } = null!;

    /// <summary>Nombre de la entidad: Periodo, CalendarioFiad, EventoFiad, DiaNoHabil.</summary>
    public string Entidad { get; set; } = null!;

    public string EntidadId { get; set; } = null!;

    /// <summary>Valores anteriores de los campos modificados, en JSON.</summary>
    public string? ValoresAnteriores { get; set; }

    /// <summary>Valores nuevos de los campos modificados, en JSON.</summary>
    public string? ValoresNuevos { get; set; }
}

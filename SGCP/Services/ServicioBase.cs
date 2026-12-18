using Microsoft.EntityFrameworkCore;
using SGCP.Domain;
using SGCP.Models;

namespace SGCP.Services;

/// <summary>
/// Base de los servicios de escritura: crea un DbContext por operación (patrón recomendado en
/// Blazor Server), verifica el rol Administrador (RNF-03) y asigna el usuario para la auditoría (RNF-04).
/// </summary>
public abstract class ServicioBase(IDbContextFactory<SgcpDbContext> factory, IUsuarioActual usuario, ILogger logger)
{
    protected IDbContextFactory<SgcpDbContext> Factory { get; } = factory;
    protected ILogger Logger { get; } = logger;

    protected static readonly Resultado AccesoDenegado = Resultado.Falla(
        "Permisos", "Sólo el rol Administrador puede crear, modificar o eliminar registros",
        "Inicie sesión con una cuenta de Administrador");

    /// <summary>Ejecuta una operación de escritura con autorización, auditoría y manejo de errores de base.</summary>
    protected async Task<Resultado> EscribirAsync(Func<SgcpDbContext, Task<Resultado>> operacion)
    {
        var info = await usuario.ObtenerAsync();
        if (!info.EsAdministrador)
            return AccesoDenegado;

        try
        {
            await using var db = await Factory.CreateDbContextAsync();
            db.UsuarioAuditoriaId = info.Id;
            db.UsuarioAuditoriaNombre = info.Nombre;
            return await operacion(db);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Error al guardar en la base de datos");
            return Resultado.Falla("Base de datos",
                "La base de datos rechazó la operación por una restricción de integridad",
                "Revise que los datos no estén duplicados ni en conflicto con otros registros");
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            Logger.LogError(ex, "Error inesperado en la operación");
            return Resultado.Falla("Sistema", "No fue posible realizar la operación",
                "Intente de nuevo; si persiste, contacte al administrador del sistema");
        }
    }

    protected static Resultado PeriodoFinalizado(string entidad) => Resultado.Falla(
        "Periodo", $"El periodo está finalizado y sus {entidad} son de sólo lectura",
        "Seleccione un registro de un periodo que no esté finalizado");
}

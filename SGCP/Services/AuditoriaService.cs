using Microsoft.EntityFrameworkCore;
using SGCP.Models;

namespace SGCP.Services;

/// <summary>Consulta de sólo lectura de la bitácora (SRS RNF-04, usuario Auditor).</summary>
public class AuditoriaService(IDbContextFactory<SgcpDbContext> factory)
{
    public async Task<List<AuditoriaRegistro>> ListarAsync(string? entidad = null, DateTime? desde = null, DateTime? hasta = null, int maximo = 500)
    {
        await using var db = await factory.CreateDbContextAsync();
        var q = db.Auditoria.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(entidad)) q = q.Where(a => a.Entidad == entidad);
        if (desde is not null) q = q.Where(a => a.FechaUtc >= desde.Value.ToUniversalTime());
        if (hasta is not null) q = q.Where(a => a.FechaUtc < hasta.Value.Date.AddDays(1).ToUniversalTime());
        return await q.OrderByDescending(a => a.FechaUtc).Take(maximo).ToListAsync();
    }
}

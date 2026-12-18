using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using SGCP.Domain;
using SGCP.Models;
using SGCP.Services;

namespace SGCP.Tests;

/// <summary>Base de datos SQLite en memoria con el mismo modelo (índices y CHECK incluidos).</summary>
public sealed class BaseDePrueba : IDbContextFactory<SgcpDbContext>, IDisposable
{
    private readonly SqliteConnection _conexion = new("DataSource=:memory:");
    private readonly DbContextOptions<SgcpDbContext> _opciones;

    public BaseDePrueba()
    {
        _conexion.Open();
        _opciones = new DbContextOptionsBuilder<SgcpDbContext>().UseSqlite(_conexion).Options;
        using var db = CreateDbContext();
        db.Database.EnsureCreated();
    }

    public SgcpDbContext CreateDbContext() => new(_opciones);

    public FakeUsuario Usuario { get; } = new();

    public CalendarioService Calendarios => new(this, Usuario, NullLogger<CalendarioService>.Instance);
    public PeriodoService Periodos => new(this, Usuario, NullLogger<PeriodoService>.Instance);
    public EventoService Eventos => new(this, Usuario, NullLogger<EventoService>.Instance);
    public DiaNoHabilService Dias => new(this, Usuario, NullLogger<DiaNoHabilService>.Instance);

    public async Task<int> CrearCalendarioAsync(string nombre = "Calendario 2027", int anio = 2027)
    {
        var r = await Calendarios.GuardarAsync(new CalendariosFiad { NombreCalendario = nombre, Anio = anio, EstadoCalendario = EstadosCalendario.Activo });
        Assert.True(r.Exito, string.Join("; ", r.Errores));
        using var db = CreateDbContext();
        return db.CalendariosFiads.Single(c => c.NombreCalendario == nombre).IdCalendario;
    }

    public async Task<int> CrearPeriodoAsync(int idCalendario, string ciclo, DateTime inicio, string? estado = null)
    {
        var r = await Periodos.GuardarAsync(Borrador(idCalendario, ciclo, inicio, estado));
        Assert.True(r.Exito, string.Join("; ", r.Errores));
        using var db = CreateDbContext();
        return db.Periodos.Single(p => p.CicloPeriodo == ciclo).Id;
    }

    /// <summary>Periodo válido de ~6 meses que empieza en la fecha dada.</summary>
    public static PeriodoBorrador Borrador(int idCalendario, string ciclo, DateTime i, string? estado = null) => new()
    {
        IdCalendario = idCalendario,
        CicloPeriodo = ciclo,
        EstadoPeriodo = estado,
        FechaInicioPeriodo = i,
        FechaFinalPeriodo = i.AddDays(175),
        FechaInicialPaad = i,
        FechaFinalPaad = i.AddDays(18),
        FechaInicioClases = i.AddDays(21),
        FechaFinalClases = i.AddDays(144),
        FechaInicialEncuadres = i.AddDays(21),
        FechaFinalEncuadres = i.AddDays(32),
        FechaInicialOrdinarios = i.AddDays(147),
        FechaFinalOrdinarios = i.AddDays(151),
        FechaInicialExtraordinarios = i.AddDays(154),
        FechaFinalExtraordinarios = i.AddDays(158),
        FechaInicialRsa = i.AddDays(161),
        FechaFinalRsa = i.AddDays(172),
        FechaInicialIad = i.AddDays(161),
        FechaFinalIad = i.AddDays(175),
        FechaInicialEvidencias = i.AddDays(161),
        FechaFinalEvidencias = i.AddDays(175),
    };

    public void Dispose() => _conexion.Dispose();
}

public sealed class FakeUsuario : IUsuarioActual
{
    public bool EsAdministrador { get; set; } = true;
    public Task<UsuarioInfo> ObtenerAsync() => Task.FromResult(new UsuarioInfo("user-1", "admin@sgcp.com", EsAdministrador));
}

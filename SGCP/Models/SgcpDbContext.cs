using System;
using System.Collections.Generic;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using SGCP.Domain;

namespace SGCP.Models;

public partial class SgcpDbContext : DbContext
{
    public SgcpDbContext()
    {
    }

    public SgcpDbContext(DbContextOptions<SgcpDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CalendariosFiad> CalendariosFiads { get; set; }

    public virtual DbSet<DiasNoHabile> DiasNoHabiles { get; set; }

    public virtual DbSet<EventosFiad> EventosFiads { get; set; }

    public virtual DbSet<Periodo> Periodos { get; set; }
    
    public virtual DbSet<Convocatoria> Convocatorias { get; set; }

    public virtual DbSet<AuditoriaRegistro> Auditoria { get; set; }

    /// <summary>Usuario al que se atribuyen los cambios en la bitácora (SRS RNF-04).</summary>
    public string? UsuarioAuditoriaId { get; set; }

    public string? UsuarioAuditoriaNombre { get; set; }

    private static readonly Dictionary<Type, string> EntidadesAuditadas = new()
    {
        [typeof(Periodo)] = "Periodo",
        [typeof(CalendariosFiad)] = "CalendarioFiad",
        [typeof(EventosFiad)] = "EventoFiad",
        [typeof(DiasNoHabile)] = "DiaNoHabil",
    };

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => SaveChangesAsync(acceptAllChangesOnSuccess: true, cancellationToken);

    public override async Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        ChangeTracker.DetectChanges();
        var pendientes = ChangeTracker.Entries()
            .Where(e => EntidadesAuditadas.ContainsKey(e.Metadata.ClrType)
                        && e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            .Select(e => (Entry: e, Estado: e.State, Anteriores: ValoresAnteriores(e)))
            .ToList();

        if (pendientes.Count == 0)
            return await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);

        // Una sola transacción para el cambio y su registro de auditoría.
        await using var transaccion = Database.CurrentTransaction is null && Database.IsRelational()
            ? await Database.BeginTransactionAsync(cancellationToken)
            : null;

        var filas = await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);

        foreach (var (entry, estado, anterioresOriginales) in pendientes)
        {
            var anteriores = anterioresOriginales;
            var nuevos = estado == EntityState.Deleted ? null : ValoresActuales(entry);
            if (estado == EntityState.Modified)
            {
                // Sólo los campos que cambiaron.
                var cambiados = nuevos!.Keys.Where(k => !Equals(anteriores![k], nuevos[k])).ToHashSet();
                if (cambiados.Count == 0) continue;
                anteriores = anteriores!.Where(kv => cambiados.Contains(kv.Key)).ToDictionary();
                nuevos = nuevos.Where(kv => cambiados.Contains(kv.Key)).ToDictionary();
            }

            Auditoria.Add(new AuditoriaRegistro
            {
                FechaUtc = DateTime.UtcNow,
                UsuarioId = UsuarioAuditoriaId ?? "sistema",
                UsuarioNombre = UsuarioAuditoriaNombre,
                Operacion = estado switch
                {
                    EntityState.Added => "Crear",
                    EntityState.Modified => "Modificar",
                    _ => "Eliminar",
                },
                Entidad = EntidadesAuditadas[entry.Metadata.ClrType],
                EntidadId = string.Join(",", entry.Metadata.FindPrimaryKey()!.Properties
                    .Select(p => entry.Property(p.Name).CurrentValue?.ToString())),
                ValoresAnteriores = estado == EntityState.Added ? null : JsonSerializer.Serialize(anteriores),
                ValoresNuevos = nuevos is null ? null : JsonSerializer.Serialize(nuevos),
            });
        }

        await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        if (transaccion is not null)
            await transaccion.CommitAsync(cancellationToken);
        return filas;
    }

    private static Dictionary<string, object?>? ValoresAnteriores(EntityEntry entry)
        => entry.State == EntityState.Added
            ? null
            : entry.Properties.ToDictionary(p => p.Metadata.Name, p => p.OriginalValue);

    private static Dictionary<string, object?> ValoresActuales(EntityEntry entry)
        => entry.Properties.ToDictionary(p => p.Metadata.Name, p => p.CurrentValue);

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // La configuración de la conexión ahora se hace desde Program.cs usando appsettings.json
        if (!optionsBuilder.IsConfigured)
        {
            // Este código solo se ejecutará si no se proporciona configuración desde Program.cs
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CalendariosFiad>(entity =>
        {
            entity.HasKey(e => e.IdCalendario);

            entity.ToTable("CalendariosFIAD");

            entity.Property(e => e.EstadoCalendario).HasMaxLength(50);
            entity.Property(e => e.NombreCalendario).HasMaxLength(150);

            entity.HasIndex(e => e.NombreCalendario, "UX_CalendariosFIAD_Nombre").IsUnique();
            entity.HasIndex(e => e.Anio, "UX_CalendariosFIAD_Anio").IsUnique().HasFilter("[Anio] IS NOT NULL");
            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_CalendariosFIAD_Estado", "[EstadoCalendario] IN ('Activo','Inactivo')");
                t.HasCheckConstraint("CK_CalendariosFIAD_Anio", "[Anio] IS NULL OR [Anio] BETWEEN 2000 AND 2100");
            });
        });

        modelBuilder.Entity<DiasNoHabile>(entity =>
        {
            entity.HasKey(e => e.IdDiaNoHabil);

            entity.HasIndex(e => e.IdPeriodo, "IX_DiasNoHabiles_IdPeriodo");

            entity.Property(e => e.Motivo).HasMaxLength(200);

            entity.HasIndex(e => new { e.IdPeriodo, e.Fecha }, "UX_DiasNoHabiles_Periodo_Fecha").IsUnique();

            entity.HasOne(d => d.IdPeriodoNavigation).WithMany(p => p.DiasNoHabiles)
                .HasForeignKey(d => d.IdPeriodo)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<EventosFiad>(entity =>
        {
            entity.HasKey(e => e.IdEvento);

            entity.ToTable("EventosFIAD");

            entity.HasIndex(e => e.IdPeriodo, "IX_EventosFIAD_IdPeriodo");

            entity.Property(e => e.NombreEvento).HasMaxLength(200);
            entity.Property(e => e.CategoriaEvento).HasMaxLength(50);

            entity.HasOne(d => d.IdPeriodoNavigation).WithMany(p => p.EventosFiads)
                .HasForeignKey(d => d.IdPeriodo)
                .OnDelete(DeleteBehavior.Restrict);

            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_EventosFIAD_Fechas", "[FechaFin] >= [FechaInicio]");
                t.HasCheckConstraint("CK_EventosFIAD_Horas", "[HoraFin] > [HoraInicio]");
            });
        });

        modelBuilder.Entity<Periodo>(entity =>
        {
            entity.HasIndex(e => e.IdCalendario, "IX_Periodos_IdCalendario");

            entity.Property(e => e.CicloPeriodo).HasMaxLength(50);
            entity.Property(e => e.EstadoPeriodo).HasMaxLength(50);
            entity.Property(e => e.FechaFinalEvidencias).HasColumnName("FechaFinalEvidencias");
            entity.Property(e => e.FechaFinalIad).HasColumnName("FechaFinalIAD");
            entity.Property(e => e.FechaFinalRsa).HasColumnName("FechaFinalRSA");
            entity.Property(e => e.FechaFinalPaad).HasColumnName("FechaFinalPAAD");
            entity.Property(e => e.FechaInicialEvidencias).HasColumnName("FechaInicialEvidencias");
            entity.Property(e => e.FechaInicialIad).HasColumnName("FechaInicialIAD");
            entity.Property(e => e.FechaInicialRsa).HasColumnName("FechaInicialRSA");
            entity.Property(e => e.FechaInicialPaad).HasColumnName("FechaInicialPAAD");

            entity.HasOne(d => d.IdCalendarioNavigation).WithMany(p => p.Periodos)
                .HasForeignKey(d => d.IdCalendario)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => e.CicloPeriodo, "UX_Periodos_Ciclo").IsUnique().HasFilter("[CicloPeriodo] IS NOT NULL");
            // Garantiza en la base que sólo exista un periodo activo (SRS RF-09).
            entity.HasIndex(e => e.EstadoPeriodo, "UX_Periodos_UnicoActivo").IsUnique().HasFilter("[EstadoPeriodo] = 'Activo'");

            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Periodos_Estado", "[EstadoPeriodo] IN ('Inactivo','Activo','Finalizado')");
                t.HasCheckConstraint("CK_Periodos_Rango", "[FechaFinalPeriodo] > [FechaInicioPeriodo]");
                t.HasCheckConstraint("CK_Periodos_Clases", "[FechaFinalClases] >= [FechaInicioClases]");
                t.HasCheckConstraint("CK_Periodos_Ordinarios", "[FechaFinalOrdinarios] >= [FechaInicialOrdinarios]");
                t.HasCheckConstraint("CK_Periodos_Extraordinarios", "[FechaFinalExtraordinarios] >= [FechaInicialExtraordinarios]");
                t.HasCheckConstraint("CK_Periodos_Encuadres", "[FechaFinalEncuadres] >= [FechaInicialEncuadres]");
            });
        });

        modelBuilder.Entity<AuditoriaRegistro>(entity =>
        {
            entity.ToTable("Auditoria");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.UsuarioId).HasMaxLength(450);
            entity.Property(e => e.UsuarioNombre).HasMaxLength(256);
            entity.Property(e => e.Operacion).HasMaxLength(20);
            entity.Property(e => e.Entidad).HasMaxLength(50);
            entity.Property(e => e.EntidadId).HasMaxLength(50);
            entity.HasIndex(e => new { e.Entidad, e.EntidadId }, "IX_Auditoria_Entidad");
            entity.HasIndex(e => e.FechaUtc, "IX_Auditoria_Fecha");
        });

        modelBuilder.Entity<Convocatoria>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasIndex(e => e.IdPeriodo, "IX_Convocatorias_IdPeriodo");

            entity.Property(e => e.Titulo).HasMaxLength(150);
            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.Color).HasMaxLength(20);

            entity.HasOne(d => d.Periodo).WithMany()
                .HasForeignKey(d => d.IdPeriodo)
                .OnDelete(DeleteBehavior.Cascade);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

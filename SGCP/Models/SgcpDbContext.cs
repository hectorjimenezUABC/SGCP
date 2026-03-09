using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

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
        });

        modelBuilder.Entity<DiasNoHabile>(entity =>
        {
            entity.HasKey(e => e.IdDiaNoHabil);

            entity.HasIndex(e => e.IdPeriodo, "IX_DiasNoHabiles_IdPeriodo");

            entity.Property(e => e.Motivo).HasMaxLength(200);

            entity.HasOne(d => d.IdPeriodoNavigation).WithMany(p => p.DiasNoHabiles).HasForeignKey(d => d.IdPeriodo);
        });

        modelBuilder.Entity<EventosFiad>(entity =>
        {
            entity.HasKey(e => e.IdEvento);

            entity.ToTable("EventosFIAD");

            entity.HasIndex(e => e.IdPeriodo, "IX_EventosFIAD_IdPeriodo");

            entity.Property(e => e.NombreEvento).HasMaxLength(200);
            entity.Property(e => e.CategoriaEvento).HasMaxLength(50);

            entity.HasOne(d => d.IdPeriodoNavigation).WithMany(p => p.EventosFiads).HasForeignKey(d => d.IdPeriodo);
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
                .OnDelete(DeleteBehavior.ClientSetNull);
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

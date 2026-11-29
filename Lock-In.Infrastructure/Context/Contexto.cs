
using Lock_In.Core.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Lock_In.Infrastructure.Context;

public class Contexto : IdentityDbContext<ApplicationUser>
{
    public Contexto(DbContextOptions<Contexto> options)
        : base(options)
    {
    }

    public DbSet<Estudiantes> Estudiantes { get; set; }
    public DbSet<Casilleros> Casilleros { get; set; }
    public DbSet<Llaves> Llaves { get; set; }
    public DbSet<Solicitudes> Solicitudes { get; set; }
    public DbSet<Asignaciones> Asignaciones { get; set; }
    public DbSet<Notificaciones> Notificaciones { get; set; }
    public DbSet<HistorialMovimientos> HistorialMovimientos { get; set; }
    public DbSet<Inspecciones> Inspecciones { get; set; }
    public DbSet<DetalleInspecciones> DetalleInspecciones { get; set; }
    public DbSet<Mantenimientos> Mantenimientos { get; set; }
    public DbSet<DetalleMantenimientos> DetalleMantenimientos { get; set; }
    public DbSet<PerdidasLlaves> PerdidasLlaves { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Relaciones sin eliminación en cascada
        modelBuilder.Entity<Asignaciones>()
            .HasOne(a => a.Estudiante)
            .WithMany(e => e.Asignaciones)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Asignaciones>()
            .HasOne(a => a.Casillero)
            .WithMany(c => c.Asignaciones)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Asignaciones>()
            .HasOne(a => a.Solicitud)
            .WithOne(s => s.Asignaciones)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Asignaciones>()
            .HasOne(a => a.Llave)
            .WithMany(l => l.Asignaciones)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Solicitudes>()
            .HasOne(s => s.Estudiante)
            .WithMany(e => e.Solicitudes)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Solicitudes>()
            .HasOne(s => s.Casillero)
            .WithMany(c => c.Solicitudes)
            .OnDelete(DeleteBehavior.NoAction);

        // Relaciones especiales
        modelBuilder.Entity<DetalleInspecciones>()
            .HasOne(d => d.Casillero)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Inspecciones>()
            .HasOne(i => i.Responsable)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);

        // Enums almacenados como texto
        modelBuilder.Entity<Inspecciones>()
            .Property(i => i.Estado)
            .HasConversion<string>()
            .HasMaxLength(20);

        modelBuilder.Entity<DetalleInspecciones>()
            .Property(d => d.Condicion)
            .HasConversion<string>()
            .HasMaxLength(30);

        //Mantenimientos
        modelBuilder.Entity<Mantenimientos>(entity =>
        {
            entity.HasOne(m => m.Inspeccion)
                .WithMany()
                .HasForeignKey(m => m.InspeccionId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(m => m.UsuarioResponsable)
                .WithMany()
                .HasForeignKey(m => m.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(m => m.Detalles)
                .WithOne(d => d.Mantenimiento)
                .HasForeignKey(d => d.MantenimientoId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<DetalleMantenimientos>(entity =>
        {
            entity.HasOne(d => d.Casillero)
                .WithMany()
                .HasForeignKey(d => d.CasilleroId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.DetalleInspeccion)
                .WithMany()
                .HasForeignKey(d => d.DetalleInspeccionId)
                .OnDelete(DeleteBehavior.SetNull);
        });


        modelBuilder.Entity<PerdidasLlaves>(entity =>
        {
            entity.HasIndex(p => p.AsignacionId)
                .IsUnique();

            entity.HasIndex(p => p.OrigenId)
                .IsUnique();

            entity.HasIndex(p => new
            {
                p.EstudianteId,
                p.NumeroPerdida
            }).IsUnique();

            entity.HasOne(p => p.Asignacion)
                .WithMany()
                .HasForeignKey(p => p.AsignacionId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(p => p.Estudiante)
                .WithMany()
                .HasForeignKey(p => p.EstudianteId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(p => p.Llave)
                .WithMany()
                .HasForeignKey(p => p.LlaveId)
                .OnDelete(DeleteBehavior.NoAction);
        });

    }
}

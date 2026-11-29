using Microsoft.EntityFrameworkCore;
using Registro.API.Models;

namespace Registro.API.Data;

public class RegistroDbContext : DbContext
{
    public RegistroDbContext(
        DbContextOptions<RegistroDbContext> options)
        : base(options)
    {
    }

    public DbSet<Penalizacion> Penalizaciones =>
        Set<Penalizacion>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Penalizacion>(entity =>
        {
            entity.HasKey(p => p.Id);

            entity.HasIndex(p => p.OrigenId)
                .IsUnique();

            entity.HasIndex(p => p.Matricula);

            entity.Property(p => p.Monto)
                .HasPrecision(18, 2);

            entity.Property(p => p.Estado)
                .HasConversion<string>()
                .HasMaxLength(20);
        });
    }
}
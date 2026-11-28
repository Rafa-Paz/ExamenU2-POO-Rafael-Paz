using Microsoft.EntityFrameworkCore;
using CalculadoraRPN.Entities;

namespace CalculadoraRPN.Database;

public class CalculadoraDbContext : DbContext
{
    public CalculadoraDbContext(
        DbContextOptions<CalculadoraDbContext> options)
        : base(options)
    {
    }

    public DbSet<OperacionEntity> Operaciones
        => Set<OperacionEntity>();

    public DbSet<PasoEntity> Pasos
        => Set<PasoEntity>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<OperacionEntity>()
            .ToTable("Operaciones");

        modelBuilder.Entity<PasoEntity>()
            .ToTable("Pasos");

        modelBuilder.Entity<OperacionEntity>()
            .HasMany(o => o.Pasos)
            .WithOne(p => p.Operacion)
            .HasForeignKey(p => p.OperacionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
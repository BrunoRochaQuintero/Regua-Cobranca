using Microsoft.EntityFrameworkCore;
using ReguaCobranca.Api.Models;

namespace ReguaCobranca.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Titulo> Titulos => Set<Titulo>();
    public DbSet<HistoricoAcionamento> HistoricosAcionamento => Set<HistoricoAcionamento>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Titulo>()
            .Property(t => t.ValorOriginal)
            .HasPrecision(18, 2);

        modelBuilder.Entity<HistoricoAcionamento>()
            .Property(h => h.PropostaSimulada)
            .HasPrecision(18, 2);
    }
}
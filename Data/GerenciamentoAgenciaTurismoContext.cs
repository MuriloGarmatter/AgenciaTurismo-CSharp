using Microsoft.EntityFrameworkCore;
using GerenciamentoAgenciaTurismo.Models;

namespace GerenciamentoAgenciaTurismo.Data
{
    public class GerenciamentoAgenciaTurismoContext : DbContext
    {
        public GerenciamentoAgenciaTurismoContext(DbContextOptions<GerenciamentoAgenciaTurismoContext> options)
            : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Reserva> Reservas { get; set; }
        public DbSet<PacoteTuristico> PacotesTuristicos { get; set; }
        public DbSet<CidadeDestino> CidadesDestino { get; set; }
        public DbSet<PaisDestino> PaisesDestino { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Reserva>()
                .HasOne(r => r.Cliente)
                .WithMany(c => c.Reservas)
                .HasForeignKey(r => r.ClienteId);

            modelBuilder.Entity<Reserva>()
                .HasOne(r => r.PacoteTuristico)
                .WithMany(p => p.Reservas) 
                .HasForeignKey(r => r.PacoteTuristicoId); 

            modelBuilder.Entity<CidadeDestino>()
                .HasOne(c => c.Pais)
                .WithMany()
                .HasForeignKey(c => c.PaisDestinoId);

            modelBuilder.Entity<PacoteTuristico>()
                .HasMany(p => p.CidadesDestino)
                .WithMany();
        }
    }
}
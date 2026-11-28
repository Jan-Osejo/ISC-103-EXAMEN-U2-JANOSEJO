using Microsoft.EntityFrameworkCore;
using CalculadoraRpn.API.Entities;

namespace CalculadoraRpn.API.Database
{
    public class CalculadoraDbContext : DbContext
    {
        public CalculadoraDbContext(DbContextOptions<CalculadoraDbContext> options) : base(options) { }

        public DbSet<OperacionEntity> Operaciones { get; set; }
        public DbSet<PasoEntity> Pasos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PasoEntity>()
                .HasOne(paso => paso.Operacion)
                .WithMany(operacion => operacion.Pasos)
                .HasForeignKey(paso => paso.OperacionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

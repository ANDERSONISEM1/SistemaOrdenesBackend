using Microsoft.EntityFrameworkCore;
using BackendAPI.Models;

namespace BackendAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Orden> Ordenes { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<DetalleOrden> DetallesOrden { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Cliente>().ToTable("cliente");
            modelBuilder.Entity<Orden>().ToTable("orden");
            modelBuilder.Entity<Producto>().ToTable("producto");
            modelBuilder.Entity<DetalleOrden>().ToTable("detalleorden");

            modelBuilder.Entity<DetalleOrden>()
                .Property(d => d.PrecioUnitario).HasColumnType("decimal(18,2)");

            modelBuilder.Entity<DetalleOrden>()
                .Property(d => d.Subtotal).HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Orden>()
                .Property(o => o.Total).HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Producto>()
                .Property(p => p.PrecioUnitario).HasColumnType("decimal(18,2)");
        }
    }
}

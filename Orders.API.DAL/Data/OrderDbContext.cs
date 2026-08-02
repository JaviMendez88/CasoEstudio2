using Orders.API.DAL.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Orders.API.DAL.Data;

public partial class OrderDbContext : DbContext
{
    public OrderDbContext()
    {
    }

    public OrderDbContext(DbContextOptions<OrderDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Orden> Ordenes { get; set; }

    public virtual DbSet<DetalleOrden> DetalleOrdenes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Orden>(entity =>
        {
            entity.ToTable("Ordenes");
            entity.HasKey(e => e.IdOrden);
        });

        modelBuilder.Entity<DetalleOrden>(entity =>
        {
            entity.ToTable("DetalleOrden");
            entity.HasKey(e => e.IdDetalle);

            entity.HasOne<Orden>()
                  .WithMany()
                  .HasForeignKey(e => e.IdOrden);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
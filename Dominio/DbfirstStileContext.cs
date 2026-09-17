using Microsoft.EntityFrameworkCore;
using Infraestructura.DAL.Entidades;


namespace Infraestructura.DAL;

public partial class DbfirstStileContext : DbContext
{
    public DbfirstStileContext()
    {
    }

    public DbfirstStileContext(DbContextOptions<DbfirstStileContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Producto> Productos { get; set; }

    public virtual DbSet<SolicitudCompra> SolicitudCompras { get; set; }

    public virtual DbSet<SolicitudCompraDetalle> SolicitudCompraDetalles { get; set; }


    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=RB-JOS\\SQLEXPRESS;Database=DBFirstStile;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("PK_CodigoConsecutivo");

            entity.HasIndex(e => e.Codigo, "UQ__Producto__40F9A206ACF5A9B1").IsUnique();

            entity.Property(e => e.Codigo).HasColumnName("codigo");
            entity.Property(e => e.Activo).HasColumnName("activo");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("descripcion");
            entity.Property(e => e.PrecioReferencia)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("precioReferencia");
        });

        modelBuilder.Entity<SolicitudCompra>(entity =>
        {
            entity.HasKey(e => e.Folio).HasName("PK_SolicitudConsecutivo");

            entity.ToTable("SolicitudCompra");

            entity.HasIndex(e => e.Folio, "UQ__Solicitu__E8F12C9F8A373A7B").IsUnique();

            entity.Property(e => e.Folio).HasColumnName("folio");
            entity.Property(e => e.Estado).HasColumnName("estado");
            entity.Property(e => e.Fecha)
                .HasColumnType("datetime")
                .HasColumnName("fecha");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("observaciones");
            entity.Property(e => e.Solicitante)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("solicitante");
            entity.Property(e => e.Total)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("total");
        });

        modelBuilder.Entity<SolicitudCompraDetalle>(entity =>
        {
            entity.HasKey(e => new { e.Solicitud, e.Producto }).HasName("PK_SolicitudProducto");

            entity.ToTable("SolicitudCompraDetalle");

            entity.Property(e => e.Solicitud).HasColumnName("solicitud");
            entity.Property(e => e.Producto).HasColumnName("producto");
            entity.Property(e => e.Cantidad).HasColumnName("cantidad");
            entity.Property(e => e.Precio)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("precio");
            entity.Property(e => e.Subtotal)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("subtotal");

            entity.HasOne(d => d.ProductoNavigation).WithMany(p => p.SolicitudCompraDetalles)
                .HasForeignKey(d => d.Producto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProductosCodigo");

            entity.HasOne(d => d.SolicitudNavigation).WithMany(p => p.SolicitudCompraDetalles)
                .HasForeignKey(d => d.Solicitud)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SolicituComprafolio");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

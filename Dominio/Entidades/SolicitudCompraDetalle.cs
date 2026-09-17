namespace Infraestructura.DAL.Entidades;

public partial class SolicitudCompraDetalle
{
    public int Solicitud { get; set; }

    public int Producto { get; set; }

    public int Cantidad { get; set; }

    public decimal Precio { get; set; }

    public decimal Subtotal { get; set; }

    public virtual Producto ProductoNavigation { get; set; } = null!;

    public virtual SolicitudCompra SolicitudNavigation { get; set; } = null!;
}

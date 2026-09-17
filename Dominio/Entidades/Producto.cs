namespace Infraestructura.DAL.Entidades;

public partial class Producto
{
    public int Codigo { get; set; }

    public string Descripcion { get; set; } = null!;

    public decimal PrecioReferencia { get; set; }

    public short Activo { get; set; }

    public virtual ICollection<SolicitudCompraDetalle> SolicitudCompraDetalles { get; set; } = new List<SolicitudCompraDetalle>();
}

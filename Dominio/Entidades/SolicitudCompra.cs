namespace Infraestructura.DAL.Entidades;

public partial class SolicitudCompra
{
    public int Folio { get; set; }

    public string? Solicitante { get; set; }

    public DateTime Fecha { get; set; }

    public int Estado { get; set; }

    public string? Observaciones { get; set; }

    public decimal Total { get; set; }

    public virtual ICollection<SolicitudCompraDetalle> SolicitudCompraDetalles { get; set; } = new List<SolicitudCompraDetalle>();
}

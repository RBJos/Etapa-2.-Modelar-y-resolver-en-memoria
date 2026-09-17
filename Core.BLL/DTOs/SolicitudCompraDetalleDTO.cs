using System;
using System.Collections.Generic;
using System.Text;

namespace Core.BLL.DTOs
{
    public class SolicitudCompraDetalleDTO
    {
        public int CodigoDTO { get; set; }
        public int CantidadDTO { get; set; }
        public decimal PrecioDTO { get; set; }
        public decimal SubtotalDTO { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Core.BLL.DTOs
{
    public class SolicitudCompraResponseDTO
    {
        public int FolioDTO { get; set; }

        public string? SolicitanteDTO { get; set; }

        public DateTime FechaDTO { get; set; }

        public int EstadoDTO { get; set; }

        public string? ObservacionesDTO { get; set; }

        public decimal TotalDTO { get; set; }

        public List<SolicitudCompraDetalleDTO>? detallesDTO { get; set; } 
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Core.BLL.DTOs
{
    public class SolicitudCompraRequestDTO
    {
        public int FolioDTO { get; set; } = 0;
        public string SolicitanteDTO { get; set; } = string.Empty;
        public string ObservacionesDTO { get; set; } = string.Empty;
        public List<SolicitudCompraDetalleDTO> DetallesDTO { get; set; } 
    }
}

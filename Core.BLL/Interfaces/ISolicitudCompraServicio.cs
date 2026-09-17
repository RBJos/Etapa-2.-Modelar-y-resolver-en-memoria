using Core.BLL.DTOs;
using Infraestructura.DAL.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.BLL.Interfaces
{
    public interface ISolicitudCompraServicio
    {
        public Task<bool> CrearSoliciutCompra(SolicitudCompraRequestDTO request);
    }
}

using Infraestructura.DAL.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.BLL.Interfaces
{
    public interface IProductoServicio
    {
        public Producto ObtenerProductoPorId(int codigo);
    }
}

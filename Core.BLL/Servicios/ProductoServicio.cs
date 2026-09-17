using Core.BLL.Interfaces;
using Infraestructura.DAL;
using Infraestructura.DAL.Entidades;
using System.Data;
using System.Data.SqlTypes;

namespace Core.BLL.Servicios
{
    public class ProductoServicio : IProductoServicio
    {
        private readonly DbfirstStileContext _context;
        public ProductoServicio(DbfirstStileContext context) => _context = context;
        public Producto ObtenerProductoPorId(int codigo)
        {
            return _context.Productos.Find(codigo);
        }
    }
}

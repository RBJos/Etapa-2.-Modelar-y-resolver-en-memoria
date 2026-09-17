using Core.BLL.DTOs;
using Core.BLL.Enums;
using Core.BLL.Interfaces;
using Infraestructura.DAL;
using Infraestructura.DAL.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Core.BLL.Servicios
{
    public class SolicitudCompraServicio : ISolicitudCompraServicio
    {
        private readonly DbfirstStileContext _context;
        public SolicitudCompraServicio (DbfirstStileContext context)
        {
            _context = context;
        }
        public async Task<bool> CrearSoliciutCompra(SolicitudCompraRequestDTO request)//Obtengo solo los datos que se necesitan para crear la Solicitud
        {
            //Buscamos si se cuenta con productos duplicados para sumar sus cantidades y agregar solo un producto si es que en la UI no se bloquea esta parte
            var detallesAgrupados = request.DetallesDTO
                .GroupBy(d => d.CodigoDTO)
                .Select(g => new SolicitudCompraDetalleDTO
                {
                    CodigoDTO = g.Key,
                    CantidadDTO = g.Sum(d => d.CantidadDTO)
                })
                .ToList();

            var codigosEnviados = detallesAgrupados.Select(d => d.CodigoDTO);//Sacamos los productos enviados sin repetidos
            //Revisamos los datos de los codigos enviado en la solicitud en la base de datos para tomar los datos correctos de cada producto.
            var codigoCatalogoBD = await _context.Productos.Where(p => codigosEnviados.Contains(p.Codigo)).ToDictionaryAsync(p => p.Codigo);

            //Creamos la solicitud
            SolicitudCompra solicitudRequest = new SolicitudCompra
            {
                Solicitante = request.SolicitanteDTO,
                Fecha = DateTime.Now, //Nace con la fecha en que se va a registrar
                Estado = (int)EstadoSolicitud.Borrador,//Nace como borrador
                Observaciones = request.ObservacionesDTO,
                SolicitudCompraDetalles = detallesAgrupados.Select(d =>
                {   //Sacamos el código de la lista que se va a agregar para poder tomar sus valores
                    Producto producto = codigoCatalogoBD[d.CodigoDTO];

                    return new SolicitudCompraDetalle
                    {
                        Producto = producto.Codigo,
                        Cantidad = d.CantidadDTO,
                        Precio = producto.PrecioReferencia,
                        Subtotal = d.CantidadDTO * producto.PrecioReferencia
                    };

                }).ToList()
            };
            //Calculamos el total en base a los subtoatles de los detalles.
            solicitudRequest.Total = solicitudRequest.SolicitudCompraDetalles.Sum(d => d.Subtotal);

            //Se cambia de estado para que lo inserte en la base de datos
           _context.SolicitudCompras.Add(solicitudRequest);

            //_context.ChangeTracker.DetectChanges();
            //Console.WriteLine(_context.ChangeTracker.DebugView.LongView);

            //Se guardan los cambios.
            await _context.SaveChangesAsync();
            return true;

        }

        public async Task<bool> ModificarSolicitudCompra(SolicitudCompraRequestDTO modificarRequest)
        {
            var SolicitudCompraConsultadaBD = await _context.SolicitudCompras.Include(s => s.SolicitudCompraDetalles).SingleAsync(s => s.Folio == modificarRequest.FolioDTO);

            if(SolicitudCompraConsultadaBD.Estado == (int)EstadoSolicitud.Enviado)
            {
                return false;
            }

            SolicitudCompraConsultadaBD.Solicitante = modificarRequest.SolicitanteDTO;
            SolicitudCompraConsultadaBD.Observaciones = modificarRequest.ObservacionesDTO;

            foreach (var detalle in SolicitudCompraConsultadaBD.SolicitudCompraDetalles.ToList())
            {
                if (!modificarRequest.DetallesDTO.Any(d => d.CodigoDTO == detalle.Producto))
                {
                    _context.SolicitudCompraDetalles.Remove(detalle);
                }
            }    
            foreach (var detalle in modificarRequest.DetallesDTO)
            {
                var detalleDB = SolicitudCompraConsultadaBD.SolicitudCompraDetalles.FirstOrDefault(p => p.Producto == detalle.CodigoDTO);

                if (detalleDB != null)
                {
                    detalleDB.Producto = detalle.CodigoDTO;
                    detalleDB.Cantidad = detalle.CantidadDTO;
                    detalleDB.Precio = detalle.PrecioDTO;
                    detalleDB.Subtotal = detalle.SubtotalDTO;
                }
                else
                {
                    SolicitudCompraConsultadaBD.SolicitudCompraDetalles.Add(new SolicitudCompraDetalle
                    {
                        Producto = detalle.CodigoDTO,
                        Cantidad = detalle.CantidadDTO,
                        Precio = detalle.PrecioDTO,
                        Subtotal = detalle.SubtotalDTO
                    });

                }

            }

            SolicitudCompraConsultadaBD.Total = SolicitudCompraConsultadaBD.SolicitudCompraDetalles.Sum(d => d.Subtotal);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<SolicitudCompraResponseDTO> ObtenerSolicituCompraPorFolio(int folioSolicitudRequest)
        {
            try
            {//Cargando una única entidad con singleAsync
                var SolicitudCompraConsultada = await _context.SolicitudCompras.Include(s => s.SolicitudCompraDetalles).SingleAsync(s => s.Folio == folioSolicitudRequest);

                var SolicitudCompraResponseDTO = new SolicitudCompraResponseDTO()
                {
                    FolioDTO = SolicitudCompraConsultada.Folio,
                    SolicitanteDTO = SolicitudCompraConsultada.Solicitante,
                    FechaDTO = SolicitudCompraConsultada.Fecha,
                    EstadoDTO = SolicitudCompraConsultada.Estado,
                    ObservacionesDTO = SolicitudCompraConsultada.Observaciones,
                    TotalDTO = SolicitudCompraConsultada.Total,
                    detallesDTO = SolicitudCompraConsultada.SolicitudCompraDetalles.Select(d =>
                    {
                        return new SolicitudCompraDetalleDTO()
                        {
                            CodigoDTO = d.Producto,
                            CantidadDTO = d.Cantidad,
                            PrecioDTO = d.Precio,
                            SubtotalDTO = d.Subtotal,
                        };
                    }).ToList()
                };

                return SolicitudCompraResponseDTO;

            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }

        }

        public async Task<bool> EnviarSolicitud(SolicitudCompraResponseDTO SolicitudRequest)
        {
            
            var SolicitudAEnviar = await _context.SolicitudCompras.FindAsync(SolicitudRequest.FolioDTO);
            if (SolicitudAEnviar == null) return false;

            SolicitudAEnviar.Estado = (int)EstadoSolicitud.Enviado;

            await _context.SaveChangesAsync();

            return true;
        }

    }
}

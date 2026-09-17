using Core.BLL.DTOs;
using Core.BLL.Servicios;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UIConsola;

public class Program
{
    public static async Task Main(string[] args)
    {
        var servicios = new ServiceCollection();

        servicios.AddDbContext<Infraestructura.DAL.DbfirstStileContext>();
     
        servicios.AddScoped<SolicitudCompraServicio>();
        servicios.AddScoped<ProductoServicio>();

        var provider = servicios.BuildServiceProvider();

        var servicioSolicitudes = provider.GetRequiredService<SolicitudCompraServicio>();
        var servicioProductos = provider.GetRequiredService<ProductoServicio>();

        
        //Crea una nueva solicitud de compra
        /*
        var request = new SolicitudCompraRequestDTO
        {
            SolicitanteDTO = "Juan Perez",
            ObservacionesDTO = "Compra fin de mes",
            DetallesDTO = new List<SolicitudCompraDetalleDTO> 
            { 
                new() { CodigoDTO = servicioProductos.ObtenerProductoPorId(1005).Codigo, CantidadDTO = 2, PrecioDTO = servicioProductos.ObtenerProductoPorId(1008).PrecioReferencia },
                new() { CodigoDTO = servicioProductos.ObtenerProductoPorId(1009).Codigo, CantidadDTO = 1, PrecioDTO = servicioProductos.ObtenerProductoPorId(1003).PrecioReferencia},
                //new() { CodigoDTO = servicioProductos.ObtenerProductoPorId(1005).Codigo, CantidadDTO = 4, PrecioDTO = servicioProductos.ObtenerProductoPorId(1005).PrecioReferencia},
            }
        };

        await servicioSolicitudes.CrearSoliciutCompra(request);
        */


        
        //Consulta una solicitud por folio
        
        var solicitudConsultada = await servicioSolicitudes.ObtenerSolicituCompraPorFolio(2);
        if(solicitudConsultada == null)
        {
            Console.WriteLine("Solicitud no existe.");
        }
        else
        {
            Console.WriteLine($"Folio Solicitud: {solicitudConsultada.FolioDTO}");
        }
        

        
        //Cambia el estado de una solicitud.
        /*
        await servicioSolicitudes.EnviarSolicitud(solicitudConsultada);
        */

        
        //Modifica una solicitud consultada.
        SolicitudCompraRequestDTO SolicitudAModificar = new SolicitudCompraRequestDTO();

        SolicitudAModificar.FolioDTO = solicitudConsultada.FolioDTO;
        SolicitudAModificar.SolicitanteDTO = "José Nini";
        SolicitudAModificar.ObservacionesDTO = solicitudConsultada.ObservacionesDTO;
        SolicitudAModificar.DetallesDTO = new List<SolicitudCompraDetalleDTO>();

        foreach(var detalle in solicitudConsultada.detallesDTO)
        {
            SolicitudAModificar.DetallesDTO.Add(detalle);
        }


        SolicitudAModificar.DetallesDTO.Add(new SolicitudCompraDetalleDTO
        {
            CodigoDTO = servicioProductos.ObtenerProductoPorId(1009).Codigo,
            CantidadDTO = 2,
            PrecioDTO = servicioProductos.ObtenerProductoPorId(1009).PrecioReferencia,
            SubtotalDTO = 2 * servicioProductos.ObtenerProductoPorId(1009).PrecioReferencia

        });

        SolicitudAModificar.DetallesDTO.Remove(SolicitudAModificar.DetallesDTO.FirstOrDefault(d => d.CodigoDTO == 1005));
       
        await servicioSolicitudes.ModificarSolicitudCompra(SolicitudAModificar);
    }
}


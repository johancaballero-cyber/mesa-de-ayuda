using MesaAyuda.Web.Models;
namespace MesaAyuda.Web.Services;
public interface ITicketService
{
    Task<List<Ticket>> ObtenerTodosAsync();
    Task<DetalleTicket> ObtenerDetalleAsync(int id);
    Task<List<Categoria>> ObtenerCategoriasAsync();
    Task GuardarCategoriaAsync(int id, string nombre);
    Task<int> CrearAsync(Ticket ticket);
    Task ActualizarAsync(Ticket ticket);
    Task<string> CambiarEstadoAsync(int id, string nuevo, string motivo);
    Task ComentarAsync(int id, string texto);
    Task EliminarAsync(int id);
}

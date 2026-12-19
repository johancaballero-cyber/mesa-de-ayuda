using MesaAyuda.Web.Models;
namespace MesaAyuda.Web.Services;
public interface ITicketService
{
    Task<List<Ticket>> ObtenerTodosAsync();
    Task<DetalleTicket> ObtenerDetalleAsync(int id);
    Task<List<Categoria>> ObtenerCategoriasAsync();
    Task GuardarCategoriaAsync(int id, string nombre);
    Task<List<Tecnico>> ObtenerTecnicosAsync();
    Task GuardarTecnicoAsync(int id, string nombre, string especialidad, bool activo);
    Task<int> CrearAsync(Ticket ticket);
    Task ActualizarAsync(Ticket ticket);
    Task AsignarAsync(int id, int? tecnicoId);
    Task<string> CambiarEstadoAsync(int id, string nuevo, string motivo);
    Task ComentarAsync(int id, string texto);
    Task EliminarAsync(int id);
}

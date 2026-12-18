namespace MesaAyuda.Web.Models;
public record Tecnico(int Id, string Nombre, string Especialidad, bool Activo);
public record CambioEstado(int Id, string Anterior, string Nuevo, string Motivo, DateTime Fecha);
public record Comentario(int Id, string Texto, DateTime Fecha);
public record DetalleTicket(Ticket Ticket, List<CambioEstado> Cambios, List<Comentario> Comentarios);
public static class OpcionesTicket
{
    public static readonly IReadOnlyList<string> Estados = Array.AsReadOnly(new[] { "Abierto", "En atención", "Cerrado" });
    public static readonly IReadOnlyList<string> Prioridades = Array.AsReadOnly(new[] { "Baja", "Media", "Alta" });
}

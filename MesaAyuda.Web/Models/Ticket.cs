namespace MesaAyuda.Web.Models;
public class Ticket
{
    public int Id { get; set; }
    public string Titulo { get; set; } = "";
    public string Descripcion { get; set; } = "";
    public int CategoriaId { get; set; }
    public string CategoriaNombre { get; set; } = "";
    public string Prioridad { get; set; } = "Media";
    public string Estado { get; set; } = "Abierto";
    public int? TecnicoId { get; set; }
    public string? TecnicoNombre { get; set; }
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaCierre { get; set; }
    public bool EstaCerrado => Estado == "Cerrado";
}

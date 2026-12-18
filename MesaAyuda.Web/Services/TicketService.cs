using MesaAyuda.Web.Models;
using MySqlConnector;

namespace MesaAyuda.Web.Services;

public class TicketService : ITicketService
{
    private readonly string _connectionString;

    public TicketService(IConfiguration configuration)
    {
        _connectionString = configuration
            .GetConnectionString("MySqlConnection")
            ?? throw new InvalidOperationException(
                "No se configuró la conexión a MySQL.");
    }

    public async Task<List<Ticket>> ObtenerTodosAsync()
    {
        var tickets = new List<Ticket>();

        await using var conexion =
            new MySqlConnection(_connectionString);

        await conexion.OpenAsync();

        const string sql = """
            SELECT t.id, t.titulo, t.descripcion,
                   t.categoria_id, c.nombre AS categoria_nombre,
                   t.prioridad, t.estado, t.fecha_creacion, t.fecha_cierre
            FROM tickets t
            INNER JOIN categorias c ON t.categoria_id = c.id
            ORDER BY t.id DESC;
            """;

        await using var comando = new MySqlCommand(sql, conexion);
        await using var lector = await comando.ExecuteReaderAsync();

        while (await lector.ReadAsync())
        {
            tickets.Add(new Ticket
            {
                Id = lector.GetInt32("id"),
                Titulo = lector.GetString("titulo"),
                Descripcion = lector.GetString("descripcion"),
                CategoriaId = lector.GetInt32("categoria_id"),
                CategoriaNombre = lector.GetString("categoria_nombre"),
                Prioridad = lector.GetString("prioridad"),
                Estado = lector.GetString("estado"),
                FechaCreacion = lector.GetDateTime("fecha_creacion"),
                FechaCierre = lector.IsDBNull(
                    lector.GetOrdinal("fecha_cierre"))
                    ? null
                    : lector.GetDateTime("fecha_cierre")
            });
        }

        return tickets;
    }

    public async Task<Ticket?> ObtenerPorIdAsync(int id)
    {
        await using var conexion =
            new MySqlConnection(_connectionString);

        await conexion.OpenAsync();

        const string sql = """
            SELECT t.id, t.titulo, t.descripcion,
                   t.categoria_id, c.nombre AS categoria_nombre,
                   t.prioridad, t.estado, t.fecha_creacion, t.fecha_cierre
            FROM tickets t
            INNER JOIN categorias c ON t.categoria_id = c.id
            WHERE t.id = @id;
            """;

        await using var comando = new MySqlCommand(sql, conexion);
        comando.Parameters.AddWithValue("@id", id);

        await using var lector = await comando.ExecuteReaderAsync();

        if (!await lector.ReadAsync())
        {
            return null;
        }

        return new Ticket
        {
            Id = lector.GetInt32("id"),
            Titulo = lector.GetString("titulo"),
            Descripcion = lector.GetString("descripcion"),
            CategoriaId = lector.GetInt32("categoria_id"),
            CategoriaNombre = lector.GetString("categoria_nombre"),
                Prioridad = lector.GetString("prioridad"),
            Estado = lector.GetString("estado"),
            FechaCreacion = lector.GetDateTime("fecha_creacion"),
            FechaCierre = lector.IsDBNull(
                lector.GetOrdinal("fecha_cierre"))
                ? null
                : lector.GetDateTime("fecha_cierre")
        };
    }

    public async Task<List<Categoria>> ObtenerCategoriasAsync()
    {
        var categorias = new List<Categoria>();

        await using var conexion =
            new MySqlConnection(_connectionString);

        await conexion.OpenAsync();

        const string sql =
            "SELECT id, nombre FROM categorias ORDER BY nombre;";

        await using var comando = new MySqlCommand(sql, conexion);
        await using var lector = await comando.ExecuteReaderAsync();

        while (await lector.ReadAsync())
        {
            categorias.Add(new Categoria
            {
                Id = lector.GetInt32("id"),
                Nombre = lector.GetString("nombre")
            });
        }

        return categorias;
    }

    public async Task GuardarCategoriaAsync(int id, string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre) || nombre.Trim().Length > 100)
            throw new ArgumentException("Ingrese un nombre de categoría válido (máximo 100 caracteres).");
        await using var conexion = new MySqlConnection(_connectionString);
        await conexion.OpenAsync();
        const string insertar = "INSERT INTO categorias(nombre) VALUES(@nombre)";
        const string actualizar = "UPDATE categorias SET nombre=@nombre WHERE id=@id";
        await using var comando = new MySqlCommand(id == 0 ? insertar : actualizar, conexion);
        comando.Parameters.AddWithValue("@nombre", nombre.Trim());
        if (id != 0) comando.Parameters.AddWithValue("@id", id);
        try
        {
            var filas = await comando.ExecuteNonQueryAsync();
            if (id != 0 && filas == 0 && !await CategoriaExisteAsync(conexion, id))
                throw new ArgumentException("La categoría ya no existe.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            throw new ArgumentException("Ya existe una categoría con ese nombre.");
        }
    }

    private static void Validar(Ticket ticket)
    {
        if (string.IsNullOrWhiteSpace(ticket.Titulo))
            throw new ArgumentException("El título no puede estar vacío.");

        if (ticket.Titulo.Trim().Length > 150)
            throw new ArgumentException(
                "El título no puede superar los 150 caracteres.");

        if (string.IsNullOrWhiteSpace(ticket.Descripcion))
            throw new ArgumentException(
                "La descripción no puede estar vacía.");
        if (ticket.Descripcion.Trim().Length > 4000)
            throw new ArgumentException("La descripción no puede superar los 4000 caracteres.");
        if (!OpcionesTicket.Prioridades.Contains(ticket.Prioridad))
            throw new ArgumentException("Seleccione una prioridad válida.");
    }

    private static async Task<bool> CategoriaExisteAsync(
        MySqlConnection conexion, int categoriaId)
    {
        const string sql =
            "SELECT COUNT(*) FROM categorias WHERE id = @id;";

        await using var comando = new MySqlCommand(sql, conexion);
        comando.Parameters.AddWithValue("@id", categoriaId);

        var total = Convert.ToInt32(await comando.ExecuteScalarAsync());
        return total > 0;
    }

    public async Task<int> CrearAsync(Ticket ticket)
    {
        Validar(ticket);

        await using var conexion =
            new MySqlConnection(_connectionString);

        await conexion.OpenAsync();

        if (!await CategoriaExisteAsync(conexion, ticket.CategoriaId))
            throw new ArgumentException("La categoría seleccionada no existe.");

        const string sql = """
            INSERT INTO tickets (titulo, descripcion, categoria_id, prioridad, estado)
            VALUES (@titulo, @descripcion, @categoriaId, @prioridad, 'Abierto');
            SELECT LAST_INSERT_ID();
            """;

        await using var comando = new MySqlCommand(sql, conexion);
        comando.Parameters.AddWithValue("@titulo", ticket.Titulo.Trim());
        comando.Parameters.AddWithValue(
            "@descripcion", ticket.Descripcion.Trim());
        comando.Parameters.AddWithValue("@categoriaId", ticket.CategoriaId);
        comando.Parameters.AddWithValue("@prioridad", ticket.Prioridad);

        return Convert.ToInt32(await comando.ExecuteScalarAsync());
    }

    public async Task<bool> ActualizarAsync(Ticket ticket)
    {
        Validar(ticket);

        await using var conexion =
            new MySqlConnection(_connectionString);

        await conexion.OpenAsync();

        if (!await CategoriaExisteAsync(conexion, ticket.CategoriaId))
            throw new ArgumentException("La categoría seleccionada no existe.");

        const string sql = """
            UPDATE tickets
            SET titulo = @titulo,
                descripcion = @descripcion,
                categoria_id = @categoriaId,
                prioridad = @prioridad
            WHERE id = @id AND estado <> 'Cerrado';
            """;

        await using var comando = new MySqlCommand(sql, conexion);
        comando.Parameters.AddWithValue("@titulo", ticket.Titulo.Trim());
        comando.Parameters.AddWithValue(
            "@descripcion", ticket.Descripcion.Trim());
        comando.Parameters.AddWithValue("@categoriaId", ticket.CategoriaId);
        comando.Parameters.AddWithValue("@prioridad", ticket.Prioridad);
        comando.Parameters.AddWithValue("@id", ticket.Id);

        // Se usa "Found rows" implícito: si los valores no cambian MySqlConnector
        // reporta 0 filas, por eso se verifica la existencia aparte.
        var filas = await comando.ExecuteNonQueryAsync();
        if (filas > 0) return true;

        const string existe = "SELECT COUNT(*) FROM tickets WHERE id = @id AND estado <> 'Cerrado';";
        await using var consulta = new MySqlCommand(existe, conexion);
        consulta.Parameters.AddWithValue("@id", ticket.Id);
        return Convert.ToInt32(await consulta.ExecuteScalarAsync()) > 0;
    }

    // El cierre se integra en el siguiente PR con motivo e historial obligatorio.
    public Task<bool> CerrarAsync(int id) =>
        Task.FromException<bool>(new ArgumentException("El cierre requiere el nuevo flujo de seguimiento."));

    public async Task<bool> EliminarAsync(int id)
    {
        await using var conexion =
            new MySqlConnection(_connectionString);

        await conexion.OpenAsync();

        const string sql = "DELETE FROM tickets WHERE id = @id;";

        await using var comando = new MySqlCommand(sql, conexion);
        comando.Parameters.AddWithValue("@id", id);

        try
        {
            return await comando.ExecuteNonQueryAsync() > 0;
        }
        catch (MySqlException ex) when (ex.Number == 1451)
        {
            throw new ArgumentException("El ticket se conserva para mantener su seguimiento.");
        }
    }
}

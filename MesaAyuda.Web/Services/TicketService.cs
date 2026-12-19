using MesaAyuda.Web.Models;
using MySqlConnector;
namespace MesaAyuda.Web.Services;

// Acceso a datos y reglas de negocio; la interfaz no escribe SQL.
public class TicketService(IConfiguration configuration) : ITicketService
{
    private readonly string cadena = configuration.GetConnectionString("MySqlConnection")
        ?? throw new InvalidOperationException("Configure la conexión MySQL.");
    private async Task<MySqlConnection> AbrirAsync()
    {
        var c = new MySqlConnection(cadena);
        try { await c.OpenAsync(); return c; }
        catch { await c.DisposeAsync(); throw; }
    }
    private static MySqlCommand Cmd(MySqlConnection c, MySqlTransaction? tx, string sql, params (string, object?)[] args)
    {
        var cmd = new MySqlCommand(sql, c, tx);
        foreach (var (nombre, valor) in args) cmd.Parameters.AddWithValue(nombre, valor ?? DBNull.Value);
        return cmd;
    }
    private static async Task<int> Ejecutar(MySqlConnection c, MySqlTransaction? tx, string sql, params (string, object?)[] args)
    {
        await using var cmd = Cmd(c, tx, sql, args);
        return await cmd.ExecuteNonQueryAsync();
    }
    private static async Task<object?> Escalar(MySqlConnection c, MySqlTransaction? tx, string sql, params (string, object?)[] args)
    {
        await using var cmd = Cmd(c, tx, sql, args);
        return await cmd.ExecuteScalarAsync();
    }
    private static async Task<List<T>> Leer<T>(MySqlConnection c, MySqlTransaction? tx, string sql, Func<MySqlDataReader,T> convertir, params (string, object?)[] args)
    {
        await using var cmd = Cmd(c, tx, sql, args);
        await using var r = await cmd.ExecuteReaderAsync();
        var lista = new List<T>();
        while (await r.ReadAsync()) lista.Add(convertir(r));
        return lista;
    }
    private static string Texto(string valor, string campo, int max)
    {
        if (string.IsNullOrWhiteSpace(valor)) throw new ArgumentException($"{campo} no puede estar vacío.");
        valor = valor.Trim();
        if (valor.Length > max) throw new ArgumentException($"{campo}: máximo {max} caracteres.");
        return valor;
    }
    private const string Consulta = """
        SELECT t.id,t.titulo,t.descripcion,t.categoria_id,c.nombre,t.prioridad,t.estado,
               t.tecnico_id,n.nombre,t.fecha_creacion,t.fecha_cierre
        FROM tickets t JOIN categorias c ON c.id=t.categoria_id LEFT JOIN tecnicos n ON n.id=t.tecnico_id
        """;
    private static Ticket Mapear(MySqlDataReader r) => new()
    {
        Id=r.GetInt32(0), Titulo=r.GetString(1), Descripcion=r.GetString(2), CategoriaId=r.GetInt32(3),
        CategoriaNombre=r.GetString(4), Prioridad=r.GetString(5), Estado=r.GetString(6),
        TecnicoId=r.IsDBNull(7)?null:r.GetInt32(7), TecnicoNombre=r.IsDBNull(8)?null:r.GetString(8),
        FechaCreacion=r.GetDateTime(9), FechaCierre=r.IsDBNull(10)?null:r.GetDateTime(10)
    };
    public async Task<List<Ticket>> ObtenerTodosAsync()
    {
        await using var c=await AbrirAsync();
        return await Leer(c,null,Consulta+" ORDER BY t.id DESC",Mapear);
    }
    public async Task<DetalleTicket> ObtenerDetalleAsync(int id)
    {
        await using var c=await AbrirAsync();
        await using var tx=await c.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead);
        var t=(await Leer(c,tx,Consulta+" WHERE t.id=@id",Mapear,("@id",id))).SingleOrDefault()
            ?? throw new ArgumentException("El ticket no existe.");
        var cambios=await Leer(c,tx,"SELECT id,estado_anterior,estado_nuevo,motivo,fecha FROM cambios_estado WHERE ticket_id=@id ORDER BY fecha,id",
            r=>new CambioEstado(r.GetInt32(0),r.GetString(1),r.GetString(2),r.GetString(3),r.GetDateTime(4)),("@id",id));
        var comentarios=await Leer(c,tx,"SELECT id,texto,fecha FROM comentarios WHERE ticket_id=@id ORDER BY fecha,id",
            r=>new Comentario(r.GetInt32(0),r.GetString(1),r.GetDateTime(2)),("@id",id));
        await tx.CommitAsync(); return new(t,cambios,comentarios);
    }
    public async Task<List<Categoria>> ObtenerCategoriasAsync()
    {
        await using var c=await AbrirAsync();
        return await Leer(c,null,"SELECT id,nombre FROM categorias ORDER BY nombre,id",r=>new Categoria { Id=r.GetInt32(0),Nombre=r.GetString(1) });
    }
    public async Task GuardarCategoriaAsync(int id,string nombre)
    {
        nombre=Texto(nombre,"Nombre",100);
        await using var c=await AbrirAsync();
        try
        {
            if(id==0) await Ejecutar(c,null,"INSERT INTO categorias(nombre) VALUES(@n)",("@n",nombre));
            else if(await Ejecutar(c,null,"UPDATE categorias SET nombre=@n WHERE id=@id",("@n",nombre),("@id",id))==0 &&
                Convert.ToInt32(await Escalar(c,null,"SELECT COUNT(*) FROM categorias WHERE id=@id",("@id",id)))==0)
                throw new ArgumentException("La categoría no existe.");
        }
        catch(MySqlException e) when(e.Number==1062) { throw new ArgumentException("Ya existe una categoría con ese nombre."); }
    }
    public async Task<List<Tecnico>> ObtenerTecnicosAsync()
    {
        await using var c=await AbrirAsync();
        return await Leer(c,null,"SELECT id,nombre,especialidad,activo FROM tecnicos ORDER BY nombre,id",r=>new Tecnico(r.GetInt32(0),r.GetString(1),r.GetString(2),r.GetBoolean(3)));
    }
    public async Task GuardarTecnicoAsync(int id,string nombre,string especialidad,bool activo)
    {
        nombre=Texto(nombre,"Nombre",100); especialidad=Texto(especialidad,"Especialidad",100);
        await using var c=await AbrirAsync();
        if(id==0) await Ejecutar(c,null,"INSERT INTO tecnicos(nombre,especialidad,activo) VALUES(@n,@e,@a)",("@n",nombre),("@e",especialidad),("@a",activo));
        else if(await Ejecutar(c,null,"UPDATE tecnicos SET nombre=@n,especialidad=@e,activo=@a WHERE id=@id",("@n",nombre),("@e",especialidad),("@a",activo),("@id",id))==0 &&
            Convert.ToInt32(await Escalar(c,null,"SELECT COUNT(*) FROM tecnicos WHERE id=@id",("@id",id)))==0)
            throw new ArgumentException("El técnico no existe.");
    }
    private static void Validar(Ticket t)
    {
        t.Titulo=Texto(t.Titulo,"Título",150); t.Descripcion=Texto(t.Descripcion,"Descripción",4000);
        if(!OpcionesTicket.Prioridades.Contains(t.Prioridad)) throw new ArgumentException("Seleccione una prioridad válida.");
    }
    private static async Task ValidarCategoria(MySqlConnection c, MySqlTransaction? tx,int id)
    {
        if(Convert.ToInt32(await Escalar(c,tx,"SELECT COUNT(*) FROM categorias WHERE id=@id",("@id",id)))==0)
            throw new ArgumentException("Seleccione una categoría válida.");
    }
    // Todas las mutaciones del ticket bloquean su fila hasta completar la transacción.
    private static async Task<(string Estado,int? Tecnico,DateTime Creacion)> Bloquear(MySqlConnection c,MySqlTransaction tx,int id)
    {
        var filas=await Leer(c,tx,"SELECT estado,tecnico_id,fecha_creacion FROM tickets WHERE id=@id FOR UPDATE",
            r=>(r.GetString(0),r.IsDBNull(1)?(int?)null:r.GetInt32(1),r.GetDateTime(2)),("@id",id));
        if(filas.Count==0) throw new ArgumentException("El ticket no existe.");
        return filas[0];
    }
    private static void Pendiente(string estado)
    {
        if(estado=="Cerrado") throw new ArgumentException("Reabra el ticket antes de editarlo o cambiar su responsable.");
    }
    private static async Task<bool> Activo(MySqlConnection c,MySqlTransaction tx,int? id)
    {
        if(id is null) return false;
        var a=await Escalar(c,tx,"SELECT activo FROM tecnicos WHERE id=@id FOR UPDATE",("@id",id));
        return a!=null && a!=DBNull.Value && Convert.ToBoolean(a);
    }
    public async Task<int> CrearAsync(Ticket t)
    {
        Validar(t); await using var c=await AbrirAsync();
        await ValidarCategoria(c,null,t.CategoriaId);
        await using var cmd=Cmd(c,null,"INSERT INTO tickets(titulo,descripcion,categoria_id,prioridad) VALUES(@t,@d,@c,@p)",("@t",t.Titulo),("@d",t.Descripcion),("@c",t.CategoriaId),("@p",t.Prioridad));
        await cmd.ExecuteNonQueryAsync(); return checked((int)cmd.LastInsertedId);
    }
    public async Task ActualizarAsync(Ticket t)
    {
        Validar(t); await using var c=await AbrirAsync(); await using var tx=await c.BeginTransactionAsync();
        var actual=await Bloquear(c,tx,t.Id); Pendiente(actual.Estado); await ValidarCategoria(c,tx,t.CategoriaId);
        await Ejecutar(c,tx,"UPDATE tickets SET titulo=@t,descripcion=@d,categoria_id=@c,prioridad=@p WHERE id=@id",("@t",t.Titulo),("@d",t.Descripcion),("@c",t.CategoriaId),("@p",t.Prioridad),("@id",t.Id));
        await tx.CommitAsync();
    }
    public async Task AsignarAsync(int id,int? tecnicoId)
    {
        await using var c=await AbrirAsync(); await using var tx=await c.BeginTransactionAsync();
        var actual=await Bloquear(c,tx,id); Pendiente(actual.Estado);
        if(tecnicoId!=actual.Tecnico && tecnicoId!=null && !await Activo(c,tx,tecnicoId))
            throw new ArgumentException("Solo puede asignar un técnico activo.");
        await Ejecutar(c,tx,"UPDATE tickets SET tecnico_id=@n WHERE id=@id",("@n",tecnicoId),("@id",id));
        await tx.CommitAsync();
    }
    public async Task<string> CambiarEstadoAsync(int id,string nuevo,string motivo)
    {
        motivo=Texto(motivo,"Motivo o resolución",4000);
        if(!OpcionesTicket.Estados.Contains(nuevo)) throw new ArgumentException("Estado no permitido.");
        await using var c=await AbrirAsync(); await using var tx=await c.BeginTransactionAsync();
        var actual=await Bloquear(c,tx,id);
        if(actual.Estado==nuevo) throw new ArgumentException("El ticket ya está en ese estado.");
        if(actual.Estado=="Cerrado" && nuevo!="En atención") throw new ArgumentException("La reapertura debe continuar en En atención.");
        if(nuevo=="Cerrado" && !await Activo(c,tx,actual.Tecnico)) throw new ArgumentException("Para cerrar, asigne primero un técnico activo.");
        var tecnico=actual.Tecnico; bool retirar=false;
        if(actual.Estado=="Cerrado" && tecnico!=null && !await Activo(c,tx,tecnico)) { tecnico=null; retirar=true; }
        var fecha=(DateTime)(await Escalar(c,tx,"SELECT NOW(6)"))!;
        var ultima=await Escalar(c,tx,"SELECT MAX(fecha) FROM cambios_estado WHERE ticket_id=@id",("@id",id));
        if(ultima is DateTime anterior && fecha<anterior) throw new ArgumentException("La hora del servidor es anterior al último cambio; revise el reloj.");
        if(fecha<actual.Creacion) throw new ArgumentException("La hora del servidor es anterior a la creación; revise el reloj.");
        await Ejecutar(c,tx,"UPDATE tickets SET estado=@e,fecha_cierre=@f,tecnico_id=@n WHERE id=@id",("@e",nuevo),("@f",nuevo=="Cerrado"?fecha:(DateTime?)null),("@n",tecnico),("@id",id));
        await Ejecutar(c,tx,"INSERT INTO cambios_estado(ticket_id,estado_anterior,estado_nuevo,motivo,fecha) VALUES(@id,@a,@n,@m,@f)",("@id",id),("@a",actual.Estado),("@n",nuevo),("@m",motivo),("@f",fecha));
        await tx.CommitAsync();
        return retirar?"Ticket reabierto y sin asignar: el responsable estaba inactivo.":"Estado actualizado correctamente.";
    }
    public async Task ComentarAsync(int id,string texto)
    {
        texto=Texto(texto,"Comentario",4000);
        await using var c=await AbrirAsync(); await using var tx=await c.BeginTransactionAsync();
        await Bloquear(c,tx,id);
        await Ejecutar(c,tx,"INSERT INTO comentarios(ticket_id,texto) VALUES(@id,@t)",("@id",id),("@t",texto));
        await tx.CommitAsync();
    }
    public async Task EliminarAsync(int id)
    {
        await using var c=await AbrirAsync(); await using var tx=await c.BeginTransactionAsync();
        await Bloquear(c,tx,id);
        if(Convert.ToInt32(await Escalar(c,tx,"SELECT (SELECT COUNT(*) FROM cambios_estado WHERE ticket_id=@id)+(SELECT COUNT(*) FROM comentarios WHERE ticket_id=@id)",("@id",id)))>0)
            throw new ArgumentException("El ticket se conserva para mantener su seguimiento; no puede eliminarse.");
        await Ejecutar(c,tx,"DELETE FROM tickets WHERE id=@id",("@id",id)); await tx.CommitAsync();
    }
}

using Aeromexico.Usuarios.Aplicacion.Dtos;
using Aeromexico.Usuarios.Aplicacion.Servicios;
using Aeromexico.Usuarios.Dominio.Entidades;
using Aeromexico.Usuarios.Infraestructura.Persistencia;
using Microsoft.EntityFrameworkCore;

namespace Aeromexico.Usuarios.Infraestructura.Servicios;

/// <summary>
/// Implementacion de las operaciones de negocio relacionadas con usuarios.
/// Utiliza Entity Framework Core para interactuar con la base de datos.
/// </summary>
public class ServicioUsuarios : IServicioUsuarios
{
    private readonly ContextoAplicacion _contexto;

    /// <summary>
    /// Constructor que recibe el contexto de base de datos de la aplicacion.
    /// </summary>
    /// <param name="contexto">Contexto de Entity Framework Core.</param>
    public ServicioUsuarios(ContextoAplicacion contexto)
    {
        _contexto = contexto;
    }

    /// <summary>
    /// Obtiene la lista completa de usuarios registrados en el sistema.
    /// </summary>
    public async Task<List<UsuarioRespuestaDto>> ObtenerTodosAsync()
    {
        var usuarios = await _contexto.Usuarios
            .AsNoTracking()
            .ToListAsync();

        return usuarios
            .Select(MapearUsuarioARespuesta)
            .ToList();
    }

    /// <summary>
    /// Obtiene un usuario especifico por su identificador unico.
    /// </summary>
    public async Task<UsuarioRespuestaDto?> ObtenerPorIdAsync(Guid id)
    {
        var usuario = await _contexto.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id);

        if (usuario is null)
        {
            return null;
        }

        return MapearUsuarioARespuesta(usuario);
    }

    /// <summary>
    /// Crea un nuevo usuario en el sistema.
    /// Valida que el correo electronico no exista previamente.
    /// Ademas, registra la accion en la tabla de auditoria.
    /// </summary>
    public async Task<UsuarioRespuestaDto> CrearAsync(UsuarioCrearDto dto, string realizadoPor)
    {
        // Validar que el correo no este ya registrado.
        var correoExiste = await _contexto.Usuarios
            .AnyAsync(u => u.CorreoElectronico == dto.CorreoElectronico);

        if (correoExiste)
        {
            throw new InvalidOperationException("Ya existe un usuario con el mismo correo electronico.");
        }

        // Crear entidad de dominio Usuario a partir del DTO.
        var usuario = new Usuario
        {
            Nombre = dto.Nombre,
            CorreoElectronico = dto.CorreoElectronico,
            Rol = dto.Rol,
            FechaCreacion = DateTime.UtcNow
        };

        // Agregar el usuario al contexto y guardar cambios.
        _contexto.Usuarios.Add(usuario);
        await _contexto.SaveChangesAsync();

        // Registrar la accion en la tabla de auditoria.
        await RegistrarAuditoriaAsync(usuario.Id, "Crear", realizadoPor);

        return MapearUsuarioARespuesta(usuario);
    }

    /// <summary>
    /// Actualiza los datos de un usuario existente.
    /// Valida que el usuario exista y que el correo no se duplique con otro usuario.
    /// Registra la accion en la tabla de auditoria.
    /// </summary>
    public async Task<UsuarioRespuestaDto?> ActualizarAsync(Guid id, UsuarioActualizarDto dto, string realizadoPor)
    {
        var usuario = await _contexto.Usuarios.FirstOrDefaultAsync(u => u.Id == id);

        if (usuario is null)
        {
            // Si no se encuentra el usuario, regresamos null para que el controlador responda 404.
            return null;
        }

        // Validar que el nuevo correo no este siendo usado por otro usuario distinto.
        var correoDuplicado = await _contexto.Usuarios
            .AnyAsync(u => u.CorreoElectronico == dto.CorreoElectronico && u.Id != id);

        if (correoDuplicado)
        {
            throw new InvalidOperationException("Ya existe otro usuario con el mismo correo electronico.");
        }

        // Actualizar las propiedades de la entidad.
        usuario.Nombre = dto.Nombre;
        usuario.CorreoElectronico = dto.CorreoElectronico;
        usuario.Rol = dto.Rol;
        usuario.FechaActualizacion = DateTime.UtcNow;

        await _contexto.SaveChangesAsync();

        // Registrar auditoria de actualizacion.
        await RegistrarAuditoriaAsync(usuario.Id, "Actualizar", realizadoPor);

        return MapearUsuarioARespuesta(usuario);
    }

    /// <summary>
    /// Elimina de forma permanente un usuario del sistema.
    /// Si el usuario existe, lo elimina y registra la accion de auditoria.
    /// </summary>
    public async Task<bool> EliminarAsync(Guid id, string realizadoPor)
    {
        var usuario = await _contexto.Usuarios.FirstOrDefaultAsync(u => u.Id == id);

        if (usuario is null)
        {
            return false;
        }

        _contexto.Usuarios.Remove(usuario);
        await _contexto.SaveChangesAsync();

        // Registrar auditoria de eliminacion.
        await RegistrarAuditoriaAsync(id, "Eliminar", realizadoPor);

        return true;
    }

    /// <summary>
    /// Registra una entrada en la tabla de auditoria con la informacion de la accion realizada.
    /// </summary>
    private async Task RegistrarAuditoriaAsync(Guid idUsuario, string accion, string realizadoPor)
    {
        var registro = new RegistroAuditoria
        {
            IdUsuario = idUsuario,
            Accion = accion,
            FechaHora = DateTime.UtcNow,
            RealizadoPor = realizadoPor
        };

        _contexto.RegistrosAuditoria.Add(registro);
        await _contexto.SaveChangesAsync();
    }

    /// <summary>
    /// Convierte una entidad de dominio Usuario en un DTO de respuesta.
    /// </summary>
    private static UsuarioRespuestaDto MapearUsuarioARespuesta(Usuario usuario)
    {
        return new UsuarioRespuestaDto
        {
            Id = usuario.Id,
            Nombre = usuario.Nombre,
            CorreoElectronico = usuario.CorreoElectronico,
            Rol = usuario.Rol,
            FechaCreacion = usuario.FechaCreacion,
            FechaActualizacion = usuario.FechaActualizacion
        };
    }
}

using Aeromexico.Usuarios.Aplicacion.Dtos;

namespace Aeromexico.Usuarios.Aplicacion.Servicios;

/// <summary>
/// Define las operaciones de negocio relacionadas con la gestion de usuarios.
/// La implementacion concreta se encuentra en el proyecto de Infraestructura.
/// </summary>
public interface IServicioUsuarios
{
    /// <summary>
    /// Obtiene la lista completa de usuarios registrados.
    /// </summary>
    Task<List<UsuarioRespuestaDto>> ObtenerTodosAsync();

    /// <summary>
    /// Obtiene un usuario especifico por su identificador unico.
    /// </summary>
    /// <param name="id">Identificador del usuario.</param>
    Task<UsuarioRespuestaDto?> ObtenerPorIdAsync(Guid id);

    /// <summary>
    /// Crea un nuevo usuario en el sistema.
    /// </summary>
    /// <param name="dto">Informacion del usuario a crear.</param>
    /// <param name="realizadoPor">Identificador (correo/nombre) de quien realiza la accion.</param>
    Task<UsuarioRespuestaDto> CrearAsync(UsuarioCrearDto dto, string realizadoPor);

    /// <summary>
    /// Actualiza los datos de un usuario existente.
    /// </summary>
    /// <param name="id">Identificador del usuario a actualizar.</param>
    /// <param name="dto">Nuevos datos del usuario.</param>
    /// <param name="realizadoPor">Identificador (correo/nombre) de quien realiza la accion.</param>
    Task<UsuarioRespuestaDto?> ActualizarAsync(Guid id, UsuarioActualizarDto dto, string realizadoPor);

    /// <summary>
    /// Elimina (de forma permanente) un usuario del sistema.
    /// </summary>
    /// <param name="id">Identificador del usuario a eliminar.</param>
    /// <param name="realizadoPor">Identificador (correo/nombre) de quien realiza la accion.</param>
    /// <returns>True si se elimino un registro; false si no se encontro.</returns>
    Task<bool> EliminarAsync(Guid id, string realizadoPor);
}

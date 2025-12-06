using Aeromexico.Usuarios.Aplicacion.Dtos;

namespace Aeromexico.Usuarios.Aplicacion.Servicios;

/// <summary>
/// Define las operaciones de consulta sobre los registros de auditoria.
/// </summary>
public interface IServicioAuditoria
{
    /// <summary>
    /// Obtiene todos los registros de auditoria.
    /// </summary>
    Task<List<RegistroAuditoriaRespuestaDto>> ObtenerTodosAsync();

    /// <summary>
    /// Obtiene los registros de auditoria asociados a un usuario especifico.
    /// </summary>
    /// <param name="idUsuario">Identificador del usuario.</param>
    Task<List<RegistroAuditoriaRespuestaDto>> ObtenerPorUsuarioAsync(Guid idUsuario);
}

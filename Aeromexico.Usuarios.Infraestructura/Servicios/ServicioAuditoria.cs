using Aeromexico.Usuarios.Aplicacion.Dtos;
using Aeromexico.Usuarios.Aplicacion.Servicios;
using Aeromexico.Usuarios.Infraestructura.Persistencia;
using Microsoft.EntityFrameworkCore;

namespace Aeromexico.Usuarios.Infraestructura.Servicios;

/// <summary>
/// Implementacion de las operaciones de consulta de auditoria.
/// </summary>
public class ServicioAuditoria : IServicioAuditoria
{
    private readonly ContextoAplicacion _contexto;

    /// <summary>
    /// Constructor que recibe el contexto de base de datos.
    /// </summary>
    public ServicioAuditoria(ContextoAplicacion contexto)
    {
        _contexto = contexto;
    }

    /// <summary>
    /// Obtiene todos los registros de auditoria ordenados por fecha descendente.
    /// </summary>
    public async Task<List<RegistroAuditoriaRespuestaDto>> ObtenerTodosAsync()
    {
        var registros = await _contexto.RegistrosAuditoria
            .AsNoTracking()
            .OrderByDescending(r => r.FechaHora)
            .ToListAsync();

        return registros
            .Select(r => new RegistroAuditoriaRespuestaDto
            {
                Id = r.Id,
                IdUsuario = r.IdUsuario,
                Accion = r.Accion,
                FechaHora = r.FechaHora,
                RealizadoPor = r.RealizadoPor
            })
            .ToList();
    }

    /// <summary>
    /// Obtiene los registros de auditoria correspondientes a un usuario especifico.
    /// </summary>
    public async Task<List<RegistroAuditoriaRespuestaDto>> ObtenerPorUsuarioAsync(Guid idUsuario)
    {
        var registros = await _contexto.RegistrosAuditoria
            .AsNoTracking()
            .Where(r => r.IdUsuario == idUsuario)
            .OrderByDescending(r => r.FechaHora)
            .ToListAsync();

        return registros
            .Select(r => new RegistroAuditoriaRespuestaDto
            {
                Id = r.Id,
                IdUsuario = r.IdUsuario,
                Accion = r.Accion,
                FechaHora = r.FechaHora,
                RealizadoPor = r.RealizadoPor
            })
            .ToList();
    }
}

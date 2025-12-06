using Aeromexico.Usuarios.Aplicacion.Dtos;
using Aeromexico.Usuarios.Aplicacion.Servicios;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Aeromexico.Usuarios.Api.Controladores;

/// <summary>
/// Controlador encargado de exponer endpoints de consulta de auditoria.
/// </summary>
[ApiController]
[Route("api/auditoria")]
[Authorize]
public class AuditoriaControlador : ControllerBase
{
    private readonly IServicioAuditoria _servicioAuditoria;

    /// <summary>
    /// Constructor que recibe el servicio de auditoria mediante inyeccion de dependencias.
    /// </summary>
    public AuditoriaControlador(IServicioAuditoria servicioAuditoria)
    {
        _servicioAuditoria = servicioAuditoria;
    }

    /// <summary>
    /// Obtiene todos los registros de auditoria.
    /// GET: api/auditoria
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<RegistroAuditoriaRespuestaDto>>> ObtenerTodos()
    {
        var registros = await _servicioAuditoria.ObtenerTodosAsync();
        return Ok(registros);
    }

    /// <summary>
    /// Obtiene los registros de auditoria asociados a un usuario especifico.
    /// GET: api/auditoria/usuario/{idUsuario}
    /// </summary>
    [HttpGet("usuario/{idUsuario:guid}")]
    public async Task<ActionResult<List<RegistroAuditoriaRespuestaDto>>> ObtenerPorUsuario(Guid idUsuario)
    {
        var registros = await _servicioAuditoria.ObtenerPorUsuarioAsync(idUsuario);
        return Ok(registros);
    }
}

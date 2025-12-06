using Aeromexico.Usuarios.Aplicacion.Dtos;
using Aeromexico.Usuarios.Aplicacion.Servicios;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Aeromexico.Usuarios.Api.Controladores;

/// <summary>
/// Controlador encargado de exponer endpoints para gestionar usuarios.
/// </summary>
[ApiController]
[Route("api/usuarios")]
[Authorize]
public class UsuariosControlador : ControllerBase
{
    private readonly IServicioUsuarios _servicioUsuarios;

    /// <summary>
    /// Constructor que recibe el servicio de usuarios mediante inyeccion de dependencias.
    /// </summary>
    public UsuariosControlador(IServicioUsuarios servicioUsuarios)
    {
        _servicioUsuarios = servicioUsuarios;
    }

    /// <summary>
    /// Obtiene la lista completa de usuarios.
    /// GET: api/usuarios
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<UsuarioRespuestaDto>>> ObtenerTodos()
    {
        var usuarios = await _servicioUsuarios.ObtenerTodosAsync();
        return Ok(usuarios);
    }

    /// <summary>
    /// Obtiene un usuario especifico por su identificador.
    /// GET: api/usuarios/{id}
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<UsuarioRespuestaDto>> ObtenerPorId(Guid id)
    {
        var usuario = await _servicioUsuarios.ObtenerPorIdAsync(id);

        if (usuario is null)
        {
            return NotFound($"No se encontro un usuario con el id {id}.");
        }

        return Ok(usuario);
    }

    /// <summary>
    /// Crea un nuevo usuario.
    /// POST: api/usuarios
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<UsuarioRespuestaDto>> Crear([FromBody] UsuarioCrearDto dto)
    {
        // Validar el modelo de entrada con las anotaciones de datos.
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            // En este punto, "realizadoPor" deberia provenir del usuario autenticado (JWT).
            // Mientras tanto, usamos un valor fijo de prueba.
            var realizadoPor = "sistema@prueba.com";

            var usuarioCreado = await _servicioUsuarios.CrearAsync(dto, realizadoPor);

            // Devuelve 201 Created con la ruta para obtener el recurso creado.
            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = usuarioCreado.Id },
                usuarioCreado);
        }
        catch (InvalidOperationException ex)
        {
            // Error de negocio (por ejemplo, correo duplicado).
            return Conflict(new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// Actualiza un usuario existente.
    /// PUT: api/usuarios/{id}
    /// </summary>
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<UsuarioRespuestaDto>> Actualizar(Guid id, [FromBody] UsuarioActualizarDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var realizadoPor = "sistema@prueba.com";

            var usuarioActualizado = await _servicioUsuarios.ActualizarAsync(id, dto, realizadoPor);

            if (usuarioActualizado is null)
            {
                return NotFound($"No se encontro un usuario con el id {id}.");
            }

            return Ok(usuarioActualizado);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// Elimina un usuario de forma permanente.
    /// DELETE: api/usuarios/{id}
    /// </summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Eliminar(Guid id)
    {
        var realizadoPor = "sistema@prueba.com";

        var eliminado = await _servicioUsuarios.EliminarAsync(id, realizadoPor);

        if (!eliminado)
        {
            return NotFound($"No se encontro un usuario con el id {id}.");
        }

        // 204 No Content indica que la operacion fue exitosa pero no hay contenido que devolver.
        return NoContent();
    }
}

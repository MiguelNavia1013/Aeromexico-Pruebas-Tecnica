using Aeromexico.Usuarios.Aplicacion.Dtos;
using Aeromexico.Usuarios.Infraestructura.Persistencia;
using Aeromexico.Usuarios.Api.Configuracion;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Aeromexico.Usuarios.Api.Controladores;

/// <summary>
/// Controlador encargado de gestionar la autenticacion de usuarios
/// y la generacion de tokens JWT.
/// </summary>
[ApiController]
[Route("api/autenticacion")]
public class AutenticacionControlador : ControllerBase
{
    private readonly ContextoAplicacion _contexto;
    private readonly OpcionesJwt _opcionesJwt;

    /// <summary>
    /// Constructor que recibe el contexto de base de datos y las opciones JWT.
    /// </summary>
    public AutenticacionControlador(
        ContextoAplicacion contexto,
        IOptions<OpcionesJwt> opcionesJwt)
    {
        _contexto = contexto;
        _opcionesJwt = opcionesJwt.Value;
    }

    /// <summary>
    /// Endpoint para iniciar sesion y obtener un token JWT.
    /// En este ejemplo, se valida unicamente que el correo pertenezca a un usuario existente.
    /// POST: api/autenticacion/login
    /// </summary>
    [HttpPost("login")]
    public async Task<ActionResult<InicioSesionRespuestaDto>> IniciarSesion(
        [FromBody] InicioSesionDto dto)
    {
        // Validar modelo de entrada.
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        // Buscar el usuario por correo electronico.
        var usuario = await _contexto.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.CorreoElectronico == dto.CorreoElectronico);

        if (usuario is null)
        {
            // Si no existe el usuario, devolvemos 401 Unauthorized.
            return Unauthorized(new { mensaje = "Credenciales invalidas." });
        }

        // Generar el token JWT para el usuario encontrado.
        var respuesta = GenerarTokenJwt(usuario.Nombre, usuario.CorreoElectronico, usuario.Rol);

        return Ok(respuesta);
    }

    /// <summary>
    /// Metodo privado encargado de generar el token JWT con los claims del usuario.
    /// </summary>
    /// <param name="nombre">Nombre del usuario.</param>
    /// <param name="correo">Correo electronico del usuario.</param>
    /// <param name="rol">Rol del usuario.</param>
    private InicioSesionRespuestaDto GenerarTokenJwt(string nombre, string correo, string rol)
    {
        // Lista de claims (informacion) que se incluira dentro del token.
        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, correo),               // Subject (correo)
            new Claim(JwtRegisteredClaimNames.Email, correo),             // Correo
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()), // Id unico del token
            new Claim(ClaimTypes.Name, nombre),                           // Nombre
            new Claim(ClaimTypes.Role, rol)                               // Rol
        };

        // Clave simetrica a partir de la configuracion.
        var clave = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_opcionesJwt.Clave)
        );

        // Credenciales de firma del token usando algoritmo HMAC-SHA256.
        var credenciales = new SigningCredentials(clave, SecurityAlgorithms.HmacSha256);

        // Fecha de expiracion del token.
        var fechaExpiracion = DateTime.UtcNow.AddMinutes(_opcionesJwt.MinutosExpiracion);

        // Construccion del token JWT.
        var token = new JwtSecurityToken(
            issuer: _opcionesJwt.Emisor,
            audience: _opcionesJwt.Audiencia,
            claims: claims,
            expires: fechaExpiracion,
            signingCredentials: credenciales
        );

        // Serializar el token a una cadena (string) para enviarlo al cliente.
        var tokenEscrito = new JwtSecurityTokenHandler().WriteToken(token);

        return new InicioSesionRespuestaDto
        {
            Token = tokenEscrito,
            ExpiraEn = fechaExpiracion
        };
    }
}

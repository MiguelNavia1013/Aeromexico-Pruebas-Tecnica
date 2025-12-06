namespace Aeromexico.Usuarios.Api.Configuracion;

/// <summary>
/// Clase que representa los valores de configuracion para la generacion
/// y validacion de tokens JWT. Se vincula con la seccion "Jwt" de appsettings.json.
/// </summary>
public class OpcionesJwt
{
    // Clave secreta utilizada para firmar el token.
    public string Clave { get; set; } = string.Empty;

    // Emisor del token (issuer).
    public string Emisor { get; set; } = string.Empty;

    // Audiencia del token (audience).
    public string Audiencia { get; set; } = string.Empty;

    // Minutos de duracion del token antes de expirar.
    public int MinutosExpiracion { get; set; }
}

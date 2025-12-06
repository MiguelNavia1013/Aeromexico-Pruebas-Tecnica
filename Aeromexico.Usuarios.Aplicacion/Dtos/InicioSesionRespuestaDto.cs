namespace Aeromexico.Usuarios.Aplicacion.Dtos;

/// <summary>
/// Objeto utilizado para devolver al cliente el token JWT generado
/// y la fecha/hora de expiracion.
/// </summary>
public class InicioSesionRespuestaDto
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiraEn { get; set; }
}

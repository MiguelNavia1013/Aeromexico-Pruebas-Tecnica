namespace Aeromexico.Usuarios.Aplicacion.Dtos;

/// <summary>
/// Objeto de transferencia de datos utilizado para responder informacion de usuario
/// hacia el cliente. Evita exponer directamente la entidad de dominio.
/// </summary>
public class UsuarioRespuestaDto
{
    public Guid Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string CorreoElectronico { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaActualizacion { get; set; }
}

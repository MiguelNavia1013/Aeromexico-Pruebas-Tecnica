namespace Aeromexico.Usuarios.Dominio.Entidades;

/// <summary>
/// Entidad que representa a un usuario del sistema.
/// </summary>
public class Usuario
{
    // Identificador único del usuario.
    public Guid Id { get; set; } = Guid.NewGuid();

    // Nombre completo del usuario.
    public string Nombre { get; set; } = string.Empty;

    // Correo electrónico del usuario. Debe ser único.
    public string CorreoElectronico { get; set; } = string.Empty;

    // Rol asignado al usuario (por ejemplo: Administrador, Operador, etc.).
    public string Rol { get; set; } = string.Empty;

    // Fecha de creación del registro.
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    // Fecha de última actualización del registro (si aplica).
    public DateTime? FechaActualizacion { get; set; }
}

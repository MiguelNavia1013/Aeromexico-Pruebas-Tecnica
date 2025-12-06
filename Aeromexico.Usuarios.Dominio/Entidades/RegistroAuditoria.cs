namespace Aeromexico.Usuarios.Dominio.Entidades;

/// <summary>
/// Entidad que registra las operaciones realizadas sobre los usuarios
/// para fines de auditoría (crear, actualizar, eliminar, etc.).
/// </summary>
public class RegistroAuditoria
{
    // Identificador único del registro de auditoría.
    public Guid Id { get; set; } = Guid.NewGuid();

    // Identificador del usuario afectado por la operación.
    public Guid IdUsuario { get; set; }

    // Tipo de acción realizada (Crear, Actualizar, Eliminar, etc.).
    public string Accion { get; set; } = string.Empty;

    // Momento exacto en que se realizó la acción.
    public DateTime FechaHora { get; set; } = DateTime.UtcNow;

    // Información de quién realizó la acción (puede ser correo o nombre de usuario).
    public string RealizadoPor { get; set; } = string.Empty;

    //// Navegación hacia el usuario relacionado (opcional).
    //public Usuario? Usuario { get; set; }
}

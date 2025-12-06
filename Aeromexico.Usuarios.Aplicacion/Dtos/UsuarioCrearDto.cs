using System.ComponentModel.DataAnnotations;

namespace Aeromexico.Usuarios.Aplicacion.Dtos;

/// <summary>
/// Objeto de transferencia de datos utilizado para crear un nuevo usuario.
/// Contiene solo la informacion que el cliente debe enviar.
/// </summary>
public class UsuarioCrearDto
{
    // Nombre completo del usuario. Es obligatorio.
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MaxLength(200, ErrorMessage = "El nombre no puede tener mas de 200 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    // Correo electronico del usuario. Es obligatorio y debe tener formato valido.
    [Required(ErrorMessage = "El correo electronico es obligatorio.")]
    [EmailAddress(ErrorMessage = "El formato del correo electronico no es valido.")]
    [MaxLength(200, ErrorMessage = "El correo electronico no puede tener mas de 200 caracteres.")]
    public string CorreoElectronico { get; set; } = string.Empty;

    // Rol asignado al usuario. Es obligatorio.
    [Required(ErrorMessage = "El rol es obligatorio.")]
    [MaxLength(100, ErrorMessage = "El rol no puede tener mas de 100 caracteres.")]
    public string Rol { get; set; } = string.Empty;
}

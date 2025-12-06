using System.ComponentModel.DataAnnotations;

namespace Aeromexico.Usuarios.Aplicacion.Dtos;

/// <summary>
/// Objeto utilizado para recibir las credenciales de inicio de sesion del usuario.
/// En este ejemplo se utiliza solo el correo electronico para simplificar.
/// </summary>
public class InicioSesionDto
{
    [Required(ErrorMessage = "El correo electronico es obligatorio.")]
    [EmailAddress(ErrorMessage = "El formato del correo electronico no es valido.")]
    public string CorreoElectronico { get; set; } = string.Empty;
}

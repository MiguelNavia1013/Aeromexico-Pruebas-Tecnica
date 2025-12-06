namespace Aeromexico.Usuarios.Aplicacion.Dtos;

/// <summary>
/// Objeto de transferencia de datos utilizado para exponer la informacion
/// de los registros de auditoria hacia el cliente.
/// </summary>
public class RegistroAuditoriaRespuestaDto
{
    public Guid Id { get; set; }
    public Guid IdUsuario { get; set; }
    public string Accion { get; set; } = string.Empty;
    public DateTime FechaHora { get; set; }
    public string RealizadoPor { get; set; } = string.Empty;
}

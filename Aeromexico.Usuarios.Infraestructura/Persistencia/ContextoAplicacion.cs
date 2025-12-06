using Aeromexico.Usuarios.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Aeromexico.Usuarios.Infraestructura.Persistencia;

/// <summary>
/// Contexto principal de Entity Framework Core que representa
/// la conexion y el modelo de la base de datos de la aplicacion.
/// </summary>
public class ContextoAplicacion : DbContext
{
    /// <summary>
    /// Constructor que recibe las opciones de configuracion del contexto.
    /// </summary>
    /// <param name="opciones">Opciones de configuracion de DbContext.</param>
    public ContextoAplicacion(DbContextOptions<ContextoAplicacion> opciones)
        : base(opciones)
    {
    }

    // Conjunto de usuarios que se mapearan a la tabla "Usuarios".
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    // Conjunto de registros de auditoria que se mapearan a la tabla "RegistrosAuditoria".
    public DbSet<RegistroAuditoria> RegistrosAuditoria => Set<RegistroAuditoria>();

    /// <summary>
    /// Metodo encargado de configurar el modelo de datos y las restricciones
    /// de las entidades al momento de construir el esquema de la base de datos.
    /// </summary>
    /// <param name="modelo">Constructor del modelo de EF Core.</param>
    protected override void OnModelCreating(ModelBuilder modelo)
    {
        base.OnModelCreating(modelo);

        // -----------------------------
        // Configuracion de la entidad Usuario
        // -----------------------------
        modelo.Entity<Usuario>(entidad =>
        {
            // Llave primaria.
            entidad.HasKey(u => u.Id);

            // Nombre requerido y con longitud maxima.
            entidad.Property(u => u.Nombre)
                   .IsRequired()
                   .HasMaxLength(200);

            // Correo requerido, con longitud maxima y unico.
            entidad.Property(u => u.CorreoElectronico)
                   .IsRequired()
                   .HasMaxLength(200);

            entidad.HasIndex(u => u.CorreoElectronico)
                   .IsUnique();

            // Rol requerido y con longitud maxima.
            entidad.Property(u => u.Rol)
                   .IsRequired()
                   .HasMaxLength(100);
        });

        // -----------------------------
        // Configuracion de la entidad RegistroAuditoria
        // -----------------------------
        modelo.Entity<RegistroAuditoria>(entidad =>
        {
            // Llave primaria.
            entidad.HasKey(a => a.Id);

            // Accion requerida y con longitud maxima.
            entidad.Property(a => a.Accion)
                   .IsRequired()
                   .HasMaxLength(50);

            // Campo RealizadoPor requerido y con longitud maxima.
            entidad.Property(a => a.RealizadoPor)
                   .IsRequired()
                   .HasMaxLength(200);

            // Relacion con Usuario: un registro de auditoria pertenece a un usuario.
            //entidad.HasOne(a => a.Usuario)
            //       .WithMany() // No definimos una coleccion en Usuario en este ejemplo.
            //       .HasForeignKey(a => a.IdUsuario)
            //       .OnDelete(DeleteBehavior.Cascade);
        });
    }
}

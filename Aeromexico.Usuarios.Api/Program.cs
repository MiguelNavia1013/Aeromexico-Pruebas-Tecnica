using Aeromexico.Usuarios.Api.Configuracion;
using Aeromexico.Usuarios.Aplicacion.Servicios;
using Aeromexico.Usuarios.Infraestructura.Persistencia;
using Aeromexico.Usuarios.Infraestructura.Servicios;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using Serilog;
using Aeromexico.Usuarios.Dominio.Entidades;

// Configuración inicial de Serilog para capturar errores durante el inicio.
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day)
    .Enrich.FromLogContext()
    .CreateBootstrapLogger();

var constructorAplicacion = WebApplication.CreateBuilder(args);
// Activar Serilog como logger principal de la aplicación
constructorAplicacion.Host.UseSerilog((context, services, config) =>
{
    config
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
        .WriteTo.Console()
        .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day);
});

var nombrePoliticaCors = "PoliticaCorsAngular";

// ---------------------------------------------
// Configuracion de servicios de la aplicacion
// ---------------------------------------------

// CORS: permitir que el frontend Angular (http://localhost:4200) llame a esta API.
constructorAplicacion.Services.AddCors(opciones =>
{
    opciones.AddPolicy(nombrePoliticaCors, politica =>
    {
        politica
            .WithOrigins("http://localhost:4200") // origen del front
            .AllowAnyHeader()                    // permitimos cualquier encabezado
            .AllowAnyMethod();                   // permitimos GET, POST, PUT, DELETE, etc.
    });
});

// ---------------------------------------------
// Configuracion de servicios de la aplicacion
// ---------------------------------------------

// 1) Configuracion del contexto de base de datos usando SQLite.
// Se toma la cadena de conexion desde appsettings.json (ConexionPrincipal).
constructorAplicacion.Services.AddDbContext<ContextoAplicacion>(opciones =>
    opciones.UseSqlite(
        constructorAplicacion.Configuration.GetConnectionString("ConexionPrincipal")
    ));

// 2) Vincular la seccion "Jwt" del appsettings con la clase OpcionesJwt.
constructorAplicacion.Services.Configure<OpcionesJwt>(
    constructorAplicacion.Configuration.GetSection("Jwt"));

// 3) Configuracion de autenticacion con esquema JWT Bearer.
var configuracionJwt = constructorAplicacion.Configuration
    .GetSection("Jwt")
    .Get<OpcionesJwt>() ?? new OpcionesJwt();

var claveSimetrica = new SymmetricSecurityKey(
    Encoding.UTF8.GetBytes(configuracionJwt.Clave)
);

// Registrar el servicio de autenticacion usando JWT Bearer.
constructorAplicacion.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opciones =>
    {
        // Configuracion de las reglas de validacion del token recibido.
        opciones.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,           // Validar el Emisor (Issuer)
            ValidateAudience = true,         // Validar la Audiencia (Audience)
            ValidateIssuerSigningKey = true, // Validar la firma del token
            ValidateLifetime = true,         // Validar la expiracion del token
            ValidIssuer = configuracionJwt.Emisor,
            ValidAudience = configuracionJwt.Audiencia,
            IssuerSigningKey = claveSimetrica,
            ClockSkew = TimeSpan.Zero       // No dar margen extra a la expiracion
        };
    });

// 4) Registro de los controladores de la API.
constructorAplicacion.Services.AddControllers();

// 5) Registro de servicios de aplicacion (logica de negocio).
constructorAplicacion.Services.AddScoped<IServicioUsuarios, ServicioUsuarios>();
constructorAplicacion.Services.AddScoped<IServicioAuditoria, ServicioAuditoria>();

// 6) Configuracion de Swagger/OpenAPI con soporte para JWT.
constructorAplicacion.Services.AddEndpointsApiExplorer();
constructorAplicacion.Services.AddSwaggerGen(c =>
{
    // Informacion basica del documento.
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API de Usuarios Aeromexico",
        Version = "v1",
        Description = "API de ejemplo para gestion de usuarios con autenticacion JWT."
    });

    // Definicion del esquema de seguridad tipo Bearer (JWT).
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description =
            "Ingrese 'Bearer {token}' en el encabezado. Ejemplo: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
    });

    // Requisito de seguridad global para que Swagger envie el token en las peticiones.
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// ---------------------------------------------
// Construccion de la aplicacion
// ---------------------------------------------
var aplicacion = constructorAplicacion.Build();

// ---------------------------------------------
// Semilla de datos iniciales
// ---------------------------------------------
using (var alcance = aplicacion.Services.CreateScope())
{
    // Obtenemos una instancia del contexto de base de datos.
    var contexto = alcance.ServiceProvider.GetRequiredService<ContextoAplicacion>();

    // Aplicar migraciones pendientes (por si no se han aplicado).
    contexto.Database.Migrate();

    // Si no hay usuarios en la base de datos, creamos uno por defecto.
    if (!contexto.Usuarios.Any())
    {
        var usuarioAdminInicial = new Usuario
        {
            Nombre = "Administrador Inicial",
            CorreoElectronico = "admin@aeromexico.com",
            Rol = "Administrador",
            FechaCreacion = DateTime.UtcNow
        };

        contexto.Usuarios.Add(usuarioAdminInicial);
        contexto.SaveChanges();
    }
}

// ---------------------------------------------
// Configuracion del pipeline de la aplicacion
// ---------------------------------------------

// En ambiente de desarrollo, habilitamos Swagger para probar la API.
if (aplicacion.Environment.IsDevelopment())
{
    aplicacion.UseSwagger();
    aplicacion.UseSwaggerUI();
}

aplicacion.UseSerilogRequestLogging();

// Redireccion automatica a HTTPS para mayor seguridad.
aplicacion.UseHttpsRedirection();

// Habilitar CORS usando la politica definida.
aplicacion.UseCors(nombrePoliticaCors);

// El orden es importante: primero autenticacion, luego autorizacion.
aplicacion.UseAuthentication();
aplicacion.UseAuthorization();

// Mapeo de los controladores a las rutas HTTP.
aplicacion.MapControllers();

// Punto de entrada de la aplicacion.
aplicacion.Run();


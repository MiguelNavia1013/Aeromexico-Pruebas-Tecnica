✈️ Aeromexico – API de Usuarios

API REST desarrollada en ASP.NET Core 8 con persistencia SQLite, autenticación JWT, auditoría de acciones, logging con Serilog, arquitectura por capas, DTOs, validación y CORS habilitado para frontend Angular.

📌 Características principales
✅ CRUD de Usuarios

Crear, actualizar, eliminar y listar usuarios.

Validaciones de correo único y formato válido.

✅ Autenticación con JWT

Login sin contraseña (solo correo).

Token firmado con clave secreta.

Protección de endpoints con [Authorize].

✅ Auditoría automática

Cada operación sobre un usuario registra:

ID Usuario

Acción (“Crear”, “Actualizar”, “Eliminar”)

Timestamp

Usuario que realizó la acción

Guardado en tabla RegistrosAuditoria.

✅ Usuario administrador inicial (Seed)

Al iniciar por primera vez, si la BD está vacía, se crea:

Correo: admin@aeromexico.com
Rol: Administrador

✅ Logging con Serilog

Logging a consola.

Logging a archivo local (Logs/log-.txt).

Logging de cada request HTTP entrante (UseSerilogRequestLogging()).

✅ Arquitectura por capas
Aeromexico.Usuarios.Api              → Endpoints y configuración API
Aeromexico.Usuarios.Aplicacion       → Servicios y DTOs
Aeromexico.Usuarios.Dominio          → Entidades y reglas de negocio
Aeromexico.Usuarios.Infraestructura  → EF Core, DbContext, migraciones, repositorios

🛠️ Tecnologías utilizadas
Componente	Tecnología
Lenguaje	C# 12
Framework	.NET 8
BD	SQLite
ORM	Entity Framework Core 8
Auth	JWT (Bearer Tokens)
Logging	Serilog
Docs API	Swagger / Swashbuckle
Arquitectura	API en capas
🚀 Requisitos previos

.NET SDK 8+

Visual Studio 2022 o VS Code

CLI de .NET

(Opcional) Postman / Thunder Client

📂 Estructura del proyecto
/Aeromexico.Usuarios.Api
/Aeromexico.Usuarios.Aplicacion
/Aeromexico.Usuarios.Dominio
/Aeromexico.Usuarios.Infraestructura


Base de datos generada automáticamente:

usuarios.db

⚙️ Configuración
1️⃣ Clave JWT (appsettings.json)
"Jwt": {
  "Clave": "A3F9C1D8E7B2G6H4J9K1L0P8Q7R5S3T2U9V8W6X4Y2Z1!",
  "Emisor": "AeromexicoUsuariosApi",
  "Audiencia": "AeromexicoUsuariosCliente",
  "MinutosExpiracion": 60
}

🗄️ Migraciones y base de datos

Para crear BD desde cero:

dotnet ef migrations add CreacionInicial -p Aeromexico.Usuarios.Infraestructura -s Aeromexico.Usuarios.Api

dotnet ef database update -p Aeromexico.Usuarios.Infraestructura -s Aeromexico.Usuarios.Api

▶️ Ejecutar la API
cd Aeromexico.Usuarios.Api
dotnet run


Abrir Swagger:
👉 https://localhost:{puerto}/swagger

🔐 Flujo de autenticación

Crear usuario en POST /api/usuarios

Login en POST /api/autenticacion/login

Copiar token → Swagger → Authorize → “Bearer {token}”

📡 Endpoints principales
🔹 Autenticación
POST /api/autenticacion/login

🔹 Usuarios
GET    /api/usuarios
POST   /api/usuarios
PUT    /api/usuarios/{id}
DELETE /api/usuarios/{id}

🔹 Auditoría
GET /api/auditoria
GET /api/auditoria/usuario/{idUsuario}

📝 Extras implementados (Plus técnico)

Serilog básico con archivos rotativos.

Auditoría completa de CRUD.

Seed automático de usuario administrador.

CORS habilitado para frontend Angular.

Arquitectura limpia y modular.

Manejo estructurado de excepciones.

🧪 Pruebas manuales

Crear usuario → verifica en BD + auditoría

Actualizar usuario → revisar auditoría

Eliminar usuario → revisar auditoría

Login → JWT válido

Intentar acceder sin token → 401

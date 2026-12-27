## Backend del sistema CRM inmobiliario de **Travi Bienes Raíces**.

TraviBR es una solución propia para gestionar la información y los procesos comerciales de la empresa inmobiliaria.

El sistema toma como referencia funcional y de experiencia de usuario a **Wasi**, pero el código, la base de datos, la arquitectura y la infraestructura son propios de Travi.

## Tecnologías y herramientas

| Tecnología               | Uso                                 |
| ------------------------ | ----------------------------------- |
| C#                       | Lenguaje de programación            |
| .NET 10                  | Plataforma de desarrollo            |
| ASP.NET Core Web API     | Desarrollo de la API REST           |
| Entity Framework Core 10 | ORM y gestión de datos              |
| PostgreSQL               | Base de datos relacional            |
| Npgsql                   | Conexión entre EF Core y PostgreSQL |
| JWT                      | Autenticación prevista              |
| Git y GitHub             | Control de versiones y repositorio  |

**Herramientas de desarrollo:**

- Visual Studio Code.
- Visual Studio 2026.
- PostgreSQL y pgAdmin.
- .NET SDK 10.0.401.
- Entity Framework Core Tools (`dotnet-ef` 10.0.4).

## Arquitectura del proyecto

El backend utiliza una arquitectura basada en cuatro proyectos:

```text
backendCRM/
├── src/
│   ├── TraviBR.Domain/
│   ├── TraviBR.Application/
│   ├── TraviBR.Infrastructure/
│   └── TraviBR.API/
├── .gitignore
├── global.json
└── TraviBR.sln
```

### Responsabilidad de cada proyecto

**TraviBR.Domain — Class Library:**
Contiene las entidades, enumeraciones y reglas fundamentales del negocio. No depende de los demás proyectos.

**TraviBR.Application — Class Library:**
Contiene los casos de uso, interfaces, DTOs y lógica de aplicación. Depende de Domain.

**TraviBR.Infrastructure — Class Library:**
Contiene las implementaciones técnicas: persistencia, Entity Framework Core, PostgreSQL, seguridad y servicios externos. Depende de Domain y Application.

**TraviBR.API — ASP.NET Core Web API:**
Es el punto de entrada HTTP del sistema. Gestiona los endpoints, middleware, configuración e inyección de dependencias. Depende de Application e Infrastructure.

## Requisitos de instalación

Para trabajar con el repositorio se necesita:

1. Instalar .NET SDK 10.
2. Instalar PostgreSQL.
3. Instalar Visual Studio Code o Visual Studio 2026.
4. Instalar Git.
5. Tener acceso al repositorio de GitHub.

Se puede comprobar la instalación de .NET con:

```bash
dotnet --list-sdks
dotnet --version
```

El proyecto utiliza .NET 10. El archivo `global.json` fija la versión del SDK utilizada durante el desarrollo.

## Configuración inicial

### 1. Clonar el repositorio

```bash
git clone URL_DEL_REPOSITORIO
cd backendCRM
```

### 2. Restaurar dependencias

```bash
dotnet restore
```

Este comando descarga los paquetes NuGet declarados en los archivos `.csproj`.

### 3. Configurar PostgreSQL

Crear una base de datos PostgreSQL y disponer de los siguientes datos:

- Host: `localhost`
- Puerto: `5432`
- Base de datos: nombre configurado para TraviBR.
- Usuario: usuario de PostgreSQL.
- Contraseña: contraseña local de PostgreSQL.

La base de datos debe existir antes de iniciar la aplicación.

### 4. Configurar User Secrets

Las credenciales de conexión no deben guardarse en el repositorio.

Inicializar User Secrets para la API:

```bash
dotnet user-secrets init --project src/TraviBR.API
```

Configurar la cadena de conexión:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=NOMBRE_DB;Username=USUARIO;Password=CONTRASEÑA" --project src/TraviBR.API
```

Reemplazar los valores de ejemplo por las credenciales reales.

Cada desarrollador debe configurar sus propios secretos después de clonar el repositorio.

## Paquetes NuGet

Los paquetes principales utilizados actualmente son:

### TraviBR.Infrastructure

```bash
dotnet add src/TraviBR.Infrastructure package Npgsql.EntityFrameworkCore.PostgreSQL --version 10.0.4

dotnet add src/TraviBR.Infrastructure package Microsoft.EntityFrameworkCore.Design --version 10.0.4
```

### Herramientas de Entity Framework Core

Instalación global de la CLI:

```bash
dotnet tool install --global dotnet-ef --version 10.0.4
```

Si ya está instalada:

```bash
dotnet tool update --global dotnet-ef --version 10.0.4
```

Comprobar la instalación:

```bash
dotnet ef --version
```

**Nota:** No se utiliza `Microsoft.EntityFrameworkCore.Tools` actualmente, porque las migraciones se gestionan mediante `dotnet-ef` desde la terminal.

## Base de datos y persistencia

TraviBR utiliza PostgreSQL con Entity Framework Core y el proveedor Npgsql.

La conexión se registra desde Infrastructure mediante la extensión `AddInfrastructure()` y se configura en la API.

El contexto principal es:

```text
TraviBR.Infrastructure/
└── Persistence/
    └── Context/
        └── TraviDbContext.cs
```

El proyecto seguirá el enfoque **Code First**: las entidades y configuraciones de C# definirán el modelo y las migraciones generarán los cambios en PostgreSQL.

Crear una migración:

```bash
dotnet ef migrations add NombreDeLaMigracion --project src/TraviBR.Infrastructure --startup-project src/TraviBR.API --output-dir Persistence/Migrations
```

Aplicar las migraciones:

```bash
dotnet ef database update --project src/TraviBR.Infrastructure --startup-project src/TraviBR.API
```

Las migraciones deben mantenerse en el control de versiones para que los demás desarrolladores puedan reproducir la estructura de la base de datos.

## Ejecutar el backend

Desde la raíz del repositorio:

Restaurar dependencias:

```bash
dotnet restore
```

Compilar la solución:

```bash
dotnet build
```

Ejecutar la API:

```bash
dotnet run --project src/TraviBR.API
```

La dirección local depende de la configuración de ejecución. Durante la configuración inicial se utilizó:

```text
http://localhost:5062
```

## Control de versiones

Se utiliza Git y GitHub para mantener el historial del desarrollo.

Las carpetas y archivos generados automáticamente, como `bin/` y `obj/`, están excluidos mediante `.gitignore`. No deben subirse al repositorio: se regeneran al restaurar y compilar el proyecto.

Los archivos `.csproj`, `.sln`, `global.json`, migraciones y archivos de código sí deben mantenerse en Git.

No subir:

- Contraseñas.
- Cadenas de conexión con credenciales reales.
- Claves JWT.
- Tokens.
- API keys.
- Archivos locales que contengan secretos.

## Estado actual del desarrollo

**Implementado:**

- Solución TRAVI-CRM.
- Cuatro proyectos de Clean Architecture.
- Referencias entre proyectos.
- Configuración inicial de PostgreSQL.
- `TraviDbContext`.
- Registro de Infrastructure mediante inyección de dependencias.
- Entity Framework Core 10.0.4.
- Proveedor Npgsql 10.0.4.
- Herramienta `dotnet-ef` 10.0.4.
- Configuración local de credenciales mediante User Secrets.
- Conexión real con PostgreSQL verificada.

**Pendiente:**

- Entidad User y su configuración.
- Hash de contraseñas.
- Registro e inicio de sesión.
- Autenticación y autorización JWT.
- Implementación de las demás entidades y relaciones.
- Migración inicial de la base de datos.
- Pruebas automatizadas.

## Convenciones de desarrollo

- Mantener la separación de responsabilidades entre proyectos.
- No introducir dependencias sin una necesidad justificada.
- No modificar reglas de negocio sin validarlas.
- Mantener los cambios de base de datos mediante migraciones.
- Evitar subir secretos o archivos generados.
- Mantener el código claro, mantenible y verificable.

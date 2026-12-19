### Instalación de paquetes Nuget para trabajar con Entity Framework y JWT

Entity Framework: descripción
JWT: descripción

## Instalar los paquetes de NuGet Entity Framework Core + PostgreSQL

- Microsoft.EntityFrameworkCore: trabajar con Entity Framework Core.

```
dotnet add package Microsoft.EntityFrameworkCore
```

- Npgsql.EntityFrameworkCore.PostgreSQL: conectar Entity Framework con PostgreSQL.

```
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL
```

- Microsoft.EntityFrameworkCore.Design: utilizar herramientas de diseño y migraciones.

```
dotnet add package Microsoft.EntityFrameworkCore.Design
```

## JWT (Autenticación y autorización)

```
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer
```

- Generar tokens JWT desde C#:

```
dotnet add package System.IdentityModel.Tokens.Jwt
```

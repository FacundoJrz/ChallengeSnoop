# ?? Quick Reference - ChallengeSnoop Restructured

## ?? Dónde Encontrar Cada Cosa

### ?? Quiero modificar...

| Necesidad | Archivo | Ruta |
|-----------|---------|------|
| Endpoints HTTP | AuthController.cs | `Controllers/` |
| Endpoint GET stats | ProfileController.cs | `Controllers/` |
| Autenticación con Google | AuthenticationService.cs | `Logic/Services/` |
| Lógica de partida | GameService.cs | `Logic/Services/` |
| Reglas del juego (X,O) | GameLogicService.cs | `Logic/Services/` |
| Sistema de matchmaking | MatchmakingService.cs | `Logic/Services/` |
| Evento WebSocket | GameHub.cs | `Hubs/` |
| Modelo Usuario | User.cs | `Models/Entities/` |
| Modelo Partida | GameMatch.cs | `Models/Entities/` |
| Modelo Estadísticas | GameStatistic.cs | `Models/Entities/` |
| DTO Autenticación | AuthResponse.cs | `Models/DTOs/` |
| DTO Stats | UserStatsResponse.cs | `Models/DTOs/` |
| Configuración JWT | JwtSettings.cs | `Models/Configuration/` |
| Configuración Google | GoogleOAuthSettings.cs | `Models/Configuration/` |
| Acceso a Usuarios | UserRepository.cs | `DataAccess/Repositories/` |
| Acceso a Partidas | GameMatchRepository.cs | `DataAccess/Repositories/` |
| Acceso a Estadísticas | GameStatisticRepository.cs | `DataAccess/Repositories/` |
| DbContext | AppDbContext.cs | `DataAccess/` |

---

## ?? Imports Rápidos

```csharp
// Servicios
using ChallengeSnoop.Logic.Services;

// Modelos
using ChallengeSnoop.Models.Entities;
using ChallengeSnoop.Models.DTOs;
using ChallengeSnoop.Models.Configuration;

// Acceso a datos
using ChallengeSnoop.DataAccess.Repositories;
using ChallengeSnoop.DataAccess;
```

---

## ?? Inyección de Dependencias

```csharp
// En Program.cs, todos estos están registrados:
IUserRepository
IGameMatchRepository
IGameStatisticRepository
IAuthenticationService
IGameService
IGameLogicService
IMatchmakingService
```

**Uso en Constructor:**
```csharp
public class MiController(IGameService gameService, ILogger<MiController> logger)
{
    // _gameService está listo para usar
}
```

---

## ?? Navegación de Carpetas

```
Controllers/           ? HTTP endpoints aquí
Logic/Services/        ? Toda la lógica de negocio aquí
Models/Entities/       ? Modelos de BD aquí
Models/DTOs/           ? Objetos de transferencia aquí
Models/Configuration/  ? Configuración aquí
DataAccess/            ? DbContext aquí
DataAccess/Repositories/ ? Acceso a BD aquí
Hubs/                  ? WebSocket/SignalR aquí
```

---

## ?? Comandos Útiles

```bash
# Build
dotnet build
dotnet clean && dotnet build

# Run
dotnet run

# Database
dotnet ef migrations add NombreMigracion
dotnet ef database update
dotnet ef database drop

# Test
dotnet test

# Publish
dotnet publish -c Release
```

---

## ?? Autenticación Rápida

### Google OAuth Flow
```
1. Cliente: envia google_token a POST /api/auth/google
2. AuthController: llama a AuthenticationService
3. AuthenticationService: valida con Google
4. Crea/obtiene usuario en UserRepository
5. Genera JWT
6. Retorna JWT al cliente
```

### JWT Validation
```
1. Cliente: envia JWT en header Authorization: Bearer <token>
2. AuthenticationService.ValidateJwtToken() lo valida
3. Si es válido, obtiene ClaimsPrincipal con datos del user
```

---

## ?? GameHub Quick Reference

### Métodos disponibles

```csharp
// Cliente ? Servidor
await connection.invoke("Authenticate", token);
await connection.invoke("SearchGame");
await connection.invoke("MakeMove", matchId, position, player);

// Servidor ? Cliente
connection.on("AuthenticationSuccess", (userId) => {...});
connection.on("SearchingGame", (message) => {...});
connection.on("GameStarted", (data) => {...});
connection.on("MoveMade", (data) => {...});
connection.on("GameEnded", (data) => {...});
connection.on("Error", (message) => {...});
```

---

## ?? Modelos de Datos

### User
```csharp
public int Id;
public string Email;
public string Username;
public string? AvatarUrl;
public DateTime CreatedAt;
public DateTime UpdatedAt;
```

### GameMatch
```csharp
public int Id;
public int Player1Id;
public int Player2Id;
public int? WinnerId;
public bool IsDraw;
public string? Board; // JSON
public DateTime CreatedAt;
public DateTime? EndedAt;
```

### GameStatistic
```csharp
public int Id;
public int UserId;
public int Wins;
public int Losses;
public int Draws;
public DateTime UpdatedAt;
```

---

## ?? Troubleshooting Rápido

| Problema | Solución |
|----------|----------|
| "Namespace not found" | `dotnet clean && dotnet build` |
| "Cannot connect to DB" | Verifica MySQL esté corriendo y connection string |
| "JWT expired" | Genera token nuevo con menor ExpirationMinutes |
| "Google token invalid" | Verifica que ClientId es correcto en appsettings |
| "Build fails" | Lee los errores de compilación y namespaces |

---

## ?? Agregar Nueva Funcionalidad

### 1. Nuevo Service
```
1. Crear archivo en Logic/Services/INewService.cs
2. Crear implementación en Logic/Services/NewService.cs
3. Registrar en Program.cs: builder.Services.AddScoped<INewService, NewService>();
4. Inyectar en Controller o Hub
```

### 2. Nuevo Repository
```
1. Crear interfaz en DataAccess/Repositories/INewRepository.cs
2. Crear implementación en DataAccess/Repositories/NewRepository.cs
3. Registrar en Program.cs
4. Usar en Services
```

### 3. Nueva Entidad
```
1. Crear en Models/Entities/NewEntity.cs
2. Agregar DbSet<NewEntity> en AppDbContext
3. Crear migración: dotnet ef migrations add AddNewEntity
4. Crear repositorio e interfaces
```

### 4. Nuevo Endpoint
```
1. Crear método en Controller
2. Inyectar servicio necesario
3. Decorar con [HttpGet/Post/Put/Delete]
4. Retornar IActionResult
```

---

## ?? Contacto Rápido

- ?? Documentación: `README.md`
- ??? Estructura: `FOLDER_STRUCTURE_GUIDE.md`
- ?? Setup: `POST_RESTRUCTURING_SETUP.md`
- ?? Cambios: `RESTRUCTURING_SUMMARY.md`
- ? Completo: `RESTRUCTURING_COMPLETE.md`
- ?? Antes/Después: `BEFORE_AFTER_COMPARISON.md`

---

**Última actualización**: 2024
**Status**: ? Ready to use

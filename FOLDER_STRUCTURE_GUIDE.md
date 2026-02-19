# ??? Guía de Carpetas - ChallengeSnoop

## ?? Estructura de Carpetas

```
ChallengeSnoop/
?
??? ?? Controllers/
?   ??? AuthController.cs         ? Autenticación con Google y JWT
?   ??? ProfileController.cs      ? Estadísticas de usuario
?
??? ?? Logic/
?   ??? Services/
?       ??? IGameService.cs / GameService.cs              ? Lógica de partidas
?       ??? IAuthenticationService.cs / AuthenticationService.cs  ? Autenticación
?       ??? IGameLogicService.cs / GameLogicService.cs    ? Reglas del juego
?       ??? IMatchmakingService.cs / MatchmakingService.cs ? Matchmaking
?
??? ?? Models/
?   ??? Entities/
?   ?   ??? User.cs               ? Usuario con partidas y estadísticas
?   ?   ??? GameMatch.cs          ? Partida (jugadores, ganador, tablero)
?   ?   ??? GameStatistic.cs      ? Estadísticas del usuario
?   ?
?   ??? DTOs/
?   ?   ??? AuthResponse.cs       ? Respuesta de autenticación
?   ?   ??? GameMoveDto.cs        ? Movimiento (posición, jugador)
?   ?   ??? GoogleTokenRequest.cs ? Request de Google
?   ?   ??? MatchHistoryDto.cs    ? Historial de partida individual
?   ?   ??? UserStatsResponse.cs  ? Estadísticas completas del usuario
?   ?
?   ??? Configuration/
?       ??? JwtSettings.cs        ? Configuración de JWT
?       ??? GoogleOAuthSettings.cs ? Configuración de Google OAuth
?
??? ?? DataAccess/
?   ??? AppDbContext.cs           ? Entity Framework DbContext
?   ??? Repositories/
?       ??? IUserRepository.cs / UserRepository.cs              ? Acceso a usuarios
?       ??? IGameMatchRepository.cs / GameMatchRepository.cs    ? Acceso a partidas
?       ??? IGameStatisticRepository.cs / GameStatisticRepository.cs ? Acceso a estadísticas
?
??? ?? Hubs/
?   ??? GameHub.cs                ? SignalR Hub para juego en tiempo real
?
??? Program.cs                    ? Configuración de la aplicación
??? appsettings.json              ? Configuración de ambiente
??? (otros archivos)
```

---

## ?? Flujo de Datos

### 1?? **Autenticación** (Controllers ? Logic ? DataAccess)
```
POST /api/auth/google
    ?
AuthController.AuthenticateWithGoogle()
    ?
IAuthenticationService.ValidateGoogleTokenAsync()
    ?
IUserRepository.GetByEmailAsync()
IGameStatisticRepository.CreateAsync()
    ?
Retorna JWT
```

### 2?? **Obtener Estadísticas** (Controllers ? Logic ? DataAccess)
```
GET /api/profile/stats
    ?
ProfileController.GetStats() [Requiere JWT]
    ?
IGameService.GetUserStatsAsync()
    ?
IUserRepository.GetByIdAsync()
IGameStatisticRepository.GetByUserIdAsync()
IGameMatchRepository.GetUserMatchesAsync()
    ?
Retorna UserStatsResponse
```

### 3?? **Juego en Tiempo Real** (Hubs ? Logic ? DataAccess)
```
WebSocket: /hubs/game
    ?
GameHub.Authenticate() ? Valida JWT
GameHub.SearchGame() ? Busca oponente
    ?
IMatchmakingService.AddPlayerToQueue()
IMatchmakingService.FindMatch()
    ?
IGameService.CreateMatchAsync()
    ?
GameHub.MakeMove() ? Valida y aplica movimiento
    ?
IGameLogicService.CheckWinner()
IGameLogicService.IsBoardFull()
    ?
IGameService.EndMatchAsync() ? Actualiza estadísticas
    ?
IGameStatisticRepository.UpdateAsync()
```

---

## ?? Relaciones de Inyección de Dependencias

```
Program.cs (Configuración)
    ?
builder.Services.AddScoped<IUserRepository, UserRepository>()
builder.Services.AddScoped<IGameMatchRepository, GameMatchRepository>()
builder.Services.AddScoped<IGameStatisticRepository, GameStatisticRepository>()
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>()
builder.Services.AddScoped<IGameService, GameService>()
builder.Services.AddScoped<IGameLogicService, GameLogicService>()
builder.Services.AddSingleton<IMatchmakingService, MatchmakingService>()
    ?
Controllers / Hubs (Reciben inyecciones)
    ?
Services (Utilizan repositories)
    ?
Repositories (Acceden a DbContext)
    ?
DbContext (Accede a MySQL)
```

---

## ?? Convenciones Utilizadas

| Patrón | Ejemplo | Ubicación |
|--------|---------|-----------|
| **Interfaz** | `IUserRepository` | `DataAccess/Repositories/` |
| **Implementación** | `UserRepository` | `DataAccess/Repositories/` |
| **DTO** | `UserStatsResponse` | `Models/DTOs/` |
| **Entity** | `User` | `Models/Entities/` |
| **Configuration** | `JwtSettings` | `Models/Configuration/` |
| **Service Interface** | `IGameService` | `Logic/Services/` |
| **Service Implementation** | `GameService` | `Logic/Services/` |

---

## ?? Búsqueda Rápida

¿Necesitas...? ? Ve a...

- ?? **Autenticación** ? `Logic/Services/AuthenticationService.cs`
- ?? **Lógica del juego** ? `Logic/Services/GameLogicService.cs`
- ?? **Datos de usuarios** ? `DataAccess/Repositories/UserRepository.cs`
- ?? **Estadísticas** ? `DataAccess/Repositories/GameStatisticRepository.cs`
- ?? **Partidas en vivo** ? `Hubs/GameHub.cs`
- ?? **Configuración JWT** ? `Models/Configuration/JwtSettings.cs`
- ?? **Modelo de datos** ? `Models/Entities/`
- ?? **API REST** ? `Controllers/`
- ?? **Base de datos** ? `DataAccess/AppDbContext.cs`

---

## ? Checklist de Migración

- ? Carpetas creadas: Controllers, Logic, Models, DataAccess, Hubs
- ? Archivos migrados con namespaces actualizados
- ? Program.cs actualizado
- ? Dependencias inyectadas correctamente
- ? Proyecto compila sin errores
- ? Funcionalidad preservada

---

**Última actualización**: 2024

# ChallengeSnoop - Ta-Te-Ti Multijugador Backend

## ?? Descripción

Backend profesional de una aplicación web multijugador del clásico juego Ta-Te-Ti (Tic-Tac-Toe) construido con .NET 8, Entity Framework Core, SignalR y MySQL.

## ??? Arquitectura

La solución implementa una **Arquitectura en Capas Estricta** con 4 capas principales:

```
??? Controllers/        # Capa de Presentación - HTTP REST
??? Logic/             # Capa de Lógica de Negocio (Services)
??? Models/            # Capa de Modelos (Entities, DTOs, Configuración)
??? DataAccess/        # Capa de Acceso a Datos (Repositories, DbContext)
??? Hubs/              # SignalR Hub para comunicación en tiempo real
```

### Estructura detallada:

```
Controllers/
??? AuthController.cs         # Autenticación con Google y JWT
??? ProfileController.cs       # Estadísticas y perfil de usuario

Logic/Services/
??? AuthenticationService.cs    # Validación de tokens y generación JWT
??? GameService.cs              # Lógica de partidas
??? GameLogicService.cs         # Reglas del juego Ta-Te-Ti
??? MatchmakingService.cs       # Sistema de búsqueda de oponentes

Models/
??? Entities/
?   ??? User.cs                 # Entidad Usuario
?   ??? GameMatch.cs            # Entidad Partida
?   ??? GameStatistic.cs        # Entidad Estadísticas
??? DTOs/
?   ??? AuthResponse.cs         # Respuesta de autenticación
?   ??? GameMoveDto.cs          # Movimiento en el juego
?   ??? GoogleTokenRequest.cs   # Request de token de Google
?   ??? MatchHistoryDto.cs      # Historial de partidas
?   ??? UserStatsResponse.cs    # Estadísticas del usuario
??? Configuration/
    ??? JwtSettings.cs          # Configuración JWT
    ??? GoogleOAuthSettings.cs  # Configuración Google OAuth

DataAccess/
??? AppDbContext.cs             # Entity Framework DbContext
??? Repositories/
    ??? IUserRepository.cs          # Interfaz repositorio usuarios
    ??? UserRepository.cs           # Implementación repositorio usuarios
    ??? IGameMatchRepository.cs     # Interfaz repositorio partidas
    ??? GameMatchRepository.cs      # Implementación repositorio partidas
    ??? IGameStatisticRepository.cs # Interfaz repositorio estadísticas
    ??? GameStatisticRepository.cs  # Implementación repositorio estadísticas

Hubs/
??? GameHub.cs                  # SignalR Hub para juego en tiempo real
```

## ?? Stack Tecnológico

- **Runtime**: .NET 8.0
- **Lenguaje**: C# 12.0
- **API**: ASP.NET Core Web API
- **Base de Datos**: MySQL 8.0+
- **ORM**: Entity Framework Core 8.0
- **Tiempo Real**: SignalR (WebSockets)
- **Autenticación**: JWT Bearer + Google OAuth 2.0
- **Validación**: FluentValidation

## ?? Instalación y Configuración

### Prerrequisitos

- .NET 8.0 SDK
- MySQL 8.0 o superior
- Visual Studio 2022 o Visual Studio Code

### Pasos de Instalación

1. **Clonar el repositorio**
   ```bash
   git clone <repository-url>
   cd ChallengeSnoop
   ```

2. **Restaurar paquetes NuGet**
   ```bash
   dotnet restore
   ```

3. **Configurar la base de datos**
   
   Editar `appsettings.json` con tus credenciales de MySQL:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=localhost;Database=ChallengeSnoop;User=root;Password=tu_contraseña;"
     },
     "JwtSettings": {
       "SecretKey": "CAMBIAR_POR_UNA_CLAVE_SEGURA_DE_MIN_32_CARACTERES",
       "Issuer": "ChallengeSnoop",
       "Audience": "ChallengeSnoop",
       "ExpirationMinutes": 1440
     },
     "GoogleOAuth": {
       "ClientId": "TU_GOOGLE_CLIENT_ID"
     }
   }
   ```

4. **Crear y ejecutar migraciones**
   ```bash
   dotnet ef database update
   ```
   O si es la primera vez:
   ```bash
   dotnet ef migrations add InitialMigration
   dotnet ef database update
   ```

5. **Ejecutar la aplicación**
   ```bash
   dotnet run
   ```

   La API estará disponible en `https://localhost:5001` o `http://localhost:5000`

## ?? Configuración de Google OAuth

1. Ir a [Google Cloud Console](https://console.cloud.google.com/)
2. Crear un nuevo proyecto
3. Habilitar la API "Google+ API"
4. Crear credenciales OAuth 2.0 (Aplicación web)
5. Configurar los orígenes autorizados y URIs de redirección
6. Copiar el Client ID en `appsettings.json`

## ?? Endpoints de la API

### Autenticación

#### `POST /api/auth/google`
Autentica un usuario con token de Google y retorna JWT.

**Request:**
```json
{
  "token": "google_id_token_aqui"
}
```

**Response (200 OK):**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

### Perfil y Estadísticas

#### `GET /api/profile/stats`
Obtiene las estadísticas y el historial de partidas del usuario autenticado.

**Headers:**
```
Authorization: Bearer <JWT_TOKEN>
```

**Response (200 OK):**
```json
{
  "username": "DevCandidate",
  "wins": 12,
  "losses": 5,
  "draws": 2,
  "match_history": [
    {
      "opponent": "Jugador2",
      "result": "WIN",
      "date": "2023-10-27T10:00:00Z"
    },
    {
      "opponent": "Jugador3",
      "result": "LOSS",
      "date": "2023-10-26T15:30:00Z"
    },
    {
      "opponent": "Jugador1",
      "result": "DRAW",
      "date": "2023-10-25T12:00:00Z"
    }
  ]
}
```

## ?? SignalR Hub - Comunicación en Tiempo Real

### Conexión
```javascript
// El cliente debe autenticarse primero
const connection = new signalR.HubConnectionBuilder()
    .withUrl("https://localhost:5001/hubs/game?access_token=<JWT_TOKEN>")
    .withAutomaticReconnect()
    .build();

await connection.start();
```

### Eventos del Cliente

#### `Authenticate(token: string)`
Autentica la conexión con un token JWT.

#### `SearchGame()`
Busca un oponente para jugar. Si hay otro jugador esperando, se inicia automáticamente una partida.

**Respuestas del servidor:**
- `SearchingGame`: El usuario está esperando un oponente
- `GameStarted`: Se encontró oponente y la partida ha comenzado
  ```javascript
  {
    matchId: 1,
    player: "X",  // o "O"
    opponent: 123,  // ID del oponente
    board: [null, null, null, null, null, null, null, null, null]
  }
  ```

#### `MakeMove(matchId: int, position: int, player: string)`
Realiza un movimiento en el tablero.

- `matchId`: ID de la partida
- `position`: Posición en el tablero (0-8)
- `player`: "X" o "O"

**Respuestas del servidor:**
- `MoveMade`: El movimiento fue válido
  ```javascript
  {
    position: 4,
    player: "X",
    board: [null, null, null, null, "X", null, null, null, null],
    nextTurn: "O"
  }
  ```
- `GameEnded`: La partida terminó
  ```javascript
  {
    result: "PLAYER1_WIN",  // o "PLAYER2_WIN", "DRAW"
    winner: 123,  // ID del ganador o null si es empate
    board: [...]
  }
  ```
- `Error`: Hubo un error en el movimiento

## ??? Modelo de Datos

### User
- `Id` (int, PK): Identificador único
- `Email` (string, UNIQUE): Email del usuario
- `Username` (string): Nombre de usuario
- `AvatarUrl` (string?): URL del avatar
- `CreatedAt` (DateTime): Fecha de creación
- `UpdatedAt` (DateTime): Última actualización

### GameMatch
- `Id` (int, PK): Identificador único
- `Player1Id` (int, FK): ID del jugador 1
- `Player2Id` (int, FK): ID del jugador 2
- `WinnerId` (int?, FK): ID del ganador (null si es empate)
- `IsDraw` (bool): Indica si fue empate
- `Board` (string): JSON con el estado del tablero
- `CreatedAt` (DateTime): Fecha de inicio
- `EndedAt` (DateTime?): Fecha de finalización

### GameStatistic
- `Id` (int, PK): Identificador único
- `UserId` (int, FK, UNIQUE): ID del usuario
- `Wins` (int): Total de victorias
- `Losses` (int): Total de derrotas
- `Draws` (int): Total de empates
- `UpdatedAt` (DateTime): Última actualización

## ?? Seguridad

### Autenticación
- **Google OAuth 2.0**: Validación de tokens de Google contra servidores de Google
- **JWT Bearer**: Token propio generado tras validación de Google
- **Expiración**: Configurable en `appsettings.json` (default: 24 horas)

### Autorización
- Todos los endpoints privados requieren JWT válido
- El SignalR Hub valida JWT en cada conexión
- Imposible jugar sin autenticación

### Secretos
- Ningún secreto debe estar hardcodeado en el código
- Usar `appsettings.json` para desarrollo
- Usar variables de entorno o Azure Key Vault para producción

## ?? Patrones de Diseño Implementados

### 1. Patrón Repository
Abstracción de acceso a datos para facilitar testing y cambios de BD.

```csharp
public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByEmailAsync(string email);
    Task<User> CreateAsync(User user);
    Task<User> UpdateAsync(User user);
    Task DeleteAsync(int id);
}
```

### 2. Inyección de Dependencias
Configurado en `Program.cs` para facilitar testing y mantenibilidad.

```csharp
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
```

### 3. Data Transfer Objects (DTOs)
Separación entre modelos de entidad y objetos de transferencia de datos.

### 4. Arquitectura en Capas
- **Controllers**: HTTP requests/responses
- **Services**: Lógica de negocio
- **Repositories**: Acceso a datos
- **Entities**: Modelos de dominio

### 5. Patrón Hub (SignalR)
Comunicación bidireccional en tiempo real para el juego multijugador.

## ?? Testing

Para agregar testing (recomendado):

```bash
dotnet add package xunit
dotnet add package Moq
dotnet add package FluentAssertions
```

Crear carpeta `Tests/` con:
```
Tests/
  ??? Services/
  ?   ??? GameLogicServiceTests.cs
  ?   ??? AuthenticationServiceTests.cs
  ?   ??? GameServiceTests.cs
  ??? Repositories/
  ??? Controllers/
```

## ?? Transacciones y Consistencia

El `GameService.EndMatchAsync` actualiza estadísticas de forma transaccional:
- Actualiza la partida en BD
- Actualiza estadísticas de ambos jugadores
- Todo en una transacción ACID

## ?? Consideraciones de Producción

1. **Base de Datos**:
   - Usar MySQL en servidor dedicado
   - Configurar backups automáticos
   - Activar SSL para conexiones

2. **Seguridad**:
   - Cambiar `SecretKey` de JWT a valor seguro
   - Usar HTTPS en todos los endpoints
   - Implementar rate limiting
   - Validar entrada de usuarios

3. **Escalabilidad**:
   - Considerar Redis para caché de sesiones
   - Usar Azure SignalR Service para escalar horizontalmente
   - Implementar lazy loading para relaciones

4. **Logging y Monitoreo**:
   - Implementar Application Insights
   - Monitorear errores y performance
   - Auditar cambios importantes

5. **CI/CD**:
   - Usar GitHub Actions o Azure Pipelines
   - Ejecutar tests automáticamente
   - Desplegar a Azure App Service o AKS

## ?? Notas de Desarrollo

- El estado del juego se mantiene en memoria durante la partida
- Las estadísticas se persisten en BD al finalizar
- El matching es simple (FIFO), se puede mejorar con ELO o ratings
- Considerar implementar timeout para jugadores inactivos

## ?? Licencia

Este proyecto es de código abierto bajo licencia MIT.

## ?? Autor

Arquitecto de Software .NET Senior

---

**Versión**: 1.0.0  
**Última actualización**: 2024

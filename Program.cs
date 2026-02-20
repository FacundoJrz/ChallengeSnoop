using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using ChallengeSnoop.DataAccess;
using ChallengeSnoop.DataAccess.Repositories;
using ChallengeSnoop.Logic;
using ChallengeSnoop.Hubs;

var builder = WebApplication.CreateBuilder(args);

// 1. Configuración de Base de Datos (MySQL)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// 2. Inyección de Dependencias (Capa DataAccess)
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IGameMatchRepository, GameMatchRepository>();
builder.Services.AddScoped<IGameStatisticRepository, GameStatisticRepository>();

// 3. Inyección de Dependencias (Capa Lógica)
// Singletons: Viven toda la vida de la app (necesario para mantener el estado en memoria)
builder.Services.AddSingleton<MatchmakingService>();
builder.Services.AddSingleton<GameLogicService>();

// Scoped: Se crea uno nuevo por cada petición HTTP (para guardar en BD de forma segura)
builder.Services.AddScoped<GameService>();
builder.Services.AddScoped<AuthenticationService>();

// 4. Configuración de CORS (Vital para SignalR y React)
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", builder =>
    {
        builder.WithOrigins("http://localhost:3000") // Tu URL de React
               .AllowAnyMethod()
               .AllowAnyHeader()
               .AllowCredentials(); // OBLIGATORIO para SignalR (WebSockets)
    });
});

// 5. Configuración de Autenticación con JWT
var jwtKey = builder.Configuration["JwtSettings:Secret"] ?? "TuSuperClaveSecretaMuyLarga123456789";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateIssuer = false,
            ValidateAudience = false,
        };

        // TRAMPA TRAINEE: SignalR en el navegador no puede enviar el token por los Headers
        // Lo envía por la query string (?access_token=...). Hay que interceptarlo aquí.
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                var path = context.HttpContext.Request.Path;

                // Si la petición va dirigida a nuestro Hub, tomamos el token de la URL
                if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/gamehub"))
                {
                    context.Token = accessToken;
                }
                return Task.CompletedTask;
            }
        };
    });

// 6. Agregar Controladores y SignalR
builder.Services.AddControllers();
builder.Services.AddSignalR();

var app = builder.Build();

// 7. Pipeline de Middlewares (El orden importa)
app.UseCors("CorsPolicy");

app.UseAuthentication(); // Primero saber quién eres
app.UseAuthorization();  // Luego saber si tienes permiso

app.MapControllers();

// 8. Mapear el Hub de SignalR
app.MapHub<GameHub>("/gamehub");

app.Run();
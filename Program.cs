using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models; // <-- NUEVO USING NECESARIO PARA SWAGGER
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
builder.Services.AddSingleton<MatchmakingService>();
builder.Services.AddSingleton<GameLogicService>();
builder.Services.AddScoped<GameService>();
builder.Services.AddScoped<AuthenticationService>();

// 4. Configuración de CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", builder =>
    {
        builder.WithOrigins("http://localhost:5173")
               .AllowAnyMethod()
               .AllowAnyHeader()
               .AllowCredentials();
    });
});

// 5. Configuración de Autenticación con JWT
var jwtKey = builder.Configuration["JwtSettings:SecretKey"] ?? "TuSuperClaveSecretaMuyLarga123456789";
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateIssuer = false,
            ValidateAudience = false,
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                var path = context.HttpContext.Request.Path;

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

// --- INICIO CONFIGURACIÓN SWAGGER ---
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "TaTeTi Arena API", Version = "v1" });

    // Configuración para que Swagger permita probar endpoints con JWT
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Autenticación JWT. Ingresa 'Bearer' [espacio] y luego tu token. Ejemplo: 'Bearer eyJhb...'",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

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
// --- FIN CONFIGURACIÓN SWAGGER ---

var app = builder.Build();

// --- INICIO MIDDLEWARE SWAGGER ---
// Activamos Swagger solo en entorno de desarrollo
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "TaTeTi Arena API v1"));
}
// --- FIN MIDDLEWARE SWAGGER ---

// 7. Pipeline de Middlewares (El orden importa)
app.UseCors("CorsPolicy");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// 8. Mapear el Hub de SignalR
app.MapHub<GameHub>("/gamehub");

app.Run();
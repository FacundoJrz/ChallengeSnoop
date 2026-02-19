# ?? Post-Reestructuración: Pasos a Seguir

Después de esta reestructuración, sigue estos pasos para asegurar que todo funciona correctamente:

---

## 1?? Limpiar y Reconstruir

```bash
# Ir a la carpeta del proyecto
cd ChallengeSnoop

# Limpiar archivos compilados
dotnet clean

# Restaurar paquetes NuGet
dotnet restore

# Reconstruir la solución
dotnet build
```

---

## 2?? Crear/Actualizar la Base de Datos

### Opción A: Si es la primera vez (desarrollo)

```bash
# Crear una nueva migración inicial
dotnet ef migrations add InitialMigration

# Aplicar la migración a la BD
dotnet ef database update
```

### Opción B: Si ya existe una BD

```bash
# Ver el estado de migraciones
dotnet ef migrations list

# Eliminar BD y recrearla (solo desarrollo)
dotnet ef database drop
dotnet ef database update
```

### Opción C: Script SQL directo

Si prefieres crear la BD manualmente con SQL, usa el script proporcionado en la documentación.

---

## 3?? Configuración de appsettings.json

Asegúrate de que tu `appsettings.json` esté configurado correctamente:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=ChallengeSnoop;User=root;Password=tu_contraseña;"
  },
  "JwtSettings": {
    "SecretKey": "TU_CLAVE_SEGURA_MINIMO_32_CARACTERES",
    "Issuer": "ChallengeSnoop",
    "Audience": "ChallengeSnoop",
    "ExpirationMinutes": 1440
  },
  "GoogleOAuth": {
    "ClientId": "TU_GOOGLE_CLIENT_ID"
  }
}
```

---

## 4?? Ejecutar la Aplicación

```bash
# Ejecutar en desarrollo
dotnet run

# La API estará disponible en:
# https://localhost:7001 (HTTPS)
# http://localhost:5000 (HTTP)

# Swagger estará en:
# https://localhost:7001/swagger/index.html
```

---

## 5?? Verificar que Todo Funciona

### ? Endpoints HTTP

```bash
# Autenticación (obtener JWT)
curl -X POST https://localhost:7001/api/auth/google \
  -H "Content-Type: application/json" \
  -d '{"token":"google_id_token_aqui"}'

# Obtener estadísticas (requiere JWT)
curl -X GET https://localhost:7001/api/profile/stats \
  -H "Authorization: Bearer <JWT_TOKEN>"
```

### ? SignalR WebSocket

Usa tu cliente (JavaScript, etc.) para conectar:

```javascript
const connection = new signalR.HubConnectionBuilder()
    .withUrl("https://localhost:7001/hubs/game?access_token=<JWT_TOKEN>")
    .withAutomaticReconnect()
    .build();

await connection.start();
console.log("Conectado al GameHub");
```

---

## 6?? Troubleshooting Común

### Error: "El tipo o el nombre del espacio de nombres no existe"

**Causa**: Namespaces no actualizados en algún archivo
**Solución**: 
```bash
dotnet clean
dotnet build
```

### Error: "Cannot connect to MySQL server"

**Causa**: Base de datos no configurada
**Solución**:
1. Verifica que MySQL está corriendo
2. Verifica la connection string en `appsettings.json`
3. Crea la BD y ejecuta migraciones

### Error: "JWT validation failed"

**Causa**: Token expirado o configuración JWT incorrecta
**Solución**:
1. Genera un token nuevo
2. Verifica que `SecretKey` tiene mínimo 32 caracteres
3. Verifica que `Issuer` y `Audience` coinciden en la validación

---

## 7?? Próximos Pasos (Recomendado)

### Para Desarrollo

```bash
# Instalar herramientas útiles
dotnet tool install -g dotnet-ef

# Instalar paquetes para testing
dotnet add package xunit
dotnet add package Moq
dotnet add package FluentAssertions
```

### Para Producción

```bash
# Publicar la aplicación
dotnet publish -c Release

# Usar Azure o Docker para deployment
```

---

## ?? Checklist Final

- ? Proyecto limpio y reconstruido
- ? Migraciones de BD ejecutadas
- ? `appsettings.json` configurado
- ? Servidor ejecutándose sin errores
- ? Endpoints HTTP respondiendo
- ? WebSocket SignalR conectando
- ? Autenticación con Google funcionando
- ? JWT siendo generado correctamente

---

## ?? Soporte

Si encuentras problemas:

1. Revisa los logs en la consola
2. Verifica `appsettings.json`
3. Asegúrate de que MySQL esté corriendo
4. Ejecuta `dotnet clean && dotnet build`
5. Revisa la sección Troubleshooting arriba

---

**Fecha**: 2024  
**Status**: ? Listo para usar

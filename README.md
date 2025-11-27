# MiniApi

Proyecto ejemplo de API mínima en .NET (MiniApi).

Descripción
- **MiniApi** es una API REST simple que gestiona productos (CRUD). El código usa un enfoque ligero con controladores, contexto EF y servicios.

Estructura clave
- `MiniApi/Controllers/ProductsController.cs` : endpoints de productos.
- `MiniApi/Data/ProductDbContext.cs` : contexto de EF Core.
- `MiniApi/Repositories` : implementación de repositorios.
- `MiniApi/Service` : lógica de negocio.

Requisitos
- .NET SDK (versión 10.0 o la versión target del proyecto). Verifique con:

```
dotnet --version
```

Instalación y ejecución
1. Restaurar dependencias y compilar:

```
dotnet restore
dotnet build
```

2. Ejecutar la API (desde la carpeta raíz o desde `MiniApi`):

```
dotnet run --project MiniApi
```

3. La API por defecto escucha en `http://localhost:5000` / `https://localhost:5001` (según configuración). También puede usar el archivo `MiniApi/Properties/launchSettings.json` para perfiles de ejecución.

Base de datos y migraciones (Entity Framework Core)
- Si el proyecto usa EF Core y migrations (ver carpeta `Migrations/`), instale `dotnet-ef` si no lo tiene:

```
dotnet tool install --global dotnet-ef
```

- Para añadir una migración:

```
dotnet ef migrations add NombreMigracion --project MiniApi --startup-project MiniApi
```

- Para aplicar migraciones (update database):

```
dotnet ef database update --project MiniApi --startup-project MiniApi
```

Configuración
- Las cadenas de conexión y otros ajustes se encuentran en `appsettings.json` / `appsettings.Development.json` dentro de la carpeta `MiniApi`.
- Para entornos productivos, use variables de entorno o Azure Key Vault. Evite subir secretos a git.

Endpoints principales (ejemplos)
- Listar productos: `GET /api/products`
- Obtener producto: `GET /api/products/{id}`
- Crear producto: `POST /api/products` (JSON en body)
- Actualizar producto: `PUT /api/products/{id}` (JSON en body)
- Eliminar producto: `DELETE /api/products/{id}`

Ejemplo con `curl`:

```
# Obtener todos
curl http://localhost:5000/api/products

# Crear
curl -X POST http://localhost:5000/api/products -H "Content-Type: application/json" -d "{ \"name\": \"Producto A\", \"price\": 9.99 }"
```

Logs
- La carpeta `logs/` se utiliza en el proyecto para archivos de log (si existe). Asegúrese de revisar `appsettings.json` para la configuración del logging.

Buenas prácticas
- No subir archivos de configuración sensibles (`appsettings.Development.json`, secretos locales).
- Mantener `bin/` y `obj/` fuera del control de versiones.

Contribuir
- Abra un issue o haga un fork y envíe pull requests. Siga el estilo y pruebas del proyecto.

Licencia
- Añada la licencia que prefiera (por ejemplo MIT) en un archivo `LICENSE` si desea abrir el proyecto.

Contactar
- Si necesita ayuda con la ejecución o CI/CD, indíqueme qué plataforma usa y le indico pasos específicos.

# Cotizador Laser

Base inicial para cotizar productos fabricados con cortadora laser de 20W usando ASP.NET Core Web API, Entity Framework Core, SQLite y Blazor.

## Proyectos

- `src/CotizadorLaser.Api`: API HTTP con SQLite, materiales, configuracion operativa y cotizaciones.
- `src/CotizadorLaser.Web`: interfaz Blazor con paginas separadas para cotizar, administrar materiales, configuracion y cotizaciones guardadas.

## Flujo de trabajo

1. La API aplica migraciones de Entity Framework Core al iniciar y luego siembra materiales iniciales para madera y cuero si la base esta vacia.
2. La UI consulta materiales, configuracion y cotizaciones desde endpoints HTTP.
3. La UI puede crear, editar o eliminar materiales y cotizaciones guardadas.

## Migraciones EF Core

El repo usa una herramienta local definida en `dotnet-tools.json`.

```powershell
dotnet tool restore
dotnet ef migrations add NombreDeLaMigracion --project src/CotizadorLaser.Api --startup-project src/CotizadorLaser.Api --output-dir Data/Migrations
dotnet ef database update --project src/CotizadorLaser.Api --startup-project src/CotizadorLaser.Api
```

La API tambien ejecuta `Database.Migrate()` al iniciar para aplicar las migraciones pendientes en desarrollo.

## Comandos esperados

```powershell
dotnet tool restore
dotnet restore
dotnet build CotizadorLaser.sln
dotnet run --project src/CotizadorLaser.Api --launch-profile http
dotnet run --project src/CotizadorLaser.Web --launch-profile http
```

## Arranque automatico en otra PC

Si la otra PC ya tiene el SDK de .NET 10 disponible en `PATH`, puedes compilar y levantar todo con cualquiera de estos comandos desde la raiz del repo:

```powershell
.\start-cotizador.ps1
```

o bien:

```cmd
start-cotizador.cmd
```

El script:

- restaura herramientas locales
- restaura paquetes NuGet
- compila la solucion
- levanta la API en `http://localhost:5201`
- levanta Blazor en `http://localhost:5202`

Opciones utiles:

```powershell
.\start-cotizador.ps1 -NoLaunch
.\start-cotizador.ps1 -SkipToolRestore
.\start-cotizador.ps1 -SkipRestore -SkipBuild
```

## Publicar en un repositorio nuevo

Si la PC destino ya tiene Git instalado y acceso al remoto configurado, puedes inicializar el repo local, crear el commit y hacer push a este remoto:

`git@github.com:GudielArias/cotizador-laser.git`

Comando rapido:

```cmd
publish-repo.cmd "Initial commit"
```

O con PowerShell:

```powershell
.\publish-repo.ps1 -CommitMessage "Initial commit"
```

El script hace automaticamente:

- `git init` si aun no existe `.git`
- `git add .`
- `git commit -m ...`
- `git branch -M main`
- configura `origin`
- `git push -u origin main`
param(
    [switch]$SkipToolRestore,
    [switch]$SkipRestore,
    [switch]$SkipBuild,
    [switch]$NoLaunch
)

$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $repoRoot

$dotnetCommand = Get-Command dotnet -ErrorAction SilentlyContinue
$defaultWindowsDotnet = "C:\Program Files\dotnet\dotnet.exe"

if ($null -ne $dotnetCommand) {
    $dotnet = $dotnetCommand.Source
}
elseif (Test-Path $defaultWindowsDotnet) {
    $dotnet = $defaultWindowsDotnet
}
else {
    throw "No se encontro 'dotnet' en PATH ni en '$defaultWindowsDotnet'. Instala el SDK de .NET 10 o agrega dotnet al PATH antes de ejecutar este script."
}

function Invoke-Step {
    param(
        [string]$Title,
        [string[]]$Arguments
    )

    Write-Host "`n==> $Title" -ForegroundColor Cyan
    & $dotnet @Arguments
    if ($LASTEXITCODE -ne 0) {
        throw "Fallo el paso: $Title"
    }
}

if (-not $SkipToolRestore) {
    Invoke-Step -Title "Restaurando herramientas locales" -Arguments @("tool", "restore")
}

if (-not $SkipRestore) {
    Invoke-Step -Title "Restaurando paquetes NuGet" -Arguments @("restore")
}

if (-not $SkipBuild) {
    Invoke-Step -Title "Compilando solucion" -Arguments @("build", "CotizadorLaser.sln")
}

if ($NoLaunch) {
    Write-Host "`nCompilacion completada. No se levantaron procesos porque se uso -NoLaunch." -ForegroundColor Green
    exit 0
}

Write-Host "`n==> Levantando API y Blazor" -ForegroundColor Cyan

$apiProcess = Start-Process -FilePath $dotnet `
    -ArgumentList @("run", "--project", "src/CotizadorLaser.Api", "--launch-profile", "http") `
    -WorkingDirectory $repoRoot `
    -PassThru

$webProcess = Start-Process -FilePath $dotnet `
    -ArgumentList @("run", "--project", "src/CotizadorLaser.Web", "--launch-profile", "http") `
    -WorkingDirectory $repoRoot `
    -PassThru

Write-Host "API iniciada en http://localhost:5201 (PID $($apiProcess.Id))" -ForegroundColor Green
Write-Host "Blazor iniciado en http://localhost:5202 (PID $($webProcess.Id))" -ForegroundColor Green
Write-Host "Cierra cada ventana o finaliza esos PID para detener la app." -ForegroundColor Yellow
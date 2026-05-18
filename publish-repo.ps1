param(
    [string]$CommitMessage = "Initial commit",
    [string]$RemoteUrl = "git@github.com:GudielArias/cotizador-laser.git"
)

$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $repoRoot

$gitCommand = Get-Command git -ErrorAction SilentlyContinue
$defaultWindowsGit = "C:\Program Files\Git\cmd\git.exe"

if ($null -ne $gitCommand) {
    $git = $gitCommand.Source
}
elseif (Test-Path $defaultWindowsGit) {
    $git = $defaultWindowsGit
}
else {
    throw "No se encontro 'git' en PATH ni en '$defaultWindowsGit'. Instala Git en la PC destino antes de publicar el repositorio."
}

function Invoke-Git {
    param([string[]]$Arguments)

    & $git @Arguments
    if ($LASTEXITCODE -ne 0) {
        throw "Fallo el comando git: $($Arguments -join ' ')"
    }
}

if (-not (Test-Path (Join-Path $repoRoot ".git"))) {
    Invoke-Git -Arguments @("init")
}

Invoke-Git -Arguments @("add", ".")

$status = & $git status --short
if ([string]::IsNullOrWhiteSpace(($status | Out-String))) {
    Write-Host "No hay cambios pendientes para commit." -ForegroundColor Yellow
}
else {
    Invoke-Git -Arguments @("commit", "-m", $CommitMessage)
}

Invoke-Git -Arguments @("branch", "-M", "main")

$remoteNames = & $git remote
if (($remoteNames | Out-String) -match "(^|\s)origin(\s|$)") {
    Invoke-Git -Arguments @("remote", "set-url", "origin", $RemoteUrl)
}
else {
    Invoke-Git -Arguments @("remote", "add", "origin", $RemoteUrl)
}

Invoke-Git -Arguments @("push", "-u", "origin", "main")

Write-Host "Repositorio publicado en $RemoteUrl" -ForegroundColor Green
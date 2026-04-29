$ErrorActionPreference = "Stop"

$ScriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$ServerDir = Split-Path -Parent $ScriptDir
$RepoRoot = Split-Path -Parent $ServerDir
$TestProject = Join-Path $ServerDir "src\Modules\Registry\Server.Registry.Tests\Server.Registry.Tests.csproj"
$NuGetConfig = Join-Path $RepoRoot "NuGet.Config"

New-Item -ItemType Directory -Force (Join-Path $RepoRoot ".dotnet") | Out-Null

$env:DOTNET_CLI_HOME = (Resolve-Path (Join-Path $RepoRoot ".dotnet"))
$env:DOTNET_SKIP_FIRST_TIME_EXPERIENCE = "1"
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = "0"
$env:DOTNET_GENERATE_ASPNET_CERTIFICATE = "false"
$env:DOTNET_CLI_TELEMETRY_OPTOUT = "1"

if (-not (Test-Path $NuGetConfig)) {
    throw "NuGet.Config not found at: $NuGetConfig"
}

Write-Host "Restoring Registry test project..."
dotnet restore $TestProject --configfile $NuGetConfig -nologo

Write-Host "Running Registry tests..."
dotnet test $TestProject --no-restore -nologo

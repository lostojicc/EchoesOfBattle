#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
SERVER_DIR="$(cd "$SCRIPT_DIR/.." && pwd)"
REPO_ROOT="$(cd "$SERVER_DIR/.." && pwd)"
TEST_PROJECT="$SERVER_DIR/src/Modules/Registry/Server.Registry.Tests/Server.Registry.Tests.csproj"
NUGET_CONFIG="$REPO_ROOT/NuGet.Config"

mkdir -p "$REPO_ROOT/.dotnet"

export DOTNET_CLI_HOME="$REPO_ROOT/.dotnet"
export DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1
export DOTNET_ADD_GLOBAL_TOOLS_TO_PATH=0
export DOTNET_GENERATE_ASPNET_CERTIFICATE=false
export DOTNET_CLI_TELEMETRY_OPTOUT=1

if [[ ! -f "$NUGET_CONFIG" ]]; then
  echo "NuGet.Config not found at: $NUGET_CONFIG" >&2
  exit 1
fi

echo "Restoring Registry test project..."
dotnet restore "$TEST_PROJECT" --configfile "$NUGET_CONFIG" -nologo

echo "Running Registry tests..."
dotnet test "$TEST_PROJECT" --no-restore -nologo

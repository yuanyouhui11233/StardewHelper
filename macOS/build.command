#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")/.."
game="${GAME_PATH:-$HOME/Library/Application Support/Steam/steamapps/common/Stardew Valley/Contents/MacOS}"
smapi="${SMAPI_PATH:-$game}"
# Optional local build tools are ignored by Git.
if [[ ! -f "$smapi/StardewModdingAPI.dll" && -z "${SMAPI_PATH:-}" && -f artifacts/api/StardewModdingAPI.dll ]]; then
  smapi="$PWD/artifacts/api"
fi
if ! command -v dotnet >/dev/null && [[ -x artifacts/sdk/dotnet ]]; then
  export DOTNET_ROOT="$PWD/artifacts/sdk"
  export PATH="$DOTNET_ROOT:$PATH"
  export DOTNET_CLI_HOME="$PWD/artifacts/cli" XDG_DATA_HOME="$PWD/artifacts/data"
  export DOTNET_NOLOGO=1 DOTNET_GENERATE_ASPNET_CERTIFICATE=false DOTNET_CLI_TELEMETRY_OPTOUT=1
fi
if ! command -v dotnet >/dev/null; then
  echo "需要可编译 net6.0 的 .NET SDK。直接使用已编译的启动器无需 SDK。"
  exit 1
fi
dotnet build StardewHelper.csproj -c Release -p:GamePath="$game" -p:SmapiPath="$smapi" -p:UseSharedCompilation=false
app="dist/星露谷养老助手.app"
contents="$app/Contents"
mkdir -p "$contents/MacOS" "$contents/Resources/StardewHelper"
cp bin/Release/net6.0/{manifest.json,StardewHelper.dll} "$contents/Resources/StardewHelper/"
cp macOS/Info.plist "$contents/"
version=$(/usr/bin/plutil -extract Version raw manifest.json)
/usr/bin/plutil -replace CFBundleShortVersionString -string "$version" "$contents/Info.plist"
xcrun swiftc -O macOS/main.swift -o "$contents/MacOS/StardewHelper"
codesign --force --sign - "$app"
codesign --verify --strict "$app"
"$contents/MacOS/StardewHelper" --check
echo "$PWD/$app"

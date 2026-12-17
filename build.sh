#!/bin/sh
# Builds the .oudep archive OpenUtau installs: a zip whose root holds oudep.yaml and the plugin
# assembly. Nothing else goes in: OpenUtau.Core and Avalonia come from the running app, so the
# package stays one file and always binds to the host's own types.
set -e
cd "$(dirname "$0")"

# Absolute, because a relative project reference would resolve against this project folder.
OPENUTAU=$(cd "${OPENUTAU_ROOT:-../openutau-pr}" && pwd)
VERSION=$(sed -n 's/^version: *//p' package/oudep.yaml | head -1)
OUT="dist/openutau-ai-${VERSION}.oudep"

export DOTNET_ROOT=${DOTNET_ROOT:-$HOME/.dotnet}
export PATH="$DOTNET_ROOT:$PATH"

# The core assembly is what a stock OpenUtau loads from Data/Plugins; the host assembly only makes
# sense on a build with the DllLoader, and references the core one.
dotnet build src/OpenUtau.AiPlugin/OpenUtau.AiPlugin.csproj -c Release -v q --nologo \
  -p:OpenUtauRoot="$OPENUTAU"
dotnet build src/OpenUtau.AiPlugin.Host/OpenUtau.AiPlugin.Host.csproj -c Release -v q --nologo \
  -p:OpenUtauRoot="$OPENUTAU"

rm -rf dist/stage
mkdir -p dist/stage dist
cp package/oudep.yaml dist/stage/
cp package/README.txt dist/stage/
cp src/OpenUtau.AiPlugin/bin/Release/net10.0/OpenUtau.AiPlugin.dll dist/stage/
cp src/OpenUtau.AiPlugin.Host/bin/Release/net10.0/OpenUtau.AiPlugin.Host.dll dist/stage/
# Also publish the core assembly on its own: copying it to Data/Plugins is the traditional install,
# and it works on every build, because a batch edit is all it needs to be discovered.
cp src/OpenUtau.AiPlugin/bin/Release/net10.0/OpenUtau.AiPlugin.dll dist/

rm -f "$OUT"
(cd dist/stage && zip -q -9 "../$(basename "$OUT")" oudep.yaml README.txt OpenUtau.AiPlugin.dll OpenUtau.AiPlugin.Host.dll)

echo "built $OUT"
if command -v sha256sum >/dev/null 2>&1; then
  sha256sum "$OUT"
else
  shasum -a 256 "$OUT"
fi

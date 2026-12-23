#!/usr/bin/env bash
# M2: testy repo na wydaniu netstandard2.0 biblioteki, w kopii poza repo (runtime .NET 11).
set -euo pipefail
export DOTNET_ROOT=${DOTNET11:-/opt/dotnet11}
ROOT=$(git -C "$(dirname "$0")" rev-parse --show-toplevel)
OUT=$(mktemp -d); trap 'rm -rf "$OUT"' EXIT
tar c -C "$ROOT" --exclude=bin --exclude=obj PushbulletSharp PushbulletSharp.Tests | tar x -C "$OUT"
sed -i 's#<TargetFrameworks>.*</TargetFrameworks>#<TargetFramework>netstandard2.0</TargetFramework>#' "$OUT/PushbulletSharp/PushbulletSharp.csproj"
grep -q '<TargetFramework>netstandard2.0<' "$OUT/PushbulletSharp/PushbulletSharp.csproj"
"$DOTNET_ROOT/dotnet" build "$OUT/PushbulletSharp.Tests" --nologo -v q
grep -aq '.NETStandard,Version=v2.0' "$OUT/PushbulletSharp.Tests/bin/Debug/net11.0/PushbulletSharp.dll" && echo "Testowane wydanie: netstandard2.0"
sh "$ROOT/docs/plans/modernizacja-dotnet/artifacts/offline.sh" "$DOTNET_ROOT/dotnet" test "$OUT/PushbulletSharp.Tests" --no-build --nologo

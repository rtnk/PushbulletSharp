#!/usr/bin/env bash
# M1: porównuje publiczne API biblioteki z f2a35b0 z oboma bieżącymi wydaniami.
# Użycie: bash api_check.sh   (kod 0 = zgodne; buduje kopie poza repo)
set -euo pipefail
BASE=f2a35b0
SDK=${DOTNET11:-/opt/dotnet11}/dotnet
ROOT=$(git -C "$(dirname "$0")" rev-parse --show-toplevel)
OUT=$(mktemp -d); trap 'rm -rf "$OUT"' EXIT
mkdir "$OUT/base" "$OUT/new"
git -C "$ROOT" archive "$BASE" PushbulletSharp | tar x -C "$OUT/base"
tar c -C "$ROOT" --exclude=bin --exclude=obj PushbulletSharp | tar x -C "$OUT/new"
"$SDK" build "$OUT/base/PushbulletSharp" -v q --nologo & a=$!
"$SDK" build "$OUT/new/PushbulletSharp" -v q --nologo & b=$!
dotnet tool install --tool-path "$OUT/tool" Microsoft.DotNet.ApiCompat.Tool --version 8.0.401 >/dev/null & c=$!
wait $a; wait $b; wait $c
B=$OUT/base/PushbulletSharp/bin/Debug/netstandard2.0/PushbulletSharp.dll
N=$OUT/new/PushbulletSharp/bin/Debug
fail=0
cmp_api() { # opis, lewa, prawa, opcje
  local name=$1 l=$2 r=$3 res; shift 3
  res=$(DOTNET_ROLL_FORWARD=Major "$OUT/tool/apicompat" --enable-rule-cannot-change-parameter-name "$@" -l "$l" -r "$r" 2>&1) || { echo "$res"; exit 2; }
  echo "== $name: $res"
  # apicompat zwraca 0 także przy różnicach, dlatego decyduje treść wyniku.
  if echo "$res" | grep -q 'CP[0-9]\{4\}'; then fail=1
  elif ! echo "$res" | grep -qi successfully; then echo "API: nieznany wynik narzędzia"; exit 2; fi
}
cmp_api "f2a35b0 -> netstandard2.0" "$B" "$N/netstandard2.0/PushbulletSharp.dll" --strict-mode
cmp_api "f2a35b0 -> net11.0" "$B" "$N/net11.0/PushbulletSharp.dll"
[ $fail = 0 ] && echo "API: ZGODNE" || { echo "API: SĄ RÓŻNICE"; exit 1; }

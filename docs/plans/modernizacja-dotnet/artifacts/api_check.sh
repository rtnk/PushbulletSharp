#!/usr/bin/env bash
# Porównuje publiczne API biblioteki z kodem na bazowym SHA.
# Użycie: bash api_check.sh [katalog z bieżącym kodem, domyślnie korzeń repo]
# Kod 0 = nic nie usunięto ani nie zmieniono (dodane elementy są dozwolone).
# Zostawia obie biblioteki w $API_CHECK_DIR (domyślnie /tmp/pb_api_check) dla scenariusza S2.
set -euo pipefail
BASE=1320089
ROOT=$(git -C "$(dirname "$0")" rev-parse --show-toplevel)
CUR=${1:-$ROOT}
OUT=${API_CHECK_DIR:-/tmp/pb_api_check}
rm -rf "$OUT/base" "$OUT/new" "$OUT/src"; mkdir -p "$OUT/src"
git -C "$ROOT" archive "$BASE" PushbulletSharp | tar x -C "$OUT/src"
# Bazowy projekt PCL nie buduje się w .NET SDK: bierzemy bieżący csproj i stary kod.
cp "$CUR/PushbulletSharp/PushbulletSharp.csproj" "$OUT/src/PushbulletSharp/"
rm -f "$OUT/src/PushbulletSharp/packages.config"
sed -i 's/new AesFastEngine()/new AesEngine()/' "$OUT/src/PushbulletSharp/Encryption/EncryptionUtility.cs"
dotnet build "$OUT/src/PushbulletSharp" -o "$OUT/base" -v q --nologo
dotnet build "$CUR/PushbulletSharp" -o "$OUT/new" -v q --nologo
[ -x "$OUT/tool/apicompat" ] || dotnet tool install --tool-path "$OUT/tool" Microsoft.DotNet.ApiCompat.Tool --version 8.0.401
# apicompat zwraca 0 także przy różnicach, dlatego decyduje treść wyniku.
RES=$(DOTNET_ROLL_FORWARD=Major "$OUT/tool/apicompat" --enable-rule-cannot-change-parameter-name \
  -l "$OUT/base/PushbulletSharp.dll" -r "$OUT/new/PushbulletSharp.dll" 2>&1) || { echo "$RES"; exit 2; }
echo "$RES"
if echo "$RES" | grep -q 'CP[0-9]\{4\}'; then echo "API: SĄ RÓŻNICE"; exit 1; fi
echo "$RES" | grep -qi 'successfully' || { echo "API: nieznany wynik narzędzia"; exit 2; }
echo "API: ZGODNE"

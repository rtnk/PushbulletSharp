# Stan wyjściowy na `1320089` (2026-12-23, .NET SDK 8.0.134, Ubuntu 24.04)

- Build: `dotnet build PushbulletSharp.sln` → **niepowodzenie**, 3 błędy, 1 ostrzeżenie (NU1503):
  - `PushbulletSharp.csproj`: MSB4019 — brak `Microsoft.Portable.CSharp.targets` (projekt PCL Profile111) — naprawione w kroku 1
  - `PushbulletSharp.Tests.csproj`: MSB3644 — brak zestawów referencyjnych .NET Framework 4.5 — naprawione w kroku 1
  - `PushbulletSharp.WebSocketConsole.csproj`: MSB3644 — brak zestawów referencyjnych .NET Framework 4.5.2 — naprawione w kroku 1 (konsola poza `.sln`, D5)
- Testy: `dotnet test` nie daje się uruchomić, bo build pada.
- Linter: brak.

Wszystkie trzy błędy usuwa krok 1.

## Prototyp (kopia w `/tmp`, nie w repo)

Kod z bazowego SHA, projekty SDK-style, pakiety z planu i jedyna zmiana w kodzie `AesFastEngine` → `AesEngine`:

- build: 0 błędów, 0 ostrzeżeń;
- testy bez sieci i bez zmian w testach: 43 razem, 3 przechodzą (`EncryptionUtilityTests`), 40 pada na `AggregateException` / `Connection refused`, bo łączą się z API;
- `dotnet list package --vulnerable --include-transitive` i `--deprecated`: brak pakietów w obu projektach.

## Wyniki po krokach

Krok 1 dopisuje tu wynik buildu i testów po migracji. Od tego momentu to on jest punktem odniesienia.

### Po kroku 1 (2026-12-23)

- Build: 0 błędów, 0 ostrzeżeń ([`build_step1.txt`](build_step1.txt)).
- Testy przez `offline.sh`: 43 razem, 3 przechodzą, 40 pominiętych, 0 porażek ([`test_step1.txt`](test_step1.txt)).
- M1: `API: ZGODNE` ([`api_check_step1.txt`](api_check_step1.txt)); brak podatnych pakietów ([`vulnerable_step1.txt`](vulnerable_step1.txt)).

### Po kroku 2 (2026-12-23)

- Build: 0 błędów, 0 ostrzeżeń ([`build_step2.txt`](build_step2.txt)).
- Testy przez `offline.sh`: 55 razem, 15 przechodzi, 40 pominiętych, 0 porażek ([`test_step2.txt`](test_step2.txt)).
- M1: `API: ZGODNE` ([`api_check_step2.txt`](api_check_step2.txt)).

### Po kroku 3 (2026-12-23)

- Build: 0 błędów, 0 ostrzeżeń ([`build_step3.txt`](build_step3.txt)).
- Testy przez `offline.sh`: 55 razem, 15 przechodzi, 40 pominiętych, 0 porażek ([`test_step3.txt`](test_step3.txt)).
- M1: `API: ZGODNE` ([`api_check_step3.txt`](api_check_step3.txt)); S2 na `net8.0` i `net472`: 0 błędów ([`s2_step3.txt`](s2_step3.txt)).

### Po kroku 4 (2026-12-23)

- Build: 0 błędów, 0 ostrzeżeń ([`build_step4.txt`](build_step4.txt)).
- Testy przez `offline.sh`: 55 razem, 15 przechodzi, 40 pominiętych, 0 porażek ([`test_step4.txt`](test_step4.txt)).
- Przykład z README na `net472` z referencją do `System.Net.Http`: 0 błędów ([`readme_step4.txt`](readme_step4.txt)).

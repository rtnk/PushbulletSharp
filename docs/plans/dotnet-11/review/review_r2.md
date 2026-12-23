# Review: dotnet-11 — runda 2

Werdykt: GOTOWE
Tryb: końcowy · Część: całość
Zakres: `git diff f2a35b0` — 3 pliki bez katalogu planów; HEAD: `f2a35b0` (zmiany niezacommitowane, drzewo `af3efcfbb2ee53fb7700d49d2746f02b34d1484c`); uruchomione: `relay-tests.sh --force` (build i testy), czysty build `--no-incremental` w kopii poza repo, `/opt/dotnet11/dotnet list … package` z `--outdated`, `--vulnerable --include-transitive` i `--deprecated`, M1, M2

## Cele

| # | Cel | Status | Dowód |
|---|---|---|---|
| 1 | Wydanie `net11.0`, build SDK .NET 11 z 0 błędów i 0 ostrzeżeń | spełniony | `PushbulletSharp/PushbulletSharp.csproj` → `TargetFrameworks` = `netstandard2.0;net11.0`. Build w repo i czysty build w kopii (SDK 11.0.101): 0 błędów, 0 ostrzeżeń; w kopii powstały oba wydania. S1: `działa` (wynik z rundy 1; od tamtego drzewa zmienił się tylko `README.md`, który nie wchodzi do paczki). |
| 2 | Testy na `net11.0`, 0 porażek | spełniony | `PushbulletSharp.Tests/PushbulletSharp.Tests.csproj` → `TargetFramework` = `net11.0`. Testy: 15 przechodzi, 40 pominiętych, 0 porażek (`net11.0`), tyle samo co w `artifacts/baseline.md`. |
| 3 | Najnowsze stabilne pakiety, bez znanych podatności | spełniony | `--outdated`: „has no updates” dla obu projektów. `--vulnerable --include-transitive`: „has no vulnerable packages” dla obu. `--deprecated`: też nic. Wersje beta pominięte zgodnie z D2. |
| 4 | README podaje platformy i wymagany SDK | spełniony | `README.md` → „The library targets netstandard2.0 (.NET Framework 4.6.1 or later, .NET Core 2.0 or later) and net11.0. Build and test it with the .NET 11 SDK:”; zgodne z `TargetFrameworks` biblioteki i `TargetFramework` testów. |

## Warunki do zachowania i zakres

- Build, testy i linter — OK — oba polecenia z kodem 0, brak nowych porażek, błędów i ostrzeżeń wobec `artifacts/baseline.md`; lintera w repo nie ma. Komunikat `VSTEST_ARTIFACTS_DIRECTORY…` plan opisuje jako obecny już wcześniej.
- Wydanie `netstandard2.0` nadal używalne na .NET Framework 4.6.1+ i .NET 8 — OK — S2: `działa` (wynik z rundy 1: build dla `net8.0` i `net472`, uruchomienie na .NET 8.0.34). `git diff --stat` między drzewami obu rund pokazuje tylko `README.md`.
- Publiczne API takie samo w obu wydaniach — OK — M1: `API: ZGODNE`, kod 0. Porównanie z `net11.0` nie używa `--strict-mode`, więc nie wykryłoby dodanych elementów, ale oba wydania powstają z tych samych plików `.cs`, a `git grep '#if' -- '*.cs'` nic nie daje.
- Zachowanie wydania `netstandard2.0` — OK — M2: „Testowane wydanie: netstandard2.0”, 15 przechodzi, 40 pominiętych, 0 porażek, kod 0.
- Wersja zestawu 3.1.0.0 i kod `.cs` — OK — `git diff --stat f2a35b0 -- '*.cs'` jest puste; `PushbulletSharp/Properties/AssemblyInfo.cs` → `AssemblyVersion("3.1.0.0")`.
- Brak połączeń z `api.pushbullet.com` — OK — testy uruchamiane tylko przez `offline.sh`, także wewnątrz `ns20_tests.sh`; 40 testów sieciowych pominiętych.
- „Poza zakresem” — OK — diff obejmuje tylko dwa pliki `.csproj` i `README.md`; poza katalogiem planów nie ma plików nieśledzonych. Konsola, metadane paczki i kod `.cs` są bez zmian.
- Istniejące testy — OK — żaden nie został zmieniony ani usunięty; zmienił się tylko cel projektu testowego, zgodnie z planem.

## Znaleziska

| ID | Waga | Miejsce | Opis | Propozycja |
|---|---|---|---|---|
| (brak) | | | | |

## Rozbieżności z notami wykonawców

- (brak) — suma `Pliki kroku:` kroków 1 i 2 to dokładnie trzy pliki z diffu; wyniki podane w „Przebieg” potwierdziły się w moich uruchomieniach.

## Zmiany tymczasowe i kod diagnostyczny

- (brak) — lista w planie jest pusta, a w diffie nie ma takiego kodu.

## Poprzednia runda

- R1-1 — naprawione — w `README.md` jest „Build and test it with the .NET 11 SDK:”, bez „or later” (D6). Regresji nie ma: względem drzewa z rundy 1 (`4521d201791dc3747859ba41b3e4424de89ecca9`) zmieniła się tylko jedna linia `README.md`.

## Niezweryfikowane

- (brak)

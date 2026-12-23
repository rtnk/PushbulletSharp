# Review: dotnet-11 — runda 1

Werdykt: GOTOWE
Tryb: końcowy · Część: całość
Zakres: `git diff f2a35b0` — 3 pliki bez katalogu planów; HEAD: `f2a35b0` (zmiany niezacommitowane, drzewo `4521d201791dc3747859ba41b3e4424de89ecca9`); uruchomione: `relay-tests.sh --force` (build i testy), czysty build `--no-incremental` w kopii poza repo, `dotnet list … package` z `--outdated`, `--vulnerable --include-transitive` i `--deprecated`, M1, M2

## Cele

| # | Cel | Status | Dowód |
|---|---|---|---|
| 1 | Wydanie `net11.0`, build SDK .NET 11 z 0 błędów i 0 ostrzeżeń | spełniony | `PushbulletSharp/PushbulletSharp.csproj` → `TargetFrameworks` = `netstandard2.0;net11.0`. Build w repo i czysty build w kopii: kod 0, 0 błędów, 0 ostrzeżeń, powstają oba wydania. S1: `działa`, na tym samym drzewie. |
| 2 | Testy na `net11.0`, 0 porażek | spełniony | `PushbulletSharp.Tests/PushbulletSharp.Tests.csproj` → `TargetFramework` = `net11.0`. Testy: 15 przechodzi, 40 pominiętych, 0 porażek (`net11.0`), tyle samo co w stanie wyjściowym. |
| 3 | Najnowsze stabilne pakiety, bez znanych podatności | spełniony | `--outdated`: „has no updates” dla obu projektów. `--vulnerable --include-transitive`: „has no vulnerable packages” dla obu. `--deprecated`: też nic. Wersje beta pominięte zgodnie z D2. |
| 4 | README podaje platformy i wymagany SDK | spełniony | `README.md` → zdanie „The library targets netstandard2.0 (…) and net11.0. Build and test it with the .NET 11 SDK or later”; platformy zgodne z `TargetFrameworks`. Drobna uwaga: R1-1. |

## Warunki do zachowania i zakres

- Build, testy i linter — OK — brak nowych porażek, błędów i ostrzeżeń wobec `artifacts/baseline.md`; lintera w repo nie ma. Komunikat `VSTEST_ARTIFACTS_DIRECTORY…` plan opisuje jako obecny już wcześniej.
- Wydanie `netstandard2.0` nadal używalne na .NET Framework 4.6.1+ i .NET 8 — OK — S2: `działa` (build dla `net8.0` i `net472`, uruchomienie na .NET 8.0.34).
- Publiczne API takie samo w obu wydaniach — OK — M1: `API: ZGODNE`, kod 0. Porównanie z `net11.0` nie używa `--strict-mode`, więc nie wykryłoby dodanych elementów, ale oba wydania powstają z tych samych plików `.cs`, a wyszukiwanie `#if` w `*.cs` nic nie daje.
- Zachowanie wydania `netstandard2.0` — OK — M2: „Testowane wydanie: netstandard2.0”, 15 przechodzi, 40 pominiętych, 0 porażek, kod 0.
- Wersja zestawu 3.1.0.0 i kod `.cs` — OK — `git diff --stat f2a35b0 -- '*.cs'` jest puste; `PushbulletSharp/Properties/AssemblyInfo.cs` → `AssemblyVersion("3.1.0.0")`.
- Brak połączeń z `api.pushbullet.com` — OK — testy uruchamiane tylko przez `offline.sh`, także wewnątrz `ns20_tests.sh`; 40 testów sieciowych pominiętych.
- „Poza zakresem” — OK — diff obejmuje tylko dwa pliki `.csproj` i `README.md`. Konsola, metadane paczki i kod `.cs` są bez zmian.
- Istniejące testy — OK — żaden nie został zmieniony ani usunięty; zmienił się tylko cel projektu testowego, zgodnie z planem.

## Znaleziska

| ID | Waga | Miejsce | Opis | Propozycja |
|---|---|---|---|---|
| R1-1 | drobne | `README.md` → zdanie „Build and test it with the .NET 11 SDK or later” | Słowa „or later” są prawdziwe dla builda, ale nie zawsze dla testów. Testy `net11.0` wymagają runtime .NET 11, a domyślnie nie przechodzą na nowszą wersję główną. Sprawdzone analogicznie na kopii `f2a35b0`: SDK 11 buduje testy `net8.0`, ale `dotnet test` kończy się „You must install or update .NET to run this application”, bo jest tylko runtime 11.0.1. Z samym przyszłym SDK 12 testy zachowają się tak samo. Dziś nikomu to nie przeszkadza. | Usunąć „or later” albo dopisać, że testy wymagają runtime .NET 11. |

## Rozbieżności z notami wykonawców

- (brak) — `Pliki kroku:` kroku 1 to dokładnie trzy pliki z diffu; wyniki podane w „Przebieg” potwierdziły się w moich uruchomieniach.

## Zmiany tymczasowe i kod diagnostyczny

- (brak) — lista w planie jest pusta, a w diffie nie ma takiego kodu.

## Poprzednia runda

- (brak)

## Niezweryfikowane

- (brak)

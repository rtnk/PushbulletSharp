# Plan: PushbulletSharp na .NET 11 i najnowszych pakietach

Status planu: zakończony
Tryb: lekki
Gałąź robocza: `relay/modernizacja-dotnet` · docelowa: `origin/Integration`
Bazowy SHA: `f2a35b0` (2026-12-23)
Dotyczy: `PushbulletSharp/PushbulletSharp.csproj`, `PushbulletSharp.Tests/PushbulletSharp.Tests.csproj`, `README.md`
Katalog: artefakty w [`artifacts/`](artifacts/), raporty review w [`review/`](review/)
Poprzedni plan: [`modernizacja-dotnet`](../modernizacja-dotnet/modernizacja-dotnet.md)

## Cele

1. Biblioteka ma wydanie `net11.0`, a rozwiązanie buduje się SDK .NET 11 z 0 błędów i 0 ostrzeżeń.
2. Testy działają na `net11.0`: 0 porażek.
3. Wszystkie pakiety są w najnowszych stabilnych wersjach, bez znanych podatności.
4. README podaje obsługiwane platformy i wymagany SDK.

## Co musi zostać zachowane

| Element | Jak sprawdzić |
|---|---|
| Wydanie `netstandard2.0`: biblioteki można nadal używać na .NET Framework 4.6.1+ i .NET 8 | S2 |
| Publiczne API, takie samo w obu wydaniach | M1 |
| Zachowanie wydania `netstandard2.0` | M2 |
| Wersja zestawu 3.1.0.0 i kod `.cs` | `git diff --stat f2a35b0 -- '*.cs'` jest puste |
| Nic nie łączy się z `api.pushbullet.com` | testy tylko przez `docs/plans/modernizacja-dotnet/artifacts/offline.sh` |

## Jak to działa teraz

<!-- Stan z chwili planowania; kroki tej sekcji nie aktualizują. -->
- `PushbulletSharp/PushbulletSharp.csproj` → `TargetFramework` = `netstandard2.0`; pakiety BouncyCastle.Cryptography 2.7.0 i Newtonsoft.Json 13.0.4.
- `PushbulletSharp.Tests/PushbulletSharp.Tests.csproj` → `TargetFramework` = `net8.0`; Microsoft.NET.Test.Sdk 18.13.0, MSTest 4.5.3. Testy sprawdzają więc wydanie `netstandard2.0`.
- W repo nie ma CI ani `global.json`. Konsola `PushbulletSharp.WebSocketConsole` jest poza `.sln` (D5 poprzedniego planu).
- Biblioteka `netstandard2.0` już teraz działa na .NET 11; osobne wydanie `net11.0` kompiluje ją wprost pod tę platformę.

## Problemy

| # | Element | Teraz | Oczekiwane | Krok |
|---|---|---|---|---|
| 1 | cel biblioteki | `netstandard2.0` | `netstandard2.0;net11.0` | 1 |
| 2 | cel testów | `net8.0` | `net11.0` | 1 |
| 3 | pakiety | najnowsze stabilne | bez zmian, potwierdzone `--outdated` | 1 |
| 4 | README | tylko `netstandard2.0`, bez wersji SDK | platformy i SDK 11 | 1 |

## Proponowane zmiany

### Projekty

Biblioteka: `TargetFrameworks` = `netstandard2.0;net11.0` (Q1). Testy: `net11.0`. Testy sprawdzają potem wydanie `net11.0`, dlatego `netstandard2.0` sprawdzają M2 i S2.

### README

Zdanie o platformach i SDK 11 zamiast obecnego.

## Decyzje

- **D1** (użytkownik, 2026-12-23): commit na obecnej gałęzi (PR #1), realizacja od razu w tej sesji; bez pusha i bez zmiany opisu PR, użytkownik zrobi to po sprawdzeniu. Odrzucone: nowa gałąź.
- **D2** (agent, 2026-12-23): tylko stabilne wersje pakietów; te w repo są najnowsze. Odrzucone: bety BouncyCastle 2.8.0 i Newtonsoft.Json 14.0.1.
- **D3** (agent, 2026-12-23): bez `global.json` — komunikat NETSDK1045 już mówi, że SDK jest za stary. Odrzucone: przypięcie SDK.
- **D4** (użytkownik, 2026-12-23): biblioteka celuje w `netstandard2.0;net11.0` — użytkownicy starszych platform nic nie tracą. Odrzucone: tylko `net11.0`.
- **D5** (użytkownik, 2026-12-23): scenariusze S1–S2 zatwierdzone.
- **D6** (agent, 2026-12-23): R1-1 (słowa „or later” o SDK w README nie są prawdziwe dla testów, które wymagają runtime .NET 11; [raport](review/review_r1.md)) — poprawić teraz: usunąć „or later”; to dwa słowa dodane w kroku 1, w ramach celu 4, bez pytania użytkownika. Odrzucone: pozostawienie.

## Otwarte pytania

<!-- Po odpowiedzi: wpis w „Decyzje”, a na końcu pytania dopisek „→ D{n}”. Pytania nie usuwaj. -->
- **Q1:** Na co ma celować biblioteka? — opcje ze skutkami: `netstandard2.0;net11.0` (rekomendowana, nikt nie traci wsparcia), tylko `net11.0` (odcina .NET Framework i .NET 8–10); założenie do czasu odpowiedzi: `netstandard2.0;net11.0`; wpływa na kroki: 1. → D4

## Weryfikacja

| Cel | Metoda (komenda, scenariusz S…, dane, warunki) | Wartość wyjściowa | Oczekiwana |
|---|---|---|---|
| 1 | build z „Środowisko i pułapki”; S1 | tylko `netstandard2.0` | oba wydania, 0 błędów i ostrzeżeń |
| 2 | testy z „Środowisko i pułapki” | `net8.0`: 15 przechodzi, 40 pominiętych | `net11.0`: to samo, 0 porażek |
| 3 | `/opt/dotnet11/dotnet list "$PWD/PushbulletSharp.sln" package` z `--outdated` i z `--vulnerable --include-transitive` | nic | nic |
| 4 | przegląd diffu README | brak wersji SDK | platformy i SDK zgodne z plikami projektów |

**M1 — zgodność API:** `bash docs/plans/dotnet-11/artifacts/api_check.sh` porównuje bibliotekę z `f2a35b0` z oboma bieżącymi wydaniami. Oczekiwane: `API: ZGODNE`, kod 0.

**M2 — testy na wydaniu `netstandard2.0`:** `bash docs/plans/dotnet-11/artifacts/ns20_tests.sh` uruchamia te same testy w kopii poza repo, w której biblioteka ma tylko `netstandard2.0`. Oczekiwane: 0 porażek, 15 przechodzi.

### Scenariusze

<!-- Zasady: kontrakt, „Scenariusze”. Wyniki są w review/scenarios_r{K}.md, nie tutaj. Nie ma czego uruchomić → zamiast bloków „(brak) — {powód}”.
Scenariusz użytkownika ma nagłówek: **S{n} · użytkownik (powód: {czego agent nie ma albo nie może})** — {zachowanie} -->
**S1 · agent** — program na .NET 11 używa biblioteki z paczki
- Warunki: paczka z `/opt/dotnet11/dotnet pack PushbulletSharp -o <katalog z mktemp -d>`; poza repo program `net11.0`, który bierze ją z tego katalogu jako źródła NuGet (własny `NUGET_PACKAGES`); lokalny serwer HTTP na wolnym porcie `127.0.0.1` i `HttpClient` z handlerem kierującym na niego żądania; token `test-token`; uruchomienie gotowego programu przez `offline.sh`
- Działania: 1. `PushNote` z tytułem „zażółć”, serwer odpowiada 200. 2. `GetPushes` z `Limit=2`, serwer odpowiada dwoma pushami i `cursor="cur"`. 3. `PushNote`, serwer odpowiada 401.
- Oczekiwane: program ładuje bibliotekę z `lib/net11.0`; serwer dostaje `POST /v2/pushes` z `Bearer test-token` i tytułem „zażółć”, potem `GET /v2/pushes?limit=2`; wynik ma 2 pushe i `Cursor="cur"`; działanie 3 rzuca `HttpRequestException` z tekstem od „401 Unauthorized”

**S2 · agent** — dotychczasowi użytkownicy na .NET 8 i .NET Framework mogą zaktualizować paczkę
- Warunki: paczka jak w S1; kopia `docs/plans/modernizacja-dotnet/artifacts/s2_consumer/` poza repo, w której `Reference` zastępuje `PackageReference` do tej paczki
- Działania: 1. Build dla `net8.0` i `net472`. 2. Build i uruchomienie programu z S1 jako `net8.0` systemowym `dotnet` 8.
- Oczekiwane: 0 błędów bez zmian w `Program.cs`; oba cele dostają `lib/netstandard2.0`; wyniki działań z S1 są na .NET 8 takie same

## Środowisko i pułapki

- Build: `/opt/dotnet11/dotnet build PushbulletSharp.sln --nologo` · testy: `DOTNET_ROOT=/opt/dotnet11 sh docs/plans/modernizacja-dotnet/artifacts/offline.sh /opt/dotnet11/dotnet test PushbulletSharp.sln --no-build --nologo` · linter: `brak`
- Aplikacja: brak — to biblioteka; S1 i S2 używają małych programów w katalogach z `mktemp -d`, które po wszystkim trzeba usunąć, a serwer zatrzymać.
- Stan wyjściowy: build 0 błędów i ostrzeżeń; testy 15 przechodzi, 40 pominiętych, 0 porażek; szczegóły: [`artifacts/baseline.md`](artifacts/baseline.md)
- Systemowy `dotnet` 8 nie zbuduje celu `net11.0` (NETSDK1045); do repo używaj `/opt/dotnet11/dotnet`.
- `/opt/dotnet11` ma tylko runtime 11, a systemowy tylko 8: program `net8.0` uruchamiaj systemowym `dotnet`.
- Nie ustawiaj `PUSHBULLET_TEST_API_KEY`: 40 testów wysłałoby prawdziwe pushe.
- `dotnet list` wymaga pełnej ścieżki do `.sln`. Linter pomijaj w `relay-tests.sh`.
- Komunikat `VSTEST_ARTIFACTS_DIRECTORY environment variable was not found…` jest niegroźny; był też w stanie wyjściowym.
- Nie buduj dwóch kopii tego samego katalogu równolegle (wspólne `obj/`); skrypty używają osobnych katalogów.

## Zmiany tymczasowe

<!-- Kod dodany tylko na czas prac (diagnostyka, flagi, stuby): `ścieżka` → `Symbol`, krok, kiedy usunąć. Przed review końcowym lista pusta albo z uzasadnieniem. -->
(brak)

## Poza zakresem

- `PushbulletSharp.WebSocketConsole` — poza `.sln` decyzją z poprzedniego planu (D5).
- Publikacja, wersja i metadane paczki — użytkownik o to nie prosił.
- Zmiany w kodzie `.cs`, w tym metody asynchroniczne — podbicie ich nie wymaga.
- 40 testów na prawdziwym API — wymagają klucza użytkownika.

## Kolejność prac

Handoff `STEP{N}` pisze krok poprzedni przy zamykaniu, więc dalsze kroki mają tu tylko `Notatki:`. Wpisy `P{n}` i `R` to review, bez handoffu. Statusy: `[ ]` zaplanowany · `[~]` w toku · `[x]` wykonany · `[-]` anulowany.

1. [x] **Cele .NET 11, potwierdzenie pakietów i README.** Wykonany 2026-12-23, handoff: [`STEP1`](dotnet-11.STEP1.md).
   Zmiany: biblioteka `netstandard2.0;net11.0`, testy `net11.0`, README, skrypty M1 i M2. Odchylenia: brak. Skorygowane wartości: brak. Decyzje: brak nowych. Artefakty: `artifacts/build_step1.txt`, `artifacts/test_step1.txt`, `artifacts/packages_step1.txt`, `artifacts/api_check_step1.txt`, `artifacts/ns20_tests_step1.txt`

2. [x] **Poprawka README po review.** Wykonany 2026-12-23, handoff: [`STEP2`](dotnet-11.STEP2.md).
   Zakres: R1-1. Zmiany: usunięte „or later” w `README.md`. Odchylenia: brak. Skorygowane wartości: brak. Decyzje: D6. Artefakty: brak

R. [x] **Review i podsumowanie.** Wykonany 2026-12-23.
   Runda 1: [raport](review/review_r1.md), [scenariusze](review/scenarios_r1.md), drzewo: 4521d201791dc3747859ba41b3e4424de89ecca9, werdykt: GOTOWE, decyzje: D6
   Runda 2: [raport](review/review_r2.md), [scenariusze](review/scenarios_r2.md), drzewo: af3efcfbb2ee53fb7700d49d2746f02b34d1484c, werdykt: GOTOWE, decyzje: brak

## Podsumowanie

Zakończony 2026-12-23. Werdykt końcowy: GOTOWE ([runda 2](review/review_r2.md)).

### Zmiany

1. Krok 1: biblioteka celuje w `netstandard2.0;net11.0` (D4), testy w `net11.0`, README podaje platformy i SDK.
2. Krok 2: README bez „or later” przy SDK (R1-1, D6).

### Cele

| # | Wynik | Przed | Po |
|---|---|---|---|
| 1 | osiągnięty | tylko `netstandard2.0` | `netstandard2.0` i `net11.0`, 0 błędów i ostrzeżeń |
| 2 | osiągnięty | `net8.0`: 15 przechodzi, 40 pominiętych | `net11.0`: tak samo, 0 porażek |
| 3 | osiągnięty bez zmian | najnowsze stabilne | te same wersje, potwierdzone |
| 4 | osiągnięty | README bez wersji SDK | platformy i SDK .NET 11 |

### Scenariusze

S1 i S2: `działa`. Wykonane w rundzie 1; potem zmienił się tylko README ([runda 2](review/scenarios_r2.md)).

### Odchylenia i znaleziska

- R1-1 (drobne, [runda 1](review/review_r1.md)) naprawione w kroku 2. Zaakceptowanych i odłożonych brak.
- 40 testów na prawdziwym API pozostaje pominiętych, bo wymagają klucza użytkownika.

### Poza zakresem i propozycje dalszych prac

- Opis i tytuł PR #1 mówią o SDK .NET 8; użytkownik zmieni je i wypchnie commit sam (D1).
- Przed wydaniem paczki: testy z kluczem API i nowa wersja.
- Do konwencji repozytorium: testy sprawdzają wydanie `net11.0`, a `netstandard2.0` sprawdza osobno M2.

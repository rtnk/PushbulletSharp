# Review: modernizacja-dotnet — runda 3

Werdykt: GOTOWE
Tryb: końcowy · Część: całość
Zakres: `git diff 1320089` — 12 plików bez katalogu planów; HEAD: `14f6d1e`; uruchomione: `relay-tests.sh --force` (build i testy przez `offline.sh`), `dotnet list … package --vulnerable --include-transitive`, M1 (`api_check.sh` z własnym `API_CHECK_DIR`), build kopii z `git archive HEAD`, kompilacja przykładu z README i wywołań dotychczasowych konstruktorów na `net461`, `net472` i `net48`, program sprawdzający domyślnego klienta przez `offline.sh` (programy i kopie poza repo)

## Cele

| # | Cel | Status | Dowód |
|---|---|---|---|
| 1 | Build i testy na .NET 8 SDK na Linuksie; `netstandard2.0` i `net8.0` | spełniony | SDK 8.0.134; build: kod 0, 0 błędów, 0 ostrzeżeń, tak samo w kopii z `git archive HEAD`; testy: kod 0; `PushbulletSharp/PushbulletSharp.csproj` i `PushbulletSharp.Tests/PushbulletSharp.Tests.csproj` → `TargetFramework` |
| 2 | Pakiety z NuGeta bez podatności, usunięte DLL i `packages.config` | spełniony | `--vulnerable --include-transitive`: „has no vulnerable packages” dla obu projektów; `ls` obu plików: „No such file or directory”; wersje w `.csproj` zgodne z D2 |
| 3 | Własny `HttpClient` używany do każdego żądania, także na S3 (przez `Create`, D10) | spełniony | `PushbulletSharp/PushbulletClient.cs` → `Create`; `grep -n 'new HttpClient()'`: 5 miejsc (l. 1218, 1250, 1284, 1315, 1539), w każdym nowy klient powstaje tylko wtedy, gdy `_httpClient` jest `null`; test `PushFileSendsAllRequestsThroughSuppliedClient` przechodzi; S1 `działa` |
| 4 | Testy offline: notatka, lista pushy, 401, 429 | spełniony | `PushbulletSharp.Tests/HttpClientTests.cs` → `PushNoteUsesSuppliedClient`, `GetPushesReturnsPushesAndCursor`, `UnauthorizedThrowsHttpRequestException`, `TooManyRequestsThrowsHttpRequestException`; przechodzą przez `offline.sh` |
| 5 | 429 daje komunikat `TooManyRequests` (D4) | spełniony | `PushbulletSharp/PushbulletClient.cs` → `HandleOtherStatusCodes`, `case 429`; test offline 429; S1 `działa` |
| 6 | Zwykłe `dotnet test` nie łączy się z siecią (D3) | spełniony | `offline.sh`: 55 testów, 15 przechodzi, 40 pominiętych, 0 porażek; `TestBase.TestInit` i `EncryptionTestBase.TestInit` wołają `Assert.Inconclusive` przed utworzeniem klienta; `HttpClientTests` używa tylko `StubHandler` |

## Warunki do zachowania i zakres

- Build, testy i linter — OK — build: 0 błędów, 0 ostrzeżeń; testy: 0 porażek, 15 przechodzi, 40 pominiętych, tyle samo co w `artifacts/baseline.md` „Po kroku 4”; lintera nie ma
- Publiczne API z bazowego SHA (D6) — OK — M1: `API: ZGODNE`, kod 0
- Kod użytkowników kompiluje się bez zmian, także z literałem `null` — OK — S2 `działa` na `net8.0` i `net472` (D11). Wiersz S2 pochodzi z rundy 2; `git diff 528c57d -- :/ ':/!docs/plans'` potwierdza, że od tamtej pory zmienił się tylko `README.md`. Dodatkowo wywołania obu dotychczasowych konstruktorów kompilują się z 0 błędów na `net461`, `net472` i `net48` bez referencji do `System.Net.Http`
- Typy wyjątków w 4 metodach żądań — OK — w diffie zmienia się tylko wybór klienta; testy `UnauthorizedThrowsHttpRequestException` i `TransportErrorThrowsAggregateException`
- Obsługa odpowiedzi S3 — OK — `PushFileToAmazonAWS` nadal nie sprawdza kodu HTTP, a niepusta treść daje `Exception`; test `PushFileThrowsUploadResponseContent`
- Komunikaty błędów innych niż 429 — OK — `git diff --stat 1320089 -- PushbulletSharp/Constants` puste, w `HandleOtherStatusCodes` zmieniony tylko `case 429`; test 401
- Zgodność szyfrowania — OK — 3 testy `EncryptionUtilityTests` przechodzą; `EncryptionPasswordCreatesKeyThroughSuppliedClient` przechodzi
- Klient bez podanego `HttpClient` — OK — diff: `_httpClient ?? new HttpClient()` przy każdym żądaniu, a `PushFileToAmazonAWS` nadal zamyka własnego klienta. Własny program przez `offline.sh`: GET, POST, DELETE i formularz OAuth bez sieci → `AggregateException` z `HttpRequestException`; wysyłka pliku na lokalny serwer: pusta odpowiedź 500 → bez wyjątku, niepusta 200 → `Exception` z jej treścią. W zestawie testów tę ścieżkę pokrywają tylko testy sieciowe (np. `PushbulletPushFileTest`, `RequestTokenTest`), pomijane bez klucza (D3)
- Wersja zestawu i atrybuty — OK — `git diff --stat 1320089 -- PushbulletSharp/Properties` puste
- Pliki `PushbulletSharp.WebSocketConsole/` (D5) — OK — `git diff --stat 1320089 -- PushbulletSharp.WebSocketConsole` puste
- Brak połączeń z `api.pushbullet.com` — OK dla tego review — testy i własny program uruchamiane tylko przez `offline.sh`, pozostałe programy tylko kompilowane
- Poza zakresem — OK — w diffie nie ma metod asynchronicznych, metadanych paczki, `PushList`/`PushAddress`, `.vs/` ani poprawek `GetPushes` i `RequestToken`
- Istniejące testy — OK — zmienione tylko klasy bazowe i dziedziczenie `EncryptionUtilityTests` (D3); asercje bez zmian

## Znaleziska

| ID | Waga | Miejsce | Opis | Propozycja |
|---|---|---|---|---|
| (brak) | | | | |

## Rozbieżności z notami wykonawców

- Brak rozbieżności: 12 zmienionych plików to dokładnie suma `Pliki kroku:` z `STEP1`–`STEP4`; plików nieśledzonych poza katalogiem planów nie ma.
- Wyniki z not kroku 4 (build, testy 55/15/40/0, kompilacja przykładu z README na `net472` z referencją i bez niej) potwierdzone własnym uruchomieniem.

## Zmiany tymczasowe i kod diagnostyczny

- (brak) w repozytorium — lista w planie jest pusta, a w diffie nie ma kodu diagnostycznego.
- Poza repozytorium: katalog roboczy tego review usunięty. W `/tmp` zostały katalogi, których to review nie utworzyło i nie usuwało: `/tmp/pb_api_check` i `/tmp/tmp.Q9C36ImIVW` (oba wymienione w raporcie rundy 2) oraz sześć kopii `s2_consumer`: `/tmp/tmp.MfO8wLtqio`, `/tmp/tmp.SonMfS5gXU`, `/tmp/tmp.rYHyBzRexr`, `/tmp/tmp.t6x0F0zVsl`, `/tmp/tmp.vwYY6TaDg2`, `/tmp/tmp.xuSpag0oDQ`. Plan każe po S1 i S2 usunąć takie katalogi i `/tmp/pb_api_check`.

## Poprzednia runda

- R2-1 — naprawione — `README.md` → „Using your own HttpClient” ma zdanie o `<Reference Include="System.Net.Http" />` (D12). Przykład wycięty z README: z tą referencją 0 błędów na `net461`, `net472` i `net48`; bez niej `CS1069` i 2 × `CS0012` na `net472` i `net48`. Druga część zdania, że wywołania konstruktorów jej nie potrzebują, też się potwierdza (0 błędów).
- Regresja po kroku 4 — brak — `git diff 528c57d -- :/ ':/!docs/plans'` obejmuje tylko 2 dodane linie w `README.md`; build, testy i M1 przechodzą.

## Niezweryfikowane

- 40 testów sieciowych z ustawionym `PUSHBULLET_TEST_API_KEY` — plan zabrania łączenia się z prawdziwym API; sprawdzone tylko pomijanie bez klucza. Nie wpływa na żaden cel ani na werdykt.

# Review: modernizacja-dotnet — runda 2

Werdykt: GOTOWE
Tryb: końcowy · Część: całość
Zakres: `git diff 1320089` — 12 plików bez katalogu planów; HEAD: `528c57d`; uruchomione: `relay-tests.sh --force` (build i testy przez `offline.sh`), `dotnet list … package --vulnerable --include-transitive`, M1 (`api_check.sh`), czysty build kopii z `git archive HEAD`, własne kompilacje programu użytkownika na `net461`, `net472` i `net48` oraz przykładu z README na `net472`, program sprawdzający domyślnego klienta przez `offline.sh` (wszystko poza repo)

## Cele

| # | Cel | Status | Dowód |
|---|---|---|---|
| 1 | Build i testy na .NET 8 SDK na Linuksie; `netstandard2.0` i `net8.0` | spełniony | SDK 8.0.134; build: 0 błędów, 0 ostrzeżeń, także w czystej kopii; testy: kod 0; `PushbulletSharp/PushbulletSharp.csproj` i `PushbulletSharp.Tests/PushbulletSharp.Tests.csproj` → `TargetFramework` |
| 2 | Pakiety z NuGeta bez podatności, usunięte DLL i `packages.config` | spełniony | `--vulnerable --include-transitive`: „has no vulnerable packages” dla obu projektów; `ls` obu plików: „No such file or directory”; wersje zgodne z D2 |
| 3 | Własny `HttpClient` używany do każdego żądania, także na S3 (przez `Create`, D10) | spełniony | `PushbulletSharp/PushbulletClient.cs` → `Create`; `grep -n 'new HttpClient()'`: 5 miejsc, każde najpierw sięga po `_httpClient` (`GetRequest`, `PostRequest`, `PostFormUrlEncodedContentRequest`, `DeleteRequest`, `PushFileToAmazonAWS`); test `PushFileSendsAllRequestsThroughSuppliedClient` przechodzi; S1 `działa` |
| 4 | Testy offline: notatka, lista pushy, 401, 429 | spełniony | `PushbulletSharp.Tests/HttpClientTests.cs` → `PushNoteUsesSuppliedClient`, `GetPushesReturnsPushesAndCursor`, `UnauthorizedThrowsHttpRequestException`, `TooManyRequestsThrowsHttpRequestException`; przechodzą przez `offline.sh` |
| 5 | 429 daje komunikat `TooManyRequests` (D4) | spełniony | `PushbulletSharp/PushbulletClient.cs` → `HandleOtherStatusCodes`, `case 429`; test offline 429; S1 `działa` („429 Too Many Requests…”) |
| 6 | Zwykłe `dotnet test` nie łączy się z siecią (D3) | spełniony | `offline.sh`: 55 testów, 15 przechodzi, 40 pominiętych, 0 porażek; `TestBase.TestInit` i `EncryptionTestBase.TestInit` wołają `Assert.Inconclusive` przed utworzeniem klienta |

## Warunki do zachowania i zakres

- Build, testy i linter — OK — build: 0 błędów, 0 ostrzeżeń; testy: 0 porażek, 15 przechodzi, 40 pominiętych, tyle samo co w `artifacts/baseline.md` „Po kroku 3”; lintera nie ma
- Publiczne API z bazowego SHA (D6) — OK — M1: `API: ZGODNE`, kod 0
- Kod użytkowników kompiluje się bez zmian, także z literałem `null` — OK — S2 `działa` na `net8.0` i `net472` (D11); dodatkowo `Program.cs` z S2 kompiluje się z 0 błędów na `net461`, `net472` i `net48` z DLL oraz na `net472` i `net48` przez `ProjectReference`, bez referencji do `System.Net.Http`
- Typy wyjątków w 4 metodach żądań — OK — w diffie zmienia się tylko wybór klienta; testy `UnauthorizedThrowsHttpRequestException` i `TransportErrorThrowsAggregateException`
- Obsługa odpowiedzi S3 — OK — `PushFileToAmazonAWS` nadal nie sprawdza kodu HTTP; test `PushFileThrowsUploadResponseContent`
- Komunikaty błędów innych niż 429 — OK — `PushbulletConstants.cs` bez zmian, w `HandleOtherStatusCodes` zmieniony tylko `case 429`; test 401
- Zgodność szyfrowania — OK — 3 testy `EncryptionUtilityTests` przechodzą; `EncryptionPasswordCreatesKeyThroughSuppliedClient` daje klucz z dokumentacji
- Klient bez podanego `HttpClient` — OK — diff: `_httpClient ?? new HttpClient()` przy każdym żądaniu, a `PushFileToAmazonAWS` nadal zamyka własnego klienta. Własny program przez `offline.sh`: `PushNote` bez sieci → `AggregateException`; wysyłka pliku na lokalny serwer: pusta odpowiedź 500 → bez wyjątku, niepusta 200 → `Exception` z jej treścią
- Wersja zestawu i atrybuty — OK — `git diff --stat 1320089 -- PushbulletSharp/Properties` puste
- Pliki `PushbulletSharp.WebSocketConsole/` (D5) — OK — `git diff --stat 1320089 -- PushbulletSharp.WebSocketConsole` puste
- Brak połączeń z `api.pushbullet.com` — OK dla tego review — testy i własny program uruchamiane tylko przez `offline.sh`, pozostałe programy tylko kompilowane
- Poza zakresem — OK — w diffie nie ma metod asynchronicznych, metadanych paczki, `PushList`/`PushAddress`, `.vs/` ani poprawek `GetPushes` i `RequestToken`
- Istniejące testy — OK — zmienione tylko klasy bazowe i dziedziczenie `EncryptionUtilityTests` (D3); w `HttpClientTests.cs` krok 3 zmienił tylko 4 wywołania tworzące klienta (D10), asercje bez zmian

## Znaleziska

| ID | Waga | Miejsce | Opis | Propozycja |
|---|---|---|---|---|
| R2-1 | drobne | `README.md` → „Using your own HttpClient” | README podaje .NET Framework od 4.6.1 jako wspierany, ale przykład z `Create` nie kompiluje się w projekcie SDK-style na `net472` bez referencji do `System.Net.Http` (`CS1069` i 2 × `CS0012`). Z `<Reference Include="System.Net.Http" />` daje 0 błędów. Dotyczy tylko nowego kodu, który sam używa `HttpClient`; dotychczasowe wywołania działają bez tej referencji. | Dodać w README jedno zdanie po angielsku o tej referencji dla projektów .NET Framework. |

## Rozbieżności z notami wykonawców

- Brak rozbieżności w plikach: 12 zmienionych plików to dokładnie suma `Pliki kroku:` z `STEP1`, `STEP2` i `STEP3`; plików nieśledzonych poza katalogiem planów nie ma.
- Wyniki z not kroku 3 (build, 55/15/40/0, M1) potwierdzone własnym uruchomieniem, a S2 raportem scenariuszy.

## Zmiany tymczasowe i kod diagnostyczny

- (brak) w repozytorium — lista w planie jest pusta, a w diffie nie ma kodu diagnostycznego.
- Poza repozytorium zostały katalogi robocze tego review: `/tmp/tmp.Q9C36ImIVW` (37 MB) i `/tmp/pb_api_check` (36 MB). Pierwsze polecenie, które kończyło się usunięciem katalogu tymczasowego, zablokowała kontrola bezpieczeństwa Claude Code, więc ich nie usuwałem. Są niepotrzebne; usunięcie zostaje użytkownikowi.

## Poprzednia runda

- R1-1 — naprawione — konstruktor z `HttpClient` jest prywatny, klienta tworzy `PushbulletClient.Create` o sygnaturze z D10. Program z S2 na `net472` i `net48` bez `System.Net.Http` kompiluje się z bieżącą biblioteką z 0 błędów (DLL i `ProjectReference`), a S2 obejmuje teraz `net472` (D11).
- Regresja po kroku 3 — brak — `git diff 8b6d480 -- :/ ':/!docs/plans'` obejmuje 3 pliki: konstruktor i `Create` w `PushbulletClient.cs`, 4 wywołania w `HttpClientTests.cs`, 2 w `README.md`; metody żądań bez zmian, testy i M1 przechodzą.

## Niezweryfikowane

- 40 testów sieciowych z ustawionym `PUSHBULLET_TEST_API_KEY` — plan zabrania łączenia się z prawdziwym API; sprawdzone tylko pomijanie bez klucza. Nie wpływa na żaden cel ani na werdykt.

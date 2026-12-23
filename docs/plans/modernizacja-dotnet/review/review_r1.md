# Review: modernizacja-dotnet — runda 1

Werdykt: WYMAGA POPRAWEK
Tryb: końcowy · Część: całość
Zakres: `git diff 1320089` — 12 plików bez katalogu planów; HEAD: `8b6d480`; uruchomione: `relay-tests.sh --force` (build i testy przez `offline.sh`), czysty build kopii poza repo, `dotnet list … package --vulnerable --include-transitive` i `--outdated`, M1 (`api_check.sh` z własnym `API_CHECK_DIR`), własne kompilacje programu użytkownika na `net461`, `net472` i `net48` w katalogach tymczasowych (usunięte)

## Cele

| # | Cel | Status | Dowód |
|---|---|---|---|
| 1 | Build i testy na .NET 8 SDK na Linuksie; `netstandard2.0` i `net8.0` | spełniony | SDK 8.0.134; build: 0 błędów, 0 ostrzeżeń, także czysty build kopii; testy: kod 0; `PushbulletSharp/PushbulletSharp.csproj` i `PushbulletSharp.Tests/PushbulletSharp.Tests.csproj` → `TargetFramework` |
| 2 | Pakiety z NuGeta bez podatności, usunięte DLL i `packages.config` | spełniony | `--vulnerable --include-transitive`: brak podatnych pakietów w obu projektach; `--outdated`: brak aktualizacji; `ls` obu plików: „No such file or directory” |
| 3 | Własny `HttpClient` używany do każdego żądania, także na S3 | spełniony | `grep -n 'new HttpClient()'`: 5 miejsc, każde używa `_httpClient`, gdy został podany (`PushbulletSharp/PushbulletClient.cs` → `GetRequest`, `PostRequest`, `PostFormUrlEncodedContentRequest`, `DeleteRequest`, `PushFileToAmazonAWS`); test `PushFileSendsAllRequestsThroughSuppliedClient` przechodzi; S1 `działa`. Sposób dodania konstruktora powoduje R1-1 |
| 4 | Testy offline: notatka, lista pushy, 401, 429 | spełniony | `PushbulletSharp.Tests/HttpClientTests.cs` → `PushNoteUsesSuppliedClient`, `GetPushesReturnsPushesAndCursor`, `UnauthorizedThrowsHttpRequestException`, `TooManyRequestsThrowsHttpRequestException`; przechodzą przez `offline.sh` |
| 5 | 429 daje komunikat `TooManyRequests` (D4) | spełniony | `PushbulletSharp/PushbulletClient.cs` → `HandleOtherStatusCodes`, `case 429`; test offline 429; S1 `działa` („429 Too Many Requests…”) |
| 6 | Zwykłe `dotnet test` nie łączy się z siecią (D3) | spełniony | `offline.sh`: 55 testów, 15 przechodzi, 40 pominiętych, 0 porażek; `TestBase.TestInit` i `EncryptionTestBase.TestInit` wołają `Assert.Inconclusive` przed utworzeniem klienta |

## Warunki do zachowania i zakres

- Build, testy i linter — OK — build: 0 błędów, 0 ostrzeżeń; testy: 0 porażek, 15 przechodzi, 40 pominiętych, tyle samo co w `artifacts/baseline.md` „Po kroku 2”; lintera nie ma
- Publiczne API z bazowego SHA (D6) — OK — M1: `API: ZGODNE`, kod 0
- Kod użytkowników kompiluje się bez zmian, także z literałem `null` — naruszenie — S2 `działa`, ale sprawdza tylko `net8.0`; na `net472` i `net48` ten sam kod kompiluje się z biblioteką z bazowego SHA, a z bieżącą daje CS0012 → R1-1
- Typy wyjątków w 4 metodach żądań — OK — w diffie zmienia się tylko wybór klienta; testy `UnauthorizedThrowsHttpRequestException` i `TransportErrorThrowsAggregateException`
- Obsługa odpowiedzi S3 — OK — `PushFileToAmazonAWS` nadal nie sprawdza kodu HTTP; test `PushFileThrowsUploadResponseContent`
- Komunikaty błędów innych niż 429 — OK — `PushbulletConstants.cs` bez zmian, w `HandleOtherStatusCodes` zmieniony tylko `case 429`; test 401
- Zgodność szyfrowania — OK — 3 testy `EncryptionUtilityTests` przechodzą; test `EncryptionPasswordCreatesKeyThroughSuppliedClient` daje klucz z dokumentacji
- Klient bez podanego `HttpClient` — OK — przegląd diffu: `_httpClient ?? new HttpClient()` na każde żądanie, a w `PushFileToAmazonAWS` własny klient nadal jest zamykany
- Wersja zestawu i atrybuty — OK — `git diff --stat 1320089 -- PushbulletSharp/Properties` puste
- Pliki `PushbulletSharp.WebSocketConsole/` (D5) — OK — `git diff --stat` puste
- Brak połączeń z `api.pushbullet.com` — OK dla tego review — testy uruchamiane tylko przez `offline.sh`, własne programy tylko kompilowane
- Poza zakresem — OK — w diffie nie ma metod asynchronicznych, metadanych paczki, `PushList`/`PushAddress`, `.vs/` ani poprawek `GetPushes` i `RequestToken`
- Istniejące testy — OK — zmienione tylko klasy bazowe i dziedziczenie `EncryptionUtilityTests`, zgodnie z D3; asercje bez zmian

## Znaleziska

| ID | Waga | Miejsce | Opis | Propozycja |
|---|---|---|---|---|
| R1-1 | blokujące | `PushbulletSharp/PushbulletClient.cs` → konstruktor `PushbulletClient(string, HttpClient, TimeZoneInfo, string)` | Projekt SDK-style na .NET Framework 4.7.2 lub 4.8 bez referencji do `System.Net.Http` przestaje się kompilować. Nowe przeciążenie zmusza kompilator do poznania typu `HttpClient` przy każdym wywołaniu konstruktora z 2 lub 3 argumentami. SDK nie dodaje tej referencji domyślnie (`Microsoft.NET.Sdk.BeforeCommon.targets` → `_SDKImplicitReference`). Wynik dla `("t", tz)`, `("t","x")`, `("t","x",tz)`, `("t",null)`, `("t",null,tz)`: biblioteka z bazowego SHA daje 0 błędów, bieżąca 5 × `error CS0012: The type 'HttpClient' is defined in an assembly that is not referenced`. `("t")` się kompiluje. Na `net472` tak samo jest przy referencji do DLL, `ProjectReference` i `PackageReference`; `net48` sprawdzony z DLL. Na `net461` jest 0 błędów. README podaje .NET Framework od 4.6.1 jako wspierany, a S2 obejmuje tylko `net8.0`. | Wymaga decyzji użytkownika, bo zmienia D7 albo warunek. (a) Konstruktor prywatny i publiczna metoda statyczna, np. `PushbulletClient.Create(accessToken, httpClient, …)`: sprawdzone na kopii, program na `net472` kompiluje się z 0 błędów. Trzeba wtedy dostosować testy, README i cel 3. (b) Przyjąć skutek wpisem w „Decyzje” i opisać w README wymaganą referencję `<Reference Include="System.Net.Http" />`: sprawdzone, 0 błędów. W obu przypadkach warto dodać `net472` do S2 (pakiet `Microsoft.NETFramework.ReferenceAssemblies` działa na Linuksie). |

## Rozbieżności z notami wykonawców

- Brak rozbieżności w plikach: 12 zmienionych plików to dokładnie suma `Pliki kroku:` z `STEP1` i `STEP2`; plików nieśledzonych poza katalogiem planu nie ma.
- Wyniki z not (build, 55/15/40/0, M1, 5 miejsc z `HttpClient`) potwierdzone własnym uruchomieniem. Wynik S2 w `STEP2` jest prawdziwy, ale dotyczy tylko `net8.0` (R1-1).

## Zmiany tymczasowe i kod diagnostyczny

- (brak) — lista w planie jest pusta, a w diffie nie ma kodu diagnostycznego

## Poprzednia runda

- (brak)

## Niezweryfikowane

- 40 testów sieciowych z ustawionym `PUSHBULLET_TEST_API_KEY` — plan zabrania łączenia się z prawdziwym API; sprawdzone tylko pomijanie bez klucza. Nie wpływa na żaden cel.

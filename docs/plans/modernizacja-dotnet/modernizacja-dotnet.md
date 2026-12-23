# Plan: PushbulletSharp na .NET SDK, z pakietami z NuGeta i własnym HttpClient

Status planu: zakończony
Tryb: pełny
Gałąź robocza: `relay/modernizacja-dotnet` · docelowa: `origin/Integration`
Bazowy SHA: `1320089` (2026-12-23)
Dotyczy: `PushbulletSharp/`, `PushbulletSharp.Tests/`, `PushbulletSharp.sln`, `ExternalLibraries/`, `README.md`
Katalog: artefakty w [`artifacts/`](artifacts/), raporty review w [`review/`](review/)
Poprzedni plan: brak

## Cele

1. `dotnet build PushbulletSharp.sln` i `dotnet test PushbulletSharp.sln` przechodzą na .NET 8 SDK na Linuksie; biblioteka celuje w `netstandard2.0`, testy w `net8.0`.
2. Newtonsoft.Json i BouncyCastle pochodzą z NuGeta, w aktualnych wersjach bez znanych podatności; `ExternalLibraries/BouncyCastle.dll` i `PushbulletSharp/packages.config` znikają z repo.
3. `PushbulletClient` przyjmuje własny `HttpClient` i używa go do każdego żądania, także do wysyłki pliku na S3.
4. Testy offline pokrywają: wysłanie notatki, pobranie listy pushy, błędy 401 i 429.
5. Błąd 429 daje komunikat `TooManyRequests` zamiast tekstu o 400 (D4).
6. Zwykłe `dotnet test` nie łączy się z siecią: testy wymagające prawdziwego API są pomijane bez klucza (D3).

## Co musi zostać zachowane

| Element | Jak sprawdzić |
|---|---|
| Publiczne API z bazowego SHA, z nazwami parametrów (D6) | M1 (`artifacts/api_check.sh`) |
| Kod użytkowników kompiluje się bez zmian, także wywołania z literałem `null` | S2 |
| Typy wyjątków w 4 metodach żądań do API: kody inne niż 200 → `HttpRequestException` bez opakowania; błąd transportu → `AggregateException` | testy offline z kroku 2; przegląd diffu `PushbulletClient.cs` |
| Obsługa odpowiedzi S3 w `PushFileToAmazonAWS`: kod HTTP nie jest sprawdzany, niepusta treść → `Exception` z tą treścią | test offline `PushFile`; przegląd diffu |
| Komunikaty błędów innych niż 429 | przegląd diffu `PushbulletConstants.cs` i `HandleOtherStatusCodes`; test 401 |
| Zgodność szyfrowania z dokumentacją Pushbullet | `EncryptionUtilityTests` (3 testy) |
| Zachowanie klienta bez podanego `HttpClient`: nowy `HttpClient` na żądanie, jak dotąd | przegląd diffu `PushbulletClient.cs` |
| Wersja zestawu 3.1.0.0 i pozostałe atrybuty z `AssemblyInfo.cs` | brak zmian w `PushbulletSharp/Properties/AssemblyInfo.cs` |
| Pliki `PushbulletSharp.WebSocketConsole/` (D5) | `git diff --stat 1320089 -- PushbulletSharp.WebSocketConsole` jest puste |
| Nic nie łączy się z `api.pushbullet.com` podczas prac | testy tylko przez `artifacts/offline.sh` |

## Jak to działa teraz

<!-- Stan z chwili planowania; kroki tej sekcji nie aktualizują. -->
- Biblioteka jest projektem PCL (`PushbulletSharp/PushbulletSharp.csproj`, Profile111, v4.5), testy i konsola to stare projekty .NET Framework 4.5 i 4.5.2. Żaden nie buduje się w .NET SDK ([`artifacts/baseline.md`](artifacts/baseline.md)).
- `PushbulletSharp/PushbulletClient.cs` → `PushbulletClient` ma dwa konstruktory: `(accessToken, timeZoneInfo = null)` i `(accessToken, encryptionPassword, timeZoneInfo = null)`. Drugi **wysyła żądanie już w konstruktorze**: `SetEncryptionKey` → `CurrentUsersInformation` → `GetRequest`.
- Żądania idą przez `GetRequest`, `PostRequest`, `PostFormUrlEncodedContentRequest` i `DeleteRequest`; każde tworzy `new HttpClient()` (ok. l. 1172, 1204, 1238, 1269) i nagłówek `Authorization` ustawia na żądaniu. Piąte miejsce to `PushFileToAmazonAWS` (ok. l. 1492): `using (var httpClient = new HttpClient())` i `PostAsync` na adres z odpowiedzi API.
- Adresy są bezwzględne (`PushbulletConstants.BaseUrl`), więc `BaseAddress` podanego klienta nie ma znaczenia.
- Żądania czekają na `.Result`, stąd `AggregateException` przy błędzie transportu. Kody inne niż 200 obsługuje `HandleOtherStatusCodes` i rzuca `HttpRequestException` bezpośrednio.
- (De)serializacja żądań i odpowiedzi to `DataContractJsonSerializer` (`PushbulletSharp/Extensions/PushbulletSharpExtensions.cs` → `ToJson`, `JsonToOjbect`). Newtonsoft jest użyty tylko w `PushbulletClient.ProcessStreamResponse`, BouncyCastle tylko w `PushbulletSharp/Encryption/EncryptionUtility.cs`. Typy obu bibliotek nie występują w publicznym API.
- Testy (MSTest, 43): 40 łączy się z prawdziwym API, bo `TestBase` i `EncryptionTestBase` tworzą zwykłego klienta z kluczem zastępczym. Tylko 3 testy `EncryptionUtilityTests` są lokalne, ale też dziedziczą po `TestBase`.

## Problemy

| # | Element | Teraz | Oczekiwane | Krok |
|---|---|---|---|---|
| 1 | Pliki projektów i `.sln` | 3 błędy buildu | 0 błędów, 0 ostrzeżeń (tyle dał prototyp) | 1 |
| 2 | `EncryptionUtility` → `AesFastEngine` | klasy nie ma w BouncyCastle.Cryptography 2.x (CS0246, 2 miejsca) | `AesEngine` | 1 |
| 3 | Newtonsoft.Json 9.0.1, BouncyCastle jako plik DLL | stare wersje, DLL w repo | pakiety z D2 | 1 |
| 4 | 40 testów łączy się z API | zwykłe `dotnet test` wysyła żądania | pomijane bez zmiennej środowiskowej | 1 |
| 5 | `new HttpClient()` w 5 miejscach | nie da się testować bez sieci | podany klient używany wszędzie | 2 |
| 6 | `HandleOtherStatusCodes` → `case 429` | tekst `StatusCodeExceptions.BadRequest` | `StatusCodeExceptions.TooManyRequests` (stała już istnieje) | 2 |

## Proponowane zmiany

### Projekty i pakiety

Projekty SDK-style w miejscu starych, pod tymi samymi ścieżkami. `GenerateAssemblyInfo=false`, bo atrybuty zostają w istniejących `AssemblyInfo.cs`. Konsola znika tylko z `.sln` (D5). Wersje: D2.

### Testy sieciowe

`TestBase.TestInit` i `EncryptionTestBase.TestInit` czytają `PUSHBULLET_TEST_API_KEY`; gdy jest pusta, wołają `Assert.Inconclusive` **przed** utworzeniem klienta (D3). `EncryptionUtilityTests` przestaje dziedziczyć po `TestBase`, żeby 3 lokalne testy nadal działały. Asercje się nie zmieniają.

### Własny HttpClient

Publiczna metoda statyczna (D10, zamiast konstruktora z D7): `PushbulletClient.Create(string accessToken, HttpClient httpClient, TimeZoneInfo timeZoneInfo = null, string encryptionPassword = null)`; konstruktor z `HttpClient` jest prywatny. Podany klient należy do wywołującego: biblioteka go nie zamyka i nie zmienia.

## Decyzje

- **D1** (użytkownik, 2026-12-23): praca na gałęzi `relay/modernizacja-dotnet` — jesteśmy na docelowej `Integration`. Odrzucone: commity wprost na `Integration`.
- **D2** (agent, 2026-12-23): Newtonsoft.Json 13.0.4, BouncyCastle.Cryptography 2.7.0, Microsoft.NET.Test.Sdk 18.13.0, MSTest.TestAdapter i MSTest.TestFramework 4.5.3 — najnowsze stabilne na dziś, sprawdzone w prototypie i bez zgłoszonych podatności. Odrzucone: `Portable.BouncyCastle`, dawna paczka zastąpiona przez `BouncyCastle.Cryptography`.
- **D3** (użytkownik, 2026-12-23): testy sieciowe są pomijane, dopóki nie ma `PUSHBULLET_TEST_API_KEY` — `dotnet test` jest bezpieczne, a testy zostają dla właściciela klucza. Obejmuje to potrzebne zmiany w istniejących testach (klasy bazowe, dziedziczenie `EncryptionUtilityTests`). Odrzucone: stałe `[Ignore]`.
- **D4** (użytkownik, 2026-12-23): 429 dostaje komunikat `TooManyRequests`, typ wyjątku bez zmian — to pomyłka w kodzie. Odrzucone: pozostawienie tekstu o 400.
- **D5** (użytkownik, 2026-12-23): `PushbulletSharp.WebSocketConsole` znika z `.sln`, jej pliki zostają bez zmian — inaczej build na Linuksie pada. Skutek przyjęty: aplikacja (.NET 4.5.2) nie zbuduje się z biblioteką netstandard2.0. Odrzucone: migracja konsoli.
- **D6** (użytkownik, 2026-12-23): punktem odniesienia zgodności API jest kod z bazowego SHA. Odrzucone: paczka NuGet 3.1.0, która zawiera starszy kod (zestaw 3.0.0.1) z usuniętymi już `PushList` i `PushAddress`.
- **D7** (agent, 2026-12-23): jeden konstruktor z parametrami opcjonalnymi na końcu — sprawdzone, że nie psuje żadnego wywołania z S2. Odrzucone: dwa konstruktory z mniejszą liczbą parametrów, bo `(token, null, null)` i `(token, null, tz)` przestają się kompilować (CS0121).
- **D8** (użytkownik, 2026-12-23): scenariusze S1–S2 zatwierdzone.
- **D9** (użytkownik, 2026-12-23): przebieg `relay-run` do review końcowego, commit na gałęzi roboczej po każdym kroku i po review, bez pusha; pauzy tylko przy pytaniach i blokadach.
- **D10** (użytkownik, 2026-12-23): R1-1 (nowe publiczne przeciążenie konstruktora daje CS0012 w projektach SDK-style na `net472`/`net48` bez referencji do `System.Net.Http`; [raport](review/review_r1.md)) — poprawić teraz: konstruktor z `HttpClient` staje się prywatny, a klienta podaje się przez publiczną metodę statyczną `PushbulletClient.Create(string accessToken, HttpClient httpClient, TimeZoneInfo timeZoneInfo = null, string encryptionPassword = null)`. Zastępuje D7; cel 3 jest spełniony przez `Create`. Obejmuje dostosowanie testów z `HttpClientTests.cs` i README. Odrzucone: pozostawienie konstruktora z opisem wymaganej referencji w README.
- **D11** (użytkownik, 2026-12-23): S2 obejmuje także `net472`, bez referencji do `System.Net.Http` w projekcie testowym — sam `net8.0` nie wykrył R1-1. Odrzucone: S2 tylko na `net8.0`.
- **D12** (użytkownik, 2026-12-23): R2-1 (przykład z `Create` w README nie kompiluje się w projekcie SDK-style na `net472` bez referencji do `System.Net.Http`; [raport](review/review_r2.md)) — poprawić teraz: jedno zdanie w README o tej referencji. Odrzucone: README bez zmian.

## Otwarte pytania

<!-- Po odpowiedzi: wpis w „Decyzje”, a na końcu pytania dopisek „→ D{n}”. Pytania nie usuwaj. -->
(brak)

## Weryfikacja

| Cel | Metoda (komenda, scenariusz S…, dane, warunki) | Wartość wyjściowa | Oczekiwana |
|---|---|---|---|
| 1 | build i testy z „Środowisko i pułapki” | 3 błędy buildu, testy nie startują | 0 błędów i ostrzeżeń, 0 porażek |
| 2 | `dotnet list PushbulletSharp.sln package --vulnerable --include-transitive`; `ls ExternalLibraries/BouncyCastle.dll PushbulletSharp/packages.config` | DLL w repo, Newtonsoft.Json 9.0.1 | brak podatnych pakietów; żaden z dwóch plików nie istnieje |
| 3 | `grep -n 'new HttpClient()' PushbulletSharp/PushbulletClient.cs`, test offline `PushFile` i S1 | 5 miejsc bez możliwości podmiany | każde użycie najpierw sięga po podany klient |
| 4 | testy offline w wyniku `dotnet test` | brak | przechodzą bez sieci |
| 5 | test offline 429 i S1 | „400 Bad Request…” | tekst `StatusCodeExceptions.TooManyRequests` |
| 6 | testy przez `artifacts/offline.sh` | 40 porażek bez sieci (prototyp) | 40 pominiętych, 0 porażek |

**M1 — zgodność API:** `bash docs/plans/modernizacja-dotnet/artifacts/api_check.sh`. Skrypt buduje kod z bazowego SHA z bieżącym plikiem projektu i porównuje go z bieżącą biblioteką. Działa od chwili, gdy `PushbulletSharp.csproj` jest projektem SDK-style. Oczekiwane: ostatnia linia `API: ZGODNE`, kod 0. Sprawdzone na prototypie, także z celowo usuniętą metodą (kod 1).

### Scenariusze

<!-- Zasady: kontrakt, „Scenariusze”. Wyniki są w review/scenarios_r{K}.md, nie tutaj. Nie ma czego uruchomić → zamiast bloków „(brak) — {powód}”.
Scenariusz użytkownika ma nagłówek: **S{n} · użytkownik (powód: {czego agent nie ma albo nie może})** — {zachowanie} -->
**S1 · agent** — program z własnym `HttpClient` wysyła notatkę, pobiera listę pushy i dostaje czytelne błędy
- Warunki: osobny projekt net8.0 poza repo, z referencją do zbudowanej `PushbulletSharp.dll` i pakietami z D2; lokalny serwer HTTP na wolnym porcie `127.0.0.1`; `HttpClient` z handlerem, który kieruje żądania na ten serwer; token `test-token`; build poza `offline.sh` (pobiera pakiety), a przez `artifacts/offline.sh` uruchomienie gotowego programu razem z serwerem
- Działania: 1. `PushNote` z `Title="zażółć"`, `Body="b"`, serwer odpowiada 200 i poprawnym pushem. 2. `GetPushes` z `Limit=2`, serwer odpowiada 200, dwoma pushami i `cursor="cur"`. 3. `PushNote`, serwer odpowiada 401. 4. `PushNote`, serwer odpowiada 429. 5. Ponownie działanie 1 na tym samym kliencie.
- Oczekiwane: serwer dostał `POST /v2/pushes` z `Authorization: Bearer test-token` i JSON-em z `"type":"note"` oraz tytułem „zażółć”, potem `GET /v2/pushes?limit=2`; wynik ma 2 pushe i `Cursor="cur"`; działania 3 i 4 rzucają `HttpRequestException` z komunikatem zaczynającym się od „401 Unauthorized” i „429 Too Many Requests”; działanie 5 się udaje, czyli podany klient nie został zamknięty
- Zmienione w kroku 3: klienta z własnym `HttpClient` tworzy się przez `PushbulletClient.Create("test-token", httpClient)`, nie konstruktorem (D10)

**S2 · agent** — kod użytkownika napisany pod dotychczasowe API kompiluje się bez zmian
- Warunki: po M1 biblioteki są w `/tmp/pb_api_check/base` (bazowy SHA) i `/tmp/pb_api_check/new` (bieżąca); kopia katalogu `artifacts/s2_consumer/` poza repo
- Działania: 1. `dotnet build <kopia> -p:LibDir=/tmp/pb_api_check/base`. 2. W świeżej kopii to samo z `/tmp/pb_api_check/new`.
- Oczekiwane: oba buildy kończą się z 0 błędów dla `net8.0` i dla `net472` (bez referencji do `System.Net.Http` w projekcie), bez zmian w `Program.cs`
- Zmienione po rundzie 1 (D11): doszedł `net472`; projekt `s2_consumer.csproj` rozszerza krok 3

## Środowisko i pułapki

- Build: `dotnet build PushbulletSharp.sln --nologo` · testy: `sh docs/plans/modernizacja-dotnet/artifacts/offline.sh dotnet test PushbulletSharp.sln --no-build --nologo` · linter: `brak`
- Aplikacja: brak — to biblioteka; konsola jest poza zakresem i nie buduje się w .NET SDK. S1 i S2 używają małych programów w katalogach z `mktemp -d`. Sprzątanie: zatrzymaj serwer z S1, usuń te katalogi i `/tmp/pb_api_check`.
- Stan wyjściowy: build pada (3 błędy), testy nie startują, szczegóły: [`artifacts/baseline.md`](artifacts/baseline.md). Od kroku 1 punktem odniesienia są tamtejsze „Wyniki po krokach”: 0 błędów i ostrzeżeń, 0 porażek
- Build i `api_check.sh` pobierają pakiety z nuget.org, więc działają poza `offline.sh`; w `offline.sh` uruchamiaj tylko rzeczy już zbudowane (`--no-build`).
- **Nigdy** nie ustawiaj `PUSHBULLET_TEST_API_KEY` i nie uruchamiaj testów poza `offline.sh`, dopóki krok 1 nie doda pomijania. Skrypt sam usuwa tę zmienną.
- `offline.sh` używa `unshare -rn` i podnosi `lo` przez `python3`. Bez `lo` testy wiszą 90 s na połączeniu z testhostem i padają.
- `dotnet test` wypisuje `VSTEST_ARTIFACTS_DIRECTORY environment variable was not found…` — niegroźne, tak było też w prototypie.
- `apicompat` zwraca kod 0 nawet przy różnicach i wymaga `DOTNET_ROLL_FORWARD=Major`; `api_check.sh` uwzględnia jedno i drugie.
- Lintera nie ma: do `relay-tests.sh` podawaj tylko build i testy (`brak` podane jako komenda daje kod 127).
- `dotnet list PushbulletSharp.sln package …` pada z MSB0001 („not a rooted path”); podawaj `"$PWD/PushbulletSharp.sln"`.
- `.gitignore` ignoruje `*.log`, więc artefakty zapisuj jako `*.txt`.
- Pliki `.cs` mają BOM UTF-8, a `PushbulletSharp.Tests/PushTests.cs` także końce linii CRLF — nie zmieniaj ich, żeby diff został mały.

## Zmiany tymczasowe

<!-- Kod dodany tylko na czas prac (diagnostyka, flagi, stuby): `ścieżka` → `Symbol`, krok, kiedy usunąć. Przed review końcowym lista pusta albo z uzasadnieniem. -->
(brak)

## Poza zakresem

- Migracja `PushbulletSharp.WebSocketConsole` — decyzja użytkownika (D5).
- Publikacja paczki na NuGecie, zmiana wersji i metadanych paczki — użytkownik o to nie prosił.
- Metody asynchroniczne i jeden współdzielony `HttpClient` domyślnie — zmieniłyby zachowanie obecnych użytkowników.
- Przywrócenie `PushList` i `PushAddress` — D6.
- `NullReferenceException` w `GetPushes`, gdy odpowiedź nie ma pola `pushes`, oraz martwy `catch (WebException)` w `RequestToken` — istniejące zachowanie, niezwiązane z celami.
- Śledzone pliki `.vs/` — bez związku z celami.

## Kolejność prac

Handoff `STEP{N}` pisze krok poprzedni przy zamykaniu, więc dalsze kroki mają tu tylko `Notatki:`. Wpisy `P{n}` i `R` to review, bez handoffu. Statusy: `[ ]` zaplanowany · `[~]` w toku · `[x]` wykonany · `[-]` anulowany.

1. [x] **Migracja projektów, pakiety z NuGeta i testy bez sieci.** Wykonany 2026-12-23, handoff: [`STEP1`](modernizacja-dotnet.STEP1.md).
   Zmiany: oba projekty SDK-style, pakiety z D2, `AesEngine`, konsola poza `.sln`, testy sieciowe pomijane bez klucza, README, usunięte `packages.config` i `BouncyCastle.dll`. Odchylenia: brak. Skorygowane wartości: brak. Decyzje: brak nowych. Artefakty: `artifacts/build_step1.txt`, `artifacts/test_step1.txt`, `artifacts/api_check_step1.txt`, `artifacts/vulnerable_step1.txt`
2. [x] **Własny HttpClient i testy offline.** Wykonany 2026-12-23, handoff: [`STEP2`](modernizacja-dotnet.STEP2.md).
   Zmiany: konstruktor z D7, podany klient we wszystkich 5 miejscach, 429 → `TooManyRequests`, 12 testów offline w `PushbulletSharp.Tests/HttpClientTests.cs`, przykład w README. Odchylenia: brak. Skorygowane wartości: brak. Decyzje: brak nowych. Artefakty: `artifacts/build_step2.txt`, `artifacts/test_step2.txt`, `artifacts/api_check_step2.txt`, `artifacts/s2_step2.txt`, `artifacts/grep_step2.txt`

3. [x] **Poprawki po review końcowym.** Wykonany 2026-12-23, handoff: [`STEP3`](modernizacja-dotnet.STEP3.md).
   Zakres: R1-1. Zmiany: `PushbulletClient.Create` zamiast publicznego konstruktora z `HttpClient` (konstruktor prywatny), dostosowane `HttpClientTests.cs` (asercje bez zmian) i README, `s2_consumer` także na `net472`. Odchylenia: brak. Skorygowane wartości: brak. Decyzje: brak nowych (D10, D11). Artefakty: `artifacts/build_step3.txt`, `artifacts/test_step3.txt`, `artifacts/api_check_step3.txt`, `artifacts/s2_step3.txt`, `artifacts/grep_step3.txt`

4. [x] **Uwaga o `System.Net.Http` w README.** Wykonany 2026-12-23, handoff: [`STEP4`](modernizacja-dotnet.STEP4.md).
   Zakres: R2-1. Zmiany: jedno zdanie w `README.md` o referencji `System.Net.Http` (D12). Odchylenia: brak. Skorygowane wartości: brak. Decyzje: brak nowych (D12). Artefakty: `artifacts/build_step4.txt`, `artifacts/test_step4.txt`, `artifacts/readme_step4.txt`

R. [x] **Review i podsumowanie.** Wykonany 2026-12-23.
   Runda 1: [raport](review/review_r1.md), [scenariusze](review/scenarios_r1.md), drzewo: 8af7a060fe3d4085536e0531fce5f97481802149, werdykt: WYMAGA POPRAWEK, decyzje: D10–D11
   Runda 2: [raport](review/review_r2.md), [scenariusze](review/scenarios_r2.md), drzewo: 112de515fe99ce27918e05707bd96170c729f2c1, werdykt: GOTOWE, decyzje: D12
   Runda 3: [raport](review/review_r3.md), [scenariusze](review/scenarios_r3.md), drzewo: 9ed56fd67283291f5b949c14cece5d43d27cec10, werdykt: GOTOWE, decyzje: brak

<!-- Wpis review pośredniego, w osobnym akapicie po kroku:

P{n}. [ ] **Review pośredni po kroku {N}.** Zakres: kroki {M}–{N}; cele: {numery}; scenariusze: {numery, tylko gdy opierają się na nich dalsze kroki}.

Kto pisze handoff kroku, przenosi do niego `Notatki:`, a w ich miejsce wstawia: Handoff: [`STEP{N}`]({slug}.STEP{N}.md)
Wpis w trakcie kroku: `[~]`, a po tytule „W toku {data}.”
Wpis po wykonaniu kroku:

{N}. [x] **{tytuł}.** Wykonany {data}, handoff: [`STEP{N}`]({slug}.STEP{N}.md).
   Zmiany: … Odchylenia: … Skorygowane wartości: … Decyzje: D… Artefakty: `artifacts/*_step{N}.*` -->

<!-- Sekcję „## Podsumowanie” dopisuje skill relay-review po zakończonym review. -->

## Podsumowanie

Zakończony 2026-12-23. Werdykt końcowy: GOTOWE ([runda 3](review/review_r3.md)).

### Zmiany

1. Krok 1: oba projekty SDK-style (`netstandard2.0`, `net8.0`), pakiety z NuGeta (D2), `AesEngine`, konsola poza `.sln` (D5), testy sieciowe pomijane bez `PUSHBULLET_TEST_API_KEY` (D3); usunięte `BouncyCastle.dll` i `packages.config`.
2. Krok 2: podany `HttpClient` używany we wszystkich 5 miejscach, 429 → `TooManyRequests` (D4), 12 testów offline w `HttpClientTests.cs`, przykład w README.
3. Krok 3: `PushbulletClient.Create` zamiast publicznego konstruktora z `HttpClient` (D10), S2 także na `net472` (D11).
4. Krok 4: zdanie w README o referencji do `System.Net.Http` na .NET Framework (D12).

### Cele

| # | Wynik | Przed | Po |
|---|---|---|---|
| 1 | osiągnięty | 3 błędy buildu, testy nie startują | 0 błędów i ostrzeżeń, 0 porażek |
| 2 | osiągnięty | Newtonsoft.Json 9.0.1, DLL w repo | pakiety z D2, brak podatnych, oba pliki usunięte |
| 3 | osiągnięty, przez `Create` (D10) | 5 miejsc bez możliwości podmiany klienta | każde używa podanego klienta |
| 4 | osiągnięty | brak testów offline klienta | notatka, lista pushy, 401 i 429 przechodzą bez sieci |
| 5 | osiągnięty | „400 Bad Request…” | „429 Too Many Requests…” |
| 6 | osiągnięty | 40 testów łączy się z API | 55 testów: 15 przechodzi, 40 pominiętych |

Publiczne API z bazowego SHA zostało zachowane (M1: `API: ZGODNE`).

### Scenariusze

S1 i S2: `działa`. Wykonane w rundzie 2; potem zmienił się tylko README, więc wyniki są ważne ([runda 3](review/scenarios_r3.md)).

### Odchylenia i znaleziska

- R1-1 (blokujące, [runda 1](review/review_r1.md)): publiczny konstruktor z D7 psuł kompilację na `net472` i `net48` — naprawione w kroku 3.
- R2-1 (drobne, [runda 2](review/review_r2.md)): brak informacji o referencji w README — naprawione w kroku 4.
- Zaakceptowanych i odłożonych znalezisk brak.
- Niezweryfikowane: 40 testów sieciowych na prawdziwym API, bo plan zabrania połączeń z nim.

### Poza zakresem i propozycje dalszych prac

- Bez zmian zostały rzeczy z „Poza zakresem”, m.in. konsola (nie zbuduje się z nową biblioteką, D5) i `NullReferenceException` w `GetPushes`, gdy odpowiedź nie ma pola `pushes`.
- Przed wydaniem paczki: uruchomić 40 testów sieciowych z własnym kluczem (wysyłają prawdziwe pushe na konto) i ustalić nową wersję.
- Do konwencji repozytorium warto przenieść: publiczne przeciążenia z typem z `System.Net.Http` psują kompilację na .NET Framework, a zgodność trzeba sprawdzać także na `net472`.

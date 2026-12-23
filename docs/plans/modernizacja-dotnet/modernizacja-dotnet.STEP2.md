# Handoff: krok 2 — Własny HttpClient i testy offline

Handoff: gotowy
Plan: [`modernizacja-dotnet.md`](modernizacja-dotnet.md) — przeczytaj: Cele, Co musi zostać zachowane, Decyzje, Otwarte pytania, Weryfikacja, Środowisko i pułapki, Zmiany tymczasowe, Kolejność prac, Poza zakresem. Dodatkowo: Jak to działa teraz, Problemy, Proponowane zmiany.
Poprzednie kroki (tylko w razie potrzeby): [`STEP1`](modernizacja-dotnet.STEP1.md)
Artefakty: [`artifacts/`](artifacts/) — wyjściowe bez sufiksu, po kroku K `*_stepK.*`
Skille do załadowania: brak

## Stan repozytorium

- Gałąź: `relay/modernizacja-dotnet` · HEAD: `1320089` · zapisano: 2026-12-23
- Zmienione od HEAD: `ExternalLibraries/BouncyCastle.dll`, `PushbulletSharp.Tests/EncryptionTestBase.cs`, `PushbulletSharp.Tests/EncryptionUtilityTests.cs`, `PushbulletSharp.Tests/PushbulletSharp.Tests.csproj`, `PushbulletSharp.Tests/TestBase.cs`, `PushbulletSharp.sln`, `PushbulletSharp/Encryption/EncryptionUtility.cs`, `PushbulletSharp/PushbulletSharp.csproj`, `PushbulletSharp/packages.config`, `README.md`

## Cel

Cele 3, 4 i 5 planu są spełnione: `PushbulletClient` ma konstruktor z D7 i używa podanego `HttpClient` we wszystkich 5 miejscach, 429 daje `StatusCodeExceptions.TooManyRequests` (D4), a nowe testy offline przechodzą bez sieci.
Istniejące testy i ich asercje zostają bez zmian; dochodzi tylko nowy plik testów.

## Poza zakresem tego kroku

- Metody asynchroniczne i współdzielony domyślny `HttpClient` — nigdy w tym planie.
- Pliki projektów, pakiety i pomijanie testów sieciowych — zrobione w kroku 1.
- Pliki w `PushbulletSharp.WebSocketConsole/` — nigdy (D5).

## Stan po kroku 1

Oba projekty są SDK-style (`netstandard2.0` i `net8.0`), pakiety z D2, `EncryptionUtility` używa `AesEngine`, konsola jest poza `.sln`. `TestBase.TestInit` i `EncryptionTestBase.TestInit` wołają `Assert.Inconclusive` bez `PUSHBULLET_TEST_API_KEY`; `EncryptionUtilityTests` nie dziedziczy po `TestBase`. `README.md` opisuje `dotnet build` / `dotnet test`.
Wyniki: build 0 błędów i ostrzeżeń, testy 43 (3 przechodzą, 40 pominiętych), M1 `API: ZGODNE`. Odchyleń od planu brak. `PushbulletClient.cs` nie był zmieniany.

## Pliki i symbole

Wszystko w `PushbulletSharp/PushbulletClient.cs` → `PushbulletClient`, jeśli nie podano inaczej.

- Konstruktory (ok. l. 29 i 45); nowy konstruktor z D7 — do utworzenia. Pole `private readonly HttpClient _httpClient` — do utworzenia.
- `GetRequest` (ok. l. 1172), `PostRequest` (ok. l. 1204), `PostFormUrlEncodedContentRequest` (ok. l. 1238), `DeleteRequest` (ok. l. 1269): `HttpClient client = new HttpClient();` → `HttpClient client = _httpClient ?? new HttpClient();`.
- `PushFileToAmazonAWS` (ok. l. 1492): `using (var httpClient = new HttpClient())` — podanego klienta nie wolno zamknąć, domyślnego nadal tak.
- `SetEncryptionKey` (ok. l. 1564) wysyła żądanie (`CurrentUsersInformation`), więc konstruktor ustawia `_httpClient` **przed** jej wywołaniem.
- Parametry konstruktora: `httpClient == null` → `ArgumentNullException("httpClient")`. `encryptionPassword`: `null` znaczy brak szyfrowania, pusty lub z samych spacji → `ArgumentNullException`, jak w starym konstruktorze.
- `HandleOtherStatusCodes` → `case 429` (ok. l. 1304): `StatusCodeExceptions.BadRequest` → `StatusCodeExceptions.TooManyRequests` (stała w `PushbulletSharp/Constants/PushbulletConstants.cs`, ok. l. 14).
- Dokumentacja XML konstruktora i `README.md`: klienta zamyka wywołujący; `DefaultRequestHeaders` podanego klienta trafią także na adres S3, więc nie należy tam wpisywać tokenu. README dostaje przykład po angielsku.
- Testy offline w nowym pliku w `PushbulletSharp.Tests/` (do utworzenia), bez dziedziczenia po `TestBase`, z zastępczym `HttpMessageHandler`: notatka, lista pushy, 401, 429, `PushFile`, konstruktor z hasłem, `null` jako klient, podany klient działa po wywołaniu, błąd transportu.
- `PushFile` (ok. l. 757): 2 żądania do API (upload-request i push) i 1 na `upload_url`, wszystkie przez podany klient. Odpowiedź upload-request musi mieć `file_url`, `upload_url` (adres bezwzględny), `file_type` i `data` z `awsaccesskeyid`, `acl`, `key`, `signature`, `policy` (`PushbulletSharp/Models/Responses/FileUploadResponse.cs`). Odpowiedź z S3 musi mieć pustą treść, inaczej kod rzuca wyjątek.
- Zmierzone w prototypie z zastępczym `HttpMessageHandler`: `PushNote` → `POST https://api.pushbullet.com/v2/pushes`, `application/json; charset=utf-8`, puste pola wysyłane jako `null`; `GetPushes` z `Limit=2, Active=true, ModifiedDate=2015-03-14 UTC` → `?modified_after=1426291200&active=true&limit=2`; `created: 1399253701.9746` → `2014-05-05T01:35:01.9746Z`; 401 → tekst `Unauthorized`; błąd transportu → `AggregateException`; `iden` „up0snaKOsn” i hasło „hunter2” → klucz `1sW28zp7CWv5TtGjlQpDHHG4Cbr9v36fG5o4f74LsKg=`.
- MSTest 4.5.3 nie ma `Assert.ThrowsException`; do wyjątków służy `Assert.ThrowsExactly<T>` / `Assert.Throws<T>`.
- `PushbulletClient.cs` i pozostałe pliki `.cs` mają BOM UTF-8 — zachowaj go.

## Warunki konieczne

- Publiczne API z bazowego SHA bez zmian (dochodzi tylko konstruktor) — M1.
- Kod użytkowników kompiluje się bez zmian, także z literałem `null` — kompilacja z S2.
- W 4 metodach żądań: kody inne niż 200 → `HttpRequestException` bez opakowania, błąd transportu → `AggregateException` — testy offline i przegląd diffu.
- `PushFileToAmazonAWS` nadal nie sprawdza kodu HTTP; niepusta treść → `Exception` — test `PushFile` i przegląd diffu.
- Komunikaty błędów innych niż 429 bez zmian — test 401, przegląd diffu.
- Bez podanego klienta: nowy `HttpClient` na żądanie, jak dotąd — przegląd diffu.
- Żadne połączenie z API — testy tylko przez `artifacts/offline.sh`.

## Kroki

1. Stan wyjściowy to „Po kroku 1” w `artifacts/baseline.md`; nie mierz go ponownie.
2. Dodaj pole i konstruktor, podłącz klienta w 5 miejscach, popraw 429.
3. Dodaj testy offline i przykład w README.
4. Build i testy — „Uruchomienie testów” z kontraktu (lintera nie ma).
5. Weryfikacja (niżej). M1 i S2 pobierają pakiety, więc działają poza `offline.sh`; S2 tylko kompiluje.

## Weryfikacja

- [x] Build: 0 błędów, 0 ostrzeżeń.
- [x] Testy przez `offline.sh`: 0 porażek, 40 pominiętych, 3 testy szyfrowania i nowe testy offline przechodzą.
- [x] `grep -n 'new HttpClient()' PushbulletSharp/PushbulletClient.cs`: każde użycie najpierw sięga po podany klient.
- [x] M1: `API: ZGODNE`, kod 0.
- [x] S2: po M1 `dotnet build` kopii `artifacts/s2_consumer/` (poza repo) z `-p:LibDir=/tmp/pb_api_check/base` i w świeżej kopii z `/tmp/pb_api_check/new` — 0 błędów; potem usuń kopie i `/tmp/pb_api_check`.
- [x] Artefakty `*_step2.txt` w `artifacts/`.

## Definicja ukończenia

- Build przechodzi, brak nowych porażek testów, błędów i ostrzeżeń względem stanu wyjściowego, poza przyjętymi w „Decyzje”.
- Weryfikacja odhaczona; wyniki, także porażki, i `Pliki kroku:` zapisane w „Przebieg”.
- Plan zaktualizowany: Decyzje, Środowisko i pułapki, Zmiany tymczasowe, Otwarte pytania (także nowe), wpisy i `Notatki:` kolejnych kroków; po odchyleniu „Proponowane zmiany”.
- Handoff następnego kroku realizacyjnego napisany i `gotowy`; „Kontrola spójności” bez błędów. Po tym kroku nie ma następnego kroku realizacyjnego, więc handoffu nie ma.
- Jako ostatni zapis: krok `[x]` z notą, a po ostatnim kroku realizacyjnym także `Status planu: gotowy do review`.

## Przebieg

<!-- Wypełnia sesja tego kroku na bieżąco, po każdej istotnej zmianie:
- {data} — {co, gdzie (`ścieżka` → `Symbol`)}; {odchylenie | problem + obejście | wynik weryfikacji}
Przy zamykaniu kroku:
- {data} — Pliki kroku: `a`, `b`
- {data} — Pliki spoza kroku: `c` (skąd się wzięły) -->

- 2026-12-23 — `PushbulletSharp/PushbulletClient.cs` → `PushbulletClient`: konstruktor z D7, pole `_httpClient`, podany klient w `GetRequest`, `PostRequest`, `PostFormUrlEncodedContentRequest`, `DeleteRequest` i `PushFileToAmazonAWS` (tam zamykany jest tylko klient utworzony przez bibliotekę); `HandleOtherStatusCodes` → `case 429` daje `TooManyRequests`. Bez odchyleń.
- 2026-12-23 — nowy `PushbulletSharp.Tests/HttpClientTests.cs` (12 testów: notatka, lista pushy, DELETE, OAuth, `PushFile` i niepusta odpowiedź S3, 401, 429, błąd transportu, hasło, puste hasło, `null` jako klient); przykład w `README.md`.
- 2026-12-23 — weryfikacja: build 0 błędów i 0 ostrzeżeń (`artifacts/build_step2.txt`); testy przez `offline.sh`: 55 razem, 15 przechodzi, 40 pominiętych, 0 porażek (`artifacts/test_step2.txt`); M1 `API: ZGODNE`, kod 0 (`artifacts/api_check_step2.txt`); S2: oba buildy 0 błędów i 0 ostrzeżeń, kopie i `/tmp/pb_api_check` usunięte (`artifacts/s2_step2.txt`); `grep`: 5 miejsc, każde najpierw sięga po podany klient (`artifacts/grep_step2.txt`). S1 należy do review.
- 2026-12-23 — Pliki kroku: `PushbulletSharp.Tests/HttpClientTests.cs`, `PushbulletSharp/PushbulletClient.cs`, `README.md`

---
<!-- relay-footer v2 — kopiuj 1:1, nie edytuj -->
> **Jak realizować ten plik:** skill `relay-step`. Gdyby był niedostępny: realizuj tylko
> zakres kroku; odchylenia zapisuj w „Przebieg”; zmiana zachowania, kontraktu albo istniejących
> testów — najpierw decyzja użytkownika; weryfikuj uruchomieniem, nie deklaracją. Na koniec
> zaktualizuj plan i uzupełnij handoff kolejnego kroku (z tą stopką), a jako ostatni zapis
> oznacz krok `[x]`; po ostatnim kroku ustaw też `Status planu: gotowy do review`.

# Handoff: krok 3 — Poprawki po review końcowym

Handoff: gotowy
Plan: [`modernizacja-dotnet.md`](modernizacja-dotnet.md) — przeczytaj: Cele, Co musi zostać zachowane, Decyzje, Otwarte pytania, Weryfikacja, Środowisko i pułapki, Zmiany tymczasowe, Kolejność prac, Poza zakresem. Dodatkowo: Proponowane zmiany.
Poprzednie kroki (tylko w razie potrzeby): [`STEP1`](modernizacja-dotnet.STEP1.md), [`STEP2`](modernizacja-dotnet.STEP2.md); raport: [`review_r1.md`](review/review_r1.md)
Artefakty: [`artifacts/`](artifacts/) — wyjściowe bez sufiksu, po kroku K `*_stepK.*`
Skille do załadowania: brak

## Stan repozytorium

- Gałąź: `relay/modernizacja-dotnet` · HEAD: `8b6d480` · zapisano: 2026-12-23
- Zmienione od HEAD: brak

## Cel

Znalezisko R1-1 znika: kod użytkownika z S2 kompiluje się z bieżącą biblioteką także na `net472` bez referencji do `System.Net.Http`, a własnego `HttpClient` podaje się przez `PushbulletClient.Create` (D10).
Zachowanie klienta poza sposobem jego tworzenia się nie zmienia.

## Poza zakresem tego kroku

- Zmiana sygnatur dwóch konstruktorów z bazowego SHA — nigdy (D6).
- Pliki projektów biblioteki i testów, pakiety — zrobione w kroku 1.
- Pliki w `PushbulletSharp.WebSocketConsole/` — nigdy (D5).
- Pełne wykonanie S1 — należy do review.

## Stan po kroku 2

`PushbulletClient` ma publiczny konstruktor z D7 i używa podanego `HttpClient` w 5 miejscach, 429 daje `TooManyRequests`, `PushbulletSharp.Tests/HttpClientTests.cs` ma 12 testów offline, README ma przykład. Build: 0 błędów i ostrzeżeń; testy: 55, 15 przechodzi, 40 pominiętych. Runda 1 review: cele spełnione, blokujące R1-1 ([raport](review/review_r1.md)); decyzje D10 i D11.

## Pliki i symbole

- `PushbulletSharp/PushbulletClient.cs` → publiczny konstruktor `PushbulletClient(string, HttpClient, TimeZoneInfo, string)` (ok. l. 69): ma być prywatny. Pole `_httpClient` (ok. l. 96) i 5 miejsc użycia bez zmian.
- `PushbulletSharp/PushbulletClient.cs` → `Create` — do utworzenia; sygnatura w D10. Walidacja jak dotąd: `httpClient == null` → `ArgumentNullException("httpClient")`, `encryptionPassword`: `null` znaczy brak szyfrowania, pusty lub z samych spacji → `ArgumentNullException`. Dokumentacja XML konstruktora (klienta zamyka wywołujący, `DefaultRequestHeaders` trafiają też na S3) przechodzi do `Create`.
- `PushbulletSharp.Tests/HttpClientTests.cs` → `TestInit` (ok. l. 37), `EncryptionPasswordCreatesKeyThroughSuppliedClient` (ok. l. 179), `BlankEncryptionPasswordThrows` (ok. l. 190), `NullHttpClientThrows` (ok. l. 201): 4 wywołania konstruktora → `PushbulletClient.Create`. Asercje bez zmian (zgoda w D10 dotyczy tylko sposobu tworzenia klienta).
- `README.md` → „Using your own HttpClient”: 2 wywołania w przykładzie → `PushbulletClient.Create`.
- `docs/plans/modernizacja-dotnet/artifacts/s2_consumer/s2_consumer.csproj`: `TargetFramework` → `TargetFrameworks` `net8.0;net472`, dla `net472` pakiet `Microsoft.NETFramework.ReferenceAssemblies` (`PrivateAssets="all"`), żeby build działał na Linuksie. **Bez** referencji do `System.Net.Http`, bo jej brak jest sednem R1-1. `Program.cs` bez zmian.
- `PushbulletClient.cs` i `HttpClientTests.cs`: zachowaj obecne kodowanie (BOM) i końce linii.

## Warunki konieczne

- Publiczne API z bazowego SHA bez zmian — M1.
- Kod użytkowników kompiluje się bez zmian, także z literałem `null` — S2 na `net8.0` i `net472`.
- Typy wyjątków, obsługa S3, komunikaty i zachowanie bez podanego klienta — testy offline, przegląd diffu (metody żądań bez zmian).
- Żadne połączenie z API — testy tylko przez `artifacts/offline.sh`.

## Kroki

1. Rozszerz `s2_consumer.csproj` i **przed** zmianą biblioteki zmierz stan wyjściowy: M1, potem kopie `s2_consumer/` poza repo z `-p:LibDir=/tmp/pb_api_check/base` i `/tmp/pb_api_check/new`. Oczekiwane na `net472`: baza 0 błędów, bieżąca CS0012. Inny wynik zapisz w „Przebieg”.
2. Dodaj `Create`, ustaw konstruktor jako prywatny, dostosuj testy i README.
3. Build i testy — „Uruchomienie testów” z kontraktu (lintera nie ma).
4. Weryfikacja (niżej).

## Weryfikacja

- [x] R1-1: po zmianie M1 i S2 w świeżych kopiach — `base` i `new` po 0 błędów na `net8.0` i `net472`; potem usuń kopie i `/tmp/pb_api_check`.
- [x] M1: `API: ZGODNE`, kod 0.
- [x] Build: 0 błędów, 0 ostrzeżeń; testy przez `offline.sh`: 55 razem, 15 przechodzi, 40 pominiętych, 0 porażek.
- [x] `grep -rn 'new PushbulletClient(' README.md PushbulletSharp.Tests/HttpClientTests.cs`: brak wywołań z `HttpClient`.
- [x] Artefakty `*_step3.txt` w `artifacts/`, w tym wynik S2 przed zmianą i po niej.

## Definicja ukończenia

- Build przechodzi, brak nowych porażek testów, błędów i ostrzeżeń względem stanu wyjściowego, poza przyjętymi w „Decyzje”.
- Weryfikacja odhaczona; wyniki, także porażki, i `Pliki kroku:` zapisane w „Przebieg”.
- Plan zaktualizowany: Decyzje, Środowisko i pułapki, Zmiany tymczasowe, Otwarte pytania (także nowe); po odchyleniu „Proponowane zmiany”.
- Po tym kroku nie ma następnego kroku realizacyjnego, więc handoffu nie ma; „Kontrola spójności” bez błędów.
- Jako ostatni zapis: krok `[x]` z notą i `Status planu: gotowy do review`.

## Przebieg

<!-- Wypełnia sesja tego kroku na bieżąco, po każdej istotnej zmianie:
- {data} — {co, gdzie (`ścieżka` → `Symbol`)}; {odchylenie | problem + obejście | wynik weryfikacji}
Przy zamykaniu kroku:
- {data} — Pliki kroku: `a`, `b`
- {data} — Pliki spoza kroku: `c` (skąd się wzięły) -->

- 2026-12-23 — `s2_consumer.csproj` rozszerzony o `net472`; przed zmianą biblioteki: M1 `API: ZGODNE`, S2 `base` 0 błędów, `new` 11 × CS0012 na `net472` (tak jak oczekiwano; `artifacts/s2_step3.txt`).
- 2026-12-23 — `PushbulletClient.cs`: dodany `Create`, konstruktor z `HttpClient` prywatny (dokumentacja XML przeniesiona do `Create`, walidacja została w konstruktorze); 4 wywołania w `HttpClientTests.cs` i 2 w `README.md` → `PushbulletClient.Create`; asercje bez zmian.
- 2026-12-23 — Weryfikacja: build 0 błędów i ostrzeżeń (`artifacts/build_step3.txt`); testy przez `offline.sh` 55 razem, 15 przechodzi, 40 pominiętych, 0 porażek (`artifacts/test_step3.txt`); M1 `API: ZGODNE`, kod 0 (`artifacts/api_check_step3.txt`); S2 po zmianie w świeżych kopiach: `base` i `new` po 0 błędów i ostrzeżeń na `net8.0` i `net472` (`artifacts/s2_step3.txt`); `grep` bez wywołań konstruktora z `HttpClient` (`artifacts/grep_step3.txt`). Kopie i `/tmp/pb_api_check` usunięte. Odchylenia: brak.
- 2026-12-23 — Pliki kroku: `PushbulletSharp.Tests/HttpClientTests.cs`, `PushbulletSharp/PushbulletClient.cs`, `README.md` (w katalogu planu dodatkowo `artifacts/s2_consumer/s2_consumer.csproj`)
- 2026-12-23 — Pliki spoza kroku: `docs/plans/modernizacja-dotnet/artifacts/run.md` (wpis prowadzącego przebieg)

---
<!-- relay-footer v2 — kopiuj 1:1, nie edytuj -->
> **Jak realizować ten plik:** skill `relay-step`. Gdyby był niedostępny: realizuj tylko
> zakres kroku; odchylenia zapisuj w „Przebieg”; zmiana zachowania, kontraktu albo istniejących
> testów — najpierw decyzja użytkownika; weryfikuj uruchomieniem, nie deklaracją. Na koniec
> zaktualizuj plan i uzupełnij handoff kolejnego kroku (z tą stopką), a jako ostatni zapis
> oznacz krok `[x]`; po ostatnim kroku ustaw też `Status planu: gotowy do review`.

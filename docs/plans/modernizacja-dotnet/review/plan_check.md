# Kontrola planu: modernizacja-dotnet

Werdykt: GOTOWY DO STARTU

| ID | Waga | Miejsce | Brak lub błąd | Propozycja |
|---|---|---|---|---|
| K1 | drobne | `modernizacja-dotnet.md`, „Weryfikacja”, cel 2; `modernizacja-dotnet.STEP1.md`, „Weryfikacja” | Dwa różne kryteria dla `git ls-files ExternalLibraries PushbulletSharp/packages.config`: plan wymaga pustej listy, a handoff tylko tego, by wypisane pliki nie istniały na dysku. Po samym usunięciu z dysku (bez `git rm` lub commita) pierwsze nie jest spełnione, drugie tak. Pliki nie mówią też, czy i kiedy krok commituje. | Kazać użyć `git rm` i w obu miejscach wymagać pustej listy albo zapisać w planie, że pusta lista obowiązuje dopiero po commicie. Dopisać, kto commituje. |
| K2 | drobne | `modernizacja-dotnet.md`, „Co musi zostać zachowane”, wiersz „Typy wyjątków” | Reguła „kody inne niż 200 → `HttpRequestException`” nie dotyczy wysyłki na S3. `PushbulletSharp/PushbulletClient.cs` → `PushFileToAmazonAWS` nie sprawdza kodu: niepusta treść odpowiedzi daje `Exception`, a pusta przechodzi przy każdym kodzie. Krok 2 zmienia tę metodę, więc wykonawca może „naprawić” istniejące zachowanie. | Ograniczyć wiersz do 4 metod żądań do API i dopisać, że obsługa odpowiedzi S3 zostaje bez zmian. |
| K3 | drobne | `modernizacja-dotnet.STEP1.md`, „Kroki” p. 5, „Definicja ukończenia”, „Stan repozytorium” | „Uruchomienie testów” z kontraktu i „Kontrola spójności” odsyłają do dokumentu bez ścieżki (same komendy są w planie, więc startu to nie blokuje). „Zmienione od HEAD: brak” pomija nieśledzony katalog `docs/`, który pokaże `git status`. | Odesłać do „Środowisko i pułapki”, podać źródło „Kontroli spójności” i dopisać nieśledzone `docs/`. |
| K4 | drobne | `modernizacja-dotnet.md`, „Scenariusze”, S1; „Środowisko i pułapki”, `Aplikacja:` | Brak sprzątania po S1 i S2 (projekty poza repo, lokalny serwer, `/tmp/pb_api_check`). „Całość przez `artifacts/offline.sh`” w S1 kłóci się z uwagą, że build pobiera pakiety i działa poza tym skryptem. | Dopisać w S1: build poza `offline.sh`, w nim tylko uruchomienie gotowego programu; w `Aplikacja:` dodać, co usunąć i zatrzymać. |

Poprawione: K1, K2, K3, K4

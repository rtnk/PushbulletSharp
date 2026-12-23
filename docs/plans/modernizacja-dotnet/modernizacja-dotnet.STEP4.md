# Handoff: krok 4 — Uwaga o `System.Net.Http` w README

Handoff: gotowy
Plan: [`modernizacja-dotnet.md`](modernizacja-dotnet.md) — przeczytaj: Cele, Co musi zostać zachowane, Decyzje, Otwarte pytania, Weryfikacja, Środowisko i pułapki, Zmiany tymczasowe, Kolejność prac, Poza zakresem. Dodatkowo: nic.
Poprzednie kroki (tylko w razie potrzeby): [`STEP3`](modernizacja-dotnet.STEP3.md); raport: [`review_r2.md`](review/review_r2.md)
Artefakty: [`artifacts/`](artifacts/) — wyjściowe bez sufiksu, po kroku K `*_stepK.*`
Skille do załadowania: brak

## Stan repozytorium

- Gałąź: `relay/modernizacja-dotnet` · HEAD: `528c57d` · zapisano: 2026-12-23
- Zmienione od HEAD: brak

## Cel

Znalezisko R2-1 znika: README mówi, że projekt .NET Framework, który podaje własny `HttpClient`, potrzebuje referencji `<Reference Include="System.Net.Http" />` (D12).
Zmienia się tylko `README.md`; bez zmian w kodzie i testach.

## Poza zakresem tego kroku

- Kod biblioteki, testy i pliki projektów — zakończone w krokach 1–3.
- Inne zmiany w README — nie dotyczą R2-1.

## Stan po kroku 3

`PushbulletClient.Create` zastąpił publiczny konstruktor z `HttpClient` (D10), testy i README używają `Create`, S2 obejmuje `net472`. Build: 0 błędów i ostrzeżeń; testy: 55, 15 przechodzi, 40 pominiętych. Runda 2 review: `GOTOWE`, jedno drobne R2-1 ([raport](review/review_r2.md)).

## Pliki i symbole

- `README.md` → sekcja „Using your own HttpClient”: po przykładzie kodu dodać jedno zdanie po angielsku. Referencja jest potrzebna w projektach SDK-style na .NET Framework (sprawdzone na `net472`), które same używają `HttpClient`; dotychczasowe wywołania konstruktorów jej nie potrzebują.
- Bez referencji przykład daje na `net472` błędy `CS1069` i `CS0012`, z nią 0 błędów (raport rundy 2).
- Zachowaj obecne kodowanie i końce linii `README.md`.

## Warunki konieczne

- Kod, testy i publiczne API bez zmian — zestaw plików od HEAD to tylko `README.md`.
- Żadne połączenie z API — testy tylko przez `artifacts/offline.sh`.

## Kroki

1. Dodaj zdanie w `README.md`.
2. Build i testy — „Uruchomienie testów” z kontraktu (lintera nie ma).
3. Weryfikacja (niżej).

## Weryfikacja

- [x] R2-1: przykład z README w projekcie SDK-style na `net472` poza repo (pakiet `Microsoft.NETFramework.ReferenceAssemblies`) kompiluje się z referencją podaną w README — 0 błędów; tylko kompilacja, bez uruchamiania.
- [x] `git diff --stat` poza katalogiem planu: tylko `README.md`.
- [x] Build: 0 błędów, 0 ostrzeżeń; testy: 55 razem, 15 przechodzi, 40 pominiętych, 0 porażek.
- [x] Artefakt `artifacts/readme_step4.txt` z wynikiem kompilacji przykładu.

## Definicja ukończenia

- Build przechodzi, brak nowych porażek testów, błędów i ostrzeżeń względem stanu wyjściowego, poza przyjętymi w „Decyzje”.
- Weryfikacja odhaczona; wyniki, także porażki, i `Pliki kroku:` zapisane w „Przebieg”.
- Plan zaktualizowany: Decyzje, Środowisko i pułapki, Zmiany tymczasowe, Otwarte pytania (także nowe).
- Po tym kroku nie ma następnego kroku realizacyjnego, więc handoffu nie ma; „Kontrola spójności” bez błędów.
- Jako ostatni zapis: krok `[x]` z notą i `Status planu: gotowy do review`.

## Przebieg

<!-- Wypełnia sesja tego kroku na bieżąco, po każdej istotnej zmianie:
- {data} — {co, gdzie (`ścieżka` → `Symbol`)}; {odchylenie | problem + obejście | wynik weryfikacji}
Przy zamykaniu kroku:
- {data} — Pliki kroku: `a`, `b`
- {data} — Pliki spoza kroku: `c` (skąd się wzięły) -->

- 2026-12-23 — `README.md` → „Using your own HttpClient”: po przykładzie kodu dodane jedno zdanie o `<Reference Include="System.Net.Http" />` (D12). Odchylenia: brak.
- 2026-12-23 — Build: 0 błędów, 0 ostrzeżeń (`artifacts/build_step4.txt`); testy przez `offline.sh`: 55 razem, 15 przechodzi, 40 pominiętych, 0 porażek (`artifacts/test_step4.txt`). Lintera nie ma.
- 2026-12-23 — R2-1: przykład wycięty z README, `net472` poza repo: z referencją 0 błędów i ostrzeżeń; bez niej (kontrola) 1 × `CS1069` i 2 × `CS0012` (`artifacts/readme_step4.txt`). Katalog tymczasowy tej kompilacji usunięty.
- 2026-12-23 — `git diff --stat` poza katalogiem planu: tylko `README.md`, 2 dodane linie.
- 2026-12-23 — Pliki kroku: `README.md`

---
<!-- relay-footer v2 — kopiuj 1:1, nie edytuj -->
> **Jak realizować ten plik:** skill `relay-step`. Gdyby był niedostępny: realizuj tylko
> zakres kroku; odchylenia zapisuj w „Przebieg”; zmiana zachowania, kontraktu albo istniejących
> testów — najpierw decyzja użytkownika; weryfikuj uruchomieniem, nie deklaracją. Na koniec
> zaktualizuj plan i uzupełnij handoff kolejnego kroku (z tą stopką), a jako ostatni zapis
> oznacz krok `[x]`; po ostatnim kroku ustaw też `Status planu: gotowy do review`.

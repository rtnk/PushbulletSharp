# Handoff: krok 2 — Poprawka README po review

Handoff: gotowy
Plan: [`dotnet-11.md`](dotnet-11.md) — przeczytaj: Cele, Co musi zostać zachowane, Decyzje, Otwarte pytania, Weryfikacja, Środowisko i pułapki, Zmiany tymczasowe, Kolejność prac, Poza zakresem. Dodatkowo: nic.
Poprzednie kroki (tylko w razie potrzeby): [`STEP1`](dotnet-11.STEP1.md)
Artefakty: [`artifacts/`](artifacts/) — wyjściowe bez sufiksu, po kroku K `*_stepK.*`
Skille do załadowania: brak

## Stan repozytorium

- Gałąź: `relay/modernizacja-dotnet` · HEAD: `f2a35b0` · zapisano: 2026-12-23
- Zmienione od HEAD: `PushbulletSharp.Tests/PushbulletSharp.Tests.csproj`, `PushbulletSharp/PushbulletSharp.csproj`, `README.md`

## Cel

README nie sugeruje, że testy działają z samym nowszym SDK (R1-1, D6). Zmienia się tylko to jedno zdanie.

## Poza zakresem tego kroku

- Wszystko poza zdaniem o SDK w `README.md`.

## Stan po kroku 1

Biblioteka celuje w `netstandard2.0;net11.0`, testy w `net11.0`; szczegóły w „Przebieg” [`STEP1`](dotnet-11.STEP1.md) i w [raporcie](review/review_r1.md).

## Pliki i symbole

- `README.md` → zdanie „Build and test it with the .NET 11 SDK” (ok. l. 8).

## Warunki konieczne

- Pliki projektów i `.cs` bez zmian w tym kroku — `git diff`.

## Kroki

1. Usunąć „or later” po „.NET 11 SDK”.
2. Build i testy — „Uruchomienie testów” z kontraktu.

## Weryfikacja

- [x] R1-1: `grep -c 'SDK or later' README.md` daje 0.
- [x] Build i testy bez zmian względem stanu wyjściowego.

## Definicja ukończenia

- Build przechodzi, brak nowych porażek testów, błędów i ostrzeżeń względem stanu wyjściowego, poza przyjętymi w „Decyzje”.
- Weryfikacja odhaczona; wyniki, także porażki, i `Pliki kroku:` zapisane w „Przebieg”.
- Plan zaktualizowany: Decyzje, Środowisko i pułapki, Zmiany tymczasowe, Otwarte pytania (także nowe), wpisy i `Notatki:` kolejnych kroków; po odchyleniu „Proponowane zmiany”.
- Handoff następnego kroku realizacyjnego napisany i `gotowy`; „Kontrola spójności” bez błędów.
- Jako ostatni zapis: krok `[x]` z notą, a po ostatnim kroku realizacyjnym także `Status planu: gotowy do review`.

## Przebieg

- 2026-12-23 — `README.md`: usunięte „or later” po „.NET 11 SDK”; `grep -c 'SDK or later' README.md` → 0. Odchylenia: brak.
- 2026-12-23 — build 0 błędów i ostrzeżeń; testy 15 przechodzi, 40 pominiętych, 0 porażek.
- 2026-12-23 — Pliki kroku: `README.md`

---
<!-- relay-footer v2 — kopiuj 1:1, nie edytuj -->
> **Jak realizować ten plik:** skill `relay-step`. Gdyby był niedostępny: realizuj tylko
> zakres kroku; odchylenia zapisuj w „Przebieg”; zmiana zachowania, kontraktu albo istniejących
> testów — najpierw decyzja użytkownika; weryfikuj uruchomieniem, nie deklaracją. Na koniec
> zaktualizuj plan i uzupełnij handoff kolejnego kroku (z tą stopką), a jako ostatni zapis
> oznacz krok `[x]`; po ostatnim kroku ustaw też `Status planu: gotowy do review`.

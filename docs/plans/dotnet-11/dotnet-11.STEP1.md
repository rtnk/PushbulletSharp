# Handoff: krok 1 — Cele .NET 11, potwierdzenie pakietów i README

Handoff: gotowy
Plan: [`dotnet-11.md`](dotnet-11.md) — przeczytaj: Cele, Co musi zostać zachowane, Decyzje, Otwarte pytania, Weryfikacja, Środowisko i pułapki, Zmiany tymczasowe, Kolejność prac, Poza zakresem. Dodatkowo: Proponowane zmiany.
Poprzednie kroki (tylko w razie potrzeby): brak
Artefakty: [`artifacts/`](artifacts/) — wyjściowe bez sufiksu, po kroku K `*_stepK.*`
Skille do załadowania: brak

## Stan repozytorium

- Gałąź: `relay/modernizacja-dotnet` · HEAD: `f2a35b0` · zapisano: 2026-12-23
- Zmienione od HEAD: brak

## Cel

Biblioteka i testy celują w .NET 11 zgodnie z Q1, pakiety są potwierdzone jako najnowsze stabilne, README opisuje platformy i SDK. Bez zmian w plikach `.cs`.

## Poza zakresem tego kroku

- Wszystko z „Poza zakresem” planu.

## Stan po kroku 0

Jak w „Jak to działa teraz”; oba warianty Q1 sprawdzone w prototypie ([`artifacts/baseline.md`](artifacts/baseline.md)).

## Pliki i symbole

- `PushbulletSharp/PushbulletSharp.csproj` → `TargetFramework` (ok. l. 3): cel biblioteki.
- `PushbulletSharp.Tests/PushbulletSharp.Tests.csproj` → `TargetFramework` (ok. l. 3): cel testów.
- `README.md` → zdanie „The library targets netstandard2.0” (ok. l. 8): platformy i SDK.
- `docs/plans/dotnet-11/artifacts/api_check.sh` i `ns20_tests.sh` → M1 i M2: do utworzenia.

## Warunki konieczne

- Publiczne API i wydanie `netstandard2.0` — M1, M2.
- Brak zmian w `.cs` — `git diff --stat f2a35b0 -- '*.cs'`.

## Kroki

1. Zmiana celów w obu projektach i zdania w README.
2. Skrypty M1 i M2.
3. Build i testy — „Uruchomienie testów” z kontraktu.
4. Weryfikacja (niżej).

## Weryfikacja

- [x] Build i testy na SDK 11 (cele 1 i 2).
- [x] `--outdated` i `--vulnerable` bez wpisów (cel 3).
- [x] M1: `API: ZGODNE`; M2: 0 porażek.
- [x] README zgodny z projektami (cel 4); brak zmian w `.cs`.

## Definicja ukończenia

- Build przechodzi, brak nowych porażek testów, błędów i ostrzeżeń względem stanu wyjściowego, poza przyjętymi w „Decyzje”.
- Weryfikacja odhaczona; wyniki, także porażki, i `Pliki kroku:` zapisane w „Przebieg”.
- Plan zaktualizowany: Decyzje, Środowisko i pułapki, Zmiany tymczasowe, Otwarte pytania (także nowe), wpisy i `Notatki:` kolejnych kroków; po odchyleniu „Proponowane zmiany”.
- Handoff następnego kroku realizacyjnego napisany i `gotowy`; „Kontrola spójności” bez błędów.
- Jako ostatni zapis: krok `[x]` z notą, a po ostatnim kroku realizacyjnym także `Status planu: gotowy do review`.

## Przebieg

<!-- Wypełnia sesja tego kroku na bieżąco, po każdej istotnej zmianie:
- {data} — {co, gdzie (`ścieżka` → `Symbol`)}; {odchylenie | problem + obejście | wynik weryfikacji}
Przy zamykaniu kroku:
- {data} — Pliki kroku: `a`, `b`
- {data} — Pliki spoza kroku: `c` (skąd się wzięły) -->

- 2026-12-23 — `PushbulletSharp/PushbulletSharp.csproj` → `TargetFrameworks` = `netstandard2.0;net11.0`, `PushbulletSharp.Tests/PushbulletSharp.Tests.csproj` → `net11.0`, zdanie o platformach i SDK w `README.md`. Odchylenia: brak.
- 2026-12-23 — build: 0 błędów, 0 ostrzeżeń (`artifacts/build_step1.txt`); testy na `net11.0`: 15 przechodzi, 40 pominiętych, 0 porażek (`artifacts/test_step1.txt`).
- 2026-12-23 — `--outdated` i `--vulnerable`: brak wpisów (`artifacts/packages_step1.txt`), więc wersje pakietów bez zmian.
- 2026-12-23 — M1: `API: ZGODNE` dla obu wydań (`artifacts/api_check_step1.txt`); M2: 15 przechodzi, 40 pominiętych, 0 porażek na `netstandard2.0` (`artifacts/ns20_tests_step1.txt`).
- 2026-12-23 — brak zmian w plikach `.cs`.
- 2026-12-23 — Pliki kroku: `PushbulletSharp/PushbulletSharp.csproj`, `PushbulletSharp.Tests/PushbulletSharp.Tests.csproj`, `README.md`

---
<!-- relay-footer v2 — kopiuj 1:1, nie edytuj -->
> **Jak realizować ten plik:** skill `relay-step`. Gdyby był niedostępny: realizuj tylko
> zakres kroku; odchylenia zapisuj w „Przebieg”; zmiana zachowania, kontraktu albo istniejących
> testów — najpierw decyzja użytkownika; weryfikuj uruchomieniem, nie deklaracją. Na koniec
> zaktualizuj plan i uzupełnij handoff kolejnego kroku (z tą stopką), a jako ostatni zapis
> oznacz krok `[x]`; po ostatnim kroku ustaw też `Status planu: gotowy do review`.

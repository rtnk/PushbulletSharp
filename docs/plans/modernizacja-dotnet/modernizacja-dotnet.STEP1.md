# Handoff: krok 1 — Migracja projektów, pakiety z NuGeta i testy bez sieci

Handoff: gotowy
Plan: [`modernizacja-dotnet.md`](modernizacja-dotnet.md) — przeczytaj: Cele, Co musi zostać zachowane, Decyzje, Otwarte pytania, Weryfikacja, Środowisko i pułapki, Zmiany tymczasowe, Kolejność prac, Poza zakresem. Dodatkowo: Jak to działa teraz, Problemy, Proponowane zmiany.
Poprzednie kroki (tylko w razie potrzeby): brak
Artefakty: [`artifacts/`](artifacts/) — wyjściowe bez sufiksu, po kroku K `*_stepK.*`
Skille do załadowania: brak

## Stan repozytorium

- Gałąź: `relay/modernizacja-dotnet` · HEAD: `1320089` · zapisano: 2026-12-23
- Zmienione od HEAD: brak (poza katalogiem planu `docs/plans/modernizacja-dotnet/`, który może być jeszcze niezacommitowany)

## Cel

Cele 1, 2 i 6 planu są spełnione: rozwiązanie buduje się bez błędów i ostrzeżeń, 3 testy szyfrowania przechodzą, 40 testów sieciowych jest pomijanych, a M1 daje `API: ZGODNE`.
W kodzie biblioteki zmienia się tylko `AesFastEngine` → `AesEngine`.

## Poza zakresem tego kroku

- Nowy konstruktor, `HttpClient`, poprawka 429 i testy offline klienta — krok 2.
- Pliki w `PushbulletSharp.WebSocketConsole/` — nigdy (D5).
- Zmiana `AssemblyInfo.cs` i wersji — nigdy w tym planie.

## Stan po kroku 0

Kod jest taki jak na bazowym SHA; opis w planie, „Jak to działa teraz”. Pliki projektów z tego handoffu sprawdził prototyp ([`artifacts/baseline.md`](artifacts/baseline.md)).

## Pliki i symbole

- `PushbulletSharp/PushbulletSharp.csproj`: zastąpić w całości:

  ```xml
  <Project Sdk="Microsoft.NET.Sdk">
    <PropertyGroup>
      <TargetFramework>netstandard2.0</TargetFramework>
      <GenerateAssemblyInfo>false</GenerateAssemblyInfo>
    </PropertyGroup>
    <ItemGroup>
      <PackageReference Include="BouncyCastle.Cryptography" Version="2.7.0" />
      <PackageReference Include="Newtonsoft.Json" Version="13.0.4" />
    </ItemGroup>
  </Project>
  ```

- `PushbulletSharp.Tests/PushbulletSharp.Tests.csproj`: zastąpić w całości:

  ```xml
  <Project Sdk="Microsoft.NET.Sdk">
    <PropertyGroup>
      <TargetFramework>net8.0</TargetFramework>
      <GenerateAssemblyInfo>false</GenerateAssemblyInfo>
      <IsPackable>false</IsPackable>
    </PropertyGroup>
    <ItemGroup>
      <PackageReference Include="Microsoft.NET.Test.Sdk" Version="18.13.0" />
      <PackageReference Include="MSTest.TestAdapter" Version="4.5.3" />
      <PackageReference Include="MSTest.TestFramework" Version="4.5.3" />
    </ItemGroup>
    <ItemGroup>
      <ProjectReference Include="..\PushbulletSharp\PushbulletSharp.csproj" />
    </ItemGroup>
  </Project>
  ```

- `PushbulletSharp/packages.config` i `ExternalLibraries/BouncyCastle.dll`: usunąć (cel 2).
- `PushbulletSharp/Encryption/EncryptionUtility.cs` → `EncryptMessage`, `DecryptMessage` (ok. l. 70 i 145): `new AesFastEngine()` → `new AesEngine()`.
- `PushbulletSharp.sln`: `dotnet sln PushbulletSharp.sln remove PushbulletSharp.WebSocketConsole/PushbulletSharp.WebSocketConsole.csproj`.
- `PushbulletSharp.Tests/TestBase.cs` → `TestBase.TestInit` i `PushbulletSharp.Tests/EncryptionTestBase.cs` → `EncryptionTestBase.TestInit`: klucz z `PUSHBULLET_TEST_API_KEY` zamiast `--YOURKEYGOESHERE--`; pusty → `Assert.Inconclusive` przed `new PushbulletClient(...)`. W `EncryptionTestBase` kolejność jest krytyczna, bo tam już konstruktor wysyła żądanie. Hasło zastępcze zostaje.
- `PushbulletSharp.Tests/EphemeralTests.cs` → `EphemeralTests.SetUserInformationUpForTests`: własne `[TestInitialize]`, które też woła API; ma się nie wykonać po `Inconclusive` z klasy bazowej — potwierdź w wyniku testów, bez zmian w pliku.
- `PushbulletSharp.Tests/EncryptionUtilityTests.cs` → `EncryptionUtilityTests`: usunąć `: TestBase`; testy nie używają `Client` ani `ApiKey`.
- `README.md`: zdanie „Remember to provide your api key when running the tests.” zastąpić opisem po angielsku: `dotnet build` / `dotnet test`, testy sieciowe pomijane bez `PUSHBULLET_TEST_API_KEY`, biblioteka celuje w netstandard2.0 (.NET Framework od 4.6.1).

## Warunki konieczne

- Publiczne API bez zmian — M1.
- Szyfrowanie zgodne z dokumentacją Pushbullet — `KeyGenerationTest` i `DecryptionTest` przechodzą (nie są pomijane).
- `PushbulletSharp.WebSocketConsole/` i oba `AssemblyInfo.cs` bez zmian — `git diff --stat 1320089 -- PushbulletSharp.WebSocketConsole PushbulletSharp/Properties PushbulletSharp.Tests/Properties` puste.
- Asercje istniejących testów bez zmian — przegląd diffu `PushbulletSharp.Tests/`.
- Żadne połączenie z API — testy tylko przez `artifacts/offline.sh`.

## Kroki

1. Stan wyjściowy jest już zapisany w `artifacts/baseline.md`; nie mierz go ponownie.
2. Zmień projekty, `.sln`, `EncryptionUtility.cs` i usuń dwa pliki z listy wyżej.
3. Dodaj pomijanie testów sieciowych i odepnij `EncryptionUtilityTests`.
4. Zaktualizuj README.
5. Build, testy i linter — „Uruchomienie testów” z kontraktu (skill `relay-contract`), komendy z „Środowisko i pułapki” planu.
6. Weryfikacja (niżej); wynik buildu i testów dopisz do `artifacts/baseline.md` w „Wyniki po krokach”, a przy trzech błędach buildu dodaj „naprawione w kroku 1”.
7. Napisz handoff kroku 2 z jego `Notatki:` w planie.

## Weryfikacja

- [x] Build: 0 błędów, 0 ostrzeżeń.
- [x] Testy przez `offline.sh`: 43 razem, 3 przechodzą, 40 pominiętych, 0 porażek.
- [x] M1: `API: ZGODNE`, kod 0.
- [x] `dotnet list PushbulletSharp.sln package --vulnerable --include-transitive`: brak podatnych pakietów w obu projektach.
- [x] `ExternalLibraries/BouncyCastle.dll` i `PushbulletSharp/packages.config` nie istnieją na dysku. Commit robi się dopiero po zgodzie użytkownika.
- [x] `git status --short -uall` nie pokazuje `bin/` ani `obj/`.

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
- 2026-12-23 — Zmiany z kroków 2–4 handoffu w kodzie: oba `.csproj` SDK-style, usunięte `PushbulletSharp/packages.config` i `ExternalLibraries/BouncyCastle.dll`, `EncryptionUtility` → `AesEngine` (2 miejsca), konsola poza `.sln`, `Assert.Inconclusive` w `TestBase.TestInit` i `EncryptionTestBase.TestInit`, `EncryptionUtilityTests` bez `TestBase`, `README.md`. Odchyleń brak; nowe `.csproj` nie mają BOM.
- 2026-12-23 — Build (`--no-incremental`): 0 błędów, 0 ostrzeżeń (`artifacts/build_step1.txt`). Testy przez `offline.sh`: 43 razem, 3 przechodzą, 40 pominiętych, 0 porażek (`artifacts/test_step1.txt`); 9 testów `EphemeralTests` też jest pomijanych, więc ich własne `[TestInitialize]` nie psuje wyniku.
- 2026-12-23 — M1: `API: ZGODNE`, kod 0 (`artifacts/api_check_step1.txt`). Pakiety: brak podatnych w obu projektach (`artifacts/vulnerable_step1.txt`). Oba usunięte pliki nie istnieją; `git diff --stat 1320089` dla konsoli i `Properties` pusty; `git status` bez `bin/` i `obj/`.
- 2026-12-23 — Problemy bez wpływu na kod: `dotnet list` ze względną ścieżką `.sln` pada (MSB0001), przeszło z `"$PWD/PushbulletSharp.sln"`; `brak` podane do `relay-tests.sh` jako komenda lintera dało kod 127 (to nie jest komenda, lintera nie ma). Obie pułapki dopisane w planie.
- 2026-12-23 — Pliki kroku: `ExternalLibraries/BouncyCastle.dll`, `PushbulletSharp.Tests/EncryptionTestBase.cs`, `PushbulletSharp.Tests/EncryptionUtilityTests.cs`, `PushbulletSharp.Tests/PushbulletSharp.Tests.csproj`, `PushbulletSharp.Tests/TestBase.cs`, `PushbulletSharp.sln`, `PushbulletSharp/Encryption/EncryptionUtility.cs`, `PushbulletSharp/PushbulletSharp.csproj`, `PushbulletSharp/packages.config`, `README.md`

---
<!-- relay-footer v2 — kopiuj 1:1, nie edytuj -->
> **Jak realizować ten plik:** skill `relay-step`. Gdyby był niedostępny: realizuj tylko
> zakres kroku; odchylenia zapisuj w „Przebieg”; zmiana zachowania, kontraktu albo istniejących
> testów — najpierw decyzja użytkownika; weryfikuj uruchomieniem, nie deklaracją. Na koniec
> zaktualizuj plan i uzupełnij handoff kolejnego kroku (z tą stopką), a jako ostatni zapis
> oznacz krok `[x]`; po ostatnim kroku ustaw też `Status planu: gotowy do review`.

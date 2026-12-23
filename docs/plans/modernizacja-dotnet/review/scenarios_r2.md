# Scenariusze: modernizacja-dotnet — runda 2

Drzewo: 112de515fe99ce27918e05707bd96170c729f2c1 · HEAD: `528c57d` · uruchomiono: `dotnet build PushbulletSharp.sln --nologo` (biblioteka, bez osobnej aplikacji)

| S | Wynik | Zaobserwowano | Dowód |
|---|---|---|---|
| S1 | działa | Serwer (nasłuch własnego PID) dostał `POST /v2/pushes` z `Authorization: Bearer test-token`, `"type":"note"`, `"title":"zażółć"`, potem `GET /v2/pushes?limit=2`; wynik: 2 pushe, `Cursor="cur"`; działania 3 i 4 rzuciły `HttpRequestException` „401 Unauthorized - No valid access token provided.” i „429 Too Many Requests - You have been ratelimited…”; działanie 5 na tym samym kliencie się udało | [S1](../artifacts/scenarios_r2/S1.txt) |
| S2 | działa | `api_check.sh` zakończył się `API: ZGODNE` (kod 0); świeże kopie `s2_consumer` zbudowały się z `base` i z `new` dla `net8.0` i `net472`, 0 błędów i 0 ostrzeżeń, `Program.cs` bez zmian, projekt bez referencji do `System.Net.Http` | [S2](../artifacts/scenarios_r2/S2.txt) |

Sprzątanie: serwer z S1 zatrzymany (PID 12833); zatrzymane własne procesy MSBuild i VBCSCompiler (PID 12476, 12561, 12582, 12917, 13074); usunięte /tmp/tmp.xVTnJHv6Z0, /tmp/pb_api_check i plik ze stanem `git status`; poza raportem i dowodami `git status --short -uall` jak przed startem; w repo zostały tylko ignorowane katalogi `bin/` i `obj/` z buildu

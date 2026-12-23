# Scenariusze: modernizacja-dotnet — runda 3

Drzewo: 9ed56fd67283291f5b949c14cece5d43d27cec10 · HEAD: `14f6d1e` · uruchomiono: nic — od rundy 2 (drzewo 112de515fe99ce27918e05707bd96170c729f2c1) zmienił się tylko `README.md`, więc wyniki pozostają ważne; wiersze przepisane z [rundy 2](scenarios_r2.md)

| S | Wynik | Zaobserwowano | Dowód |
|---|---|---|---|
| S1 | działa | z rundy 2: Serwer (nasłuch własnego PID) dostał `POST /v2/pushes` z `Authorization: Bearer test-token`, `"type":"note"`, `"title":"zażółć"`, potem `GET /v2/pushes?limit=2`; wynik: 2 pushe, `Cursor="cur"`; działania 3 i 4 rzuciły `HttpRequestException` „401 Unauthorized - No valid access token provided.” i „429 Too Many Requests - You have been ratelimited…”; działanie 5 na tym samym kliencie się udało | [S1](../artifacts/scenarios_r2/S1.txt) |
| S2 | działa | z rundy 2: `api_check.sh` zakończył się `API: ZGODNE` (kod 0); świeże kopie `s2_consumer` zbudowały się z `base` i z `new` dla `net8.0` i `net472`, 0 błędów i 0 ostrzeżeń, `Program.cs` bez zmian, projekt bez referencji do `System.Net.Http` | [S2](../artifacts/scenarios_r2/S2.txt) |

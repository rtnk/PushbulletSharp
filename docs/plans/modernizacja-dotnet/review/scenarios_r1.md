# Scenariusze: modernizacja-dotnet — runda 1

Drzewo: 8af7a060fe3d4085536e0531fce5f97481802149 · HEAD: `8b6d480` · uruchomiono: `dotnet build PushbulletSharp.sln --nologo --no-incremental` (biblioteka; programy testowe w katalogach z mktemp)

| S | Wynik | Zaobserwowano | Dowód |
|---|---|---|---|
| S1 | działa | Serwer na 127.0.0.1 dostał `POST /v2/pushes` z `Authorization: Bearer test-token` i JSON-em z `"type":"note"`, `"title":"zażółć"`, potem `GET /v2/pushes?limit=2`; wynik: 2 pushe i `Cursor="cur"`; 401 i 429 rzuciły `HttpRequestException` z „401 Unauthorized - No valid access token provided.” i „429 Too Many Requests - You have been ratelimited for making too many requests to the server.”; ponowny `PushNote` na tym samym kliencie się udał | [S1](../artifacts/scenarios_r1/S1.txt) |
| S2 | działa | Po `api_check.sh` („API: ZGODNE”, kod 0) obie świeże kopie `s2_consumer` z niezmienionym `Program.cs` zbudowały się z `base` i z `new`: za każdym razem `Build succeeded`, 0 ostrzeżeń, 0 błędów | [S2](../artifacts/scenarios_r1/S2.txt) |

Sprzątanie: serwer z S1 i program zakończyły się (brak procesów); usunięto /tmp/relay-s1.ZwlzgN i /tmp/pb_api_check; obcych procesów dotnet nie ruszano; ignorowane przez git `bin/` i `obj/` po buildzie zostały w drzewie

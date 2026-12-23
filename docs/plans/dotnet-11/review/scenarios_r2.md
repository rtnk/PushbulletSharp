# Scenariusze: dotnet-11 — runda 2

Drzewo: af3efcfbb2ee53fb7700d49d2746f02b34d1484c · HEAD: `f2a35b0` · nic nie uruchamiano: od rundy 1 zmienił się tylko README

| S | Wynik | Zaobserwowano | Dowód |
|---|---|---|---|
| S1 | działa | Program net11.0 załadował bibliotekę z `lib/net11.0` z paczki zbudowanej z bieżącego drzewa (suma dll w wyjściu = suma `lib/net11.0`). Serwer dostał `POST /v2/pushes` z `Bearer test-token` i tytułem „zażółć”, potem `GET /v2/pushes?limit=2`; wynik: 2 pushe, `Cursor=cur`; przy 401 `HttpRequestException`: „401 Unauthorized - No valid access token provided.” (z rundy 1) | [S1](../artifacts/scenarios_r1/S1.txt) |
| S2 | działa | Kopia `s2_consumer` z `PackageReference` (`Program.cs` bez zmian) zbudowała się dla `net8.0` i `net472` z 0 błędów i ostrzeżeń; oba cele dostały `lib/netstandard2.0`. Program z S1 jako `net8.0` (runtime 8.0.34) dał te same wyniki: `POST /v2/pushes` z `Bearer test-token` i „zażółć”, `GET /v2/pushes?limit=2`, 2 pushe, `Cursor=cur`, „401 Unauthorized - No valid access token provided.” (z rundy 1) | [S2](../artifacts/scenarios_r1/S2.txt) |

Sprzątanie: nie dotyczy

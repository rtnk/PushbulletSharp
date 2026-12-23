# Scenariusze: dotnet-11 — runda 1

Drzewo: 4521d201791dc3747859ba41b3e4424de89ecca9 · HEAD: `f2a35b0` · uruchomiono: `/opt/dotnet11/dotnet pack PushbulletSharp -o /tmp/relay-s1.NkDNRy/feed`

| S | Wynik | Zaobserwowano | Dowód |
|---|---|---|---|
| S1 | działa | Program net11.0 załadował bibliotekę z `lib/net11.0` z paczki zbudowanej z bieżącego drzewa (suma dll w wyjściu = suma `lib/net11.0`). Serwer dostał `POST /v2/pushes` z `Bearer test-token` i tytułem „zażółć”, potem `GET /v2/pushes?limit=2`; wynik: 2 pushe, `Cursor=cur`; przy 401 `HttpRequestException`: „401 Unauthorized - No valid access token provided.” | [S1](../artifacts/scenarios_r1/S1.txt) |
| S2 | działa | Kopia `s2_consumer` z `PackageReference` (`Program.cs` bez zmian) zbudowała się dla `net8.0` i `net472` z 0 błędów i ostrzeżeń; oba cele dostały `lib/netstandard2.0`. Program z S1 jako `net8.0` (runtime 8.0.34) dał te same wyniki: `POST /v2/pushes` z `Bearer test-token` i „zażółć”, `GET /v2/pushes?limit=2`, 2 pushe, `Cursor=cur`, „401 Unauthorized - No valid access token provided.” | [S2](../artifacts/scenarios_r1/S2.txt) |

Sprzątanie: serwery HTTP zakończone po każdym przebiegu; zatrzymano dwa własne węzły MSBuild (PID 23879, 23925); usunięto katalog tymczasowy /tmp/relay-s1.NkDNRy oraz `PushbulletSharp/bin/Release` i `obj/Release` po `pack`; `git status --short -uall` poza katalogiem planu bez zmian. Procesów kompilatora, które nie pochodziły z tego przebiegu, nie ruszano.

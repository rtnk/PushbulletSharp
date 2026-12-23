# Stan wyjściowy na `f2a35b0` (2026-12-23, .NET SDK 8.0.134, Ubuntu 24.04)

- Build: `dotnet build PushbulletSharp.sln --nologo` → 0 błędów, 0 ostrzeżeń.
- Testy: `sh docs/plans/modernizacja-dotnet/artifacts/offline.sh dotnet test PushbulletSharp.sln --no-build --nologo` → 55 razem, 15 przechodzi, 40 pominiętych (brak klucza API), 0 porażek (`net8.0`).
- Linter: brak.

## Prototypy (kopie w `/tmp/pb11`, SDK 11.0.101)

| Wariant | Build | Testy na `net11.0` |
|---|---|---|
| biblioteka `netstandard2.0;net11.0` | 0 błędów, 0 ostrzeżeń | 15 przechodzi, 40 pominiętych, 0 porażek |
| biblioteka tylko `net11.0` | 0 błędów, 0 ostrzeżeń | 15 przechodzi, 40 pominiętych, 0 porażek |

- `dotnet list package --outdated`, `--vulnerable --include-transitive`, `--deprecated` (SDK 11): nic w obu projektach. Nowsze są tylko wersje beta (BouncyCastle.Cryptography 2.8.0-beta.349, Newtonsoft.Json 14.0.1-beta2).
- SDK 8 na wariancie z `net11.0`: NETSDK1045, build niemożliwy.

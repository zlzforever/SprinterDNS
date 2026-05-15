# SprinterDNS

**Generated:** 2026-05-15
**Commit:** `70e0c0b`
**Branch:** `main`

## OVERVIEW

Self-hosted DDNS service (C#/.NET 10 ASP.NET Core Minimal API). Exposes 3 endpoints to dynamically update Aliyun DNS A records based on caller IP.

## STRUCTURE

```
./
├── Dockerfile                           # Multi-stage .NET 10 build (SDK→runtime)
├── SprinterDNS.sln                      # 2 projects: API + Tests
├── src/SprinterDNS.API/                 # Web API — 3 Minimal API endpoints
│   ├── Program.cs                       # Entry: SlimBuilder, Serilog, DI, route mapping
│   ├── Apis.cs                          # 3 static route handlers (GetInfo, GetIp, Update)
│   ├── Utils.cs                         # IP extraction, MD5 token computation
│   ├── Extensions.cs                    # Serilog bootstrap (config file or env LOG)
│   ├── DomainOptions.cs                 # Config: domain→provider mapping
│   ├── SecurityOptions.cs               # Config: SecurityKey + AdminKey
│   └── Providers/                       # DNS provider abstraction
│       ├── IDnsProvider.cs              # Interface: GetList, AddRecord, UpdateRecord
│       ├── DnsProviderFactory.cs        # Factory: resolves provider by name (currently only "aliyun")
│       ├── DnsProviderOptions.cs        # Per-domain creds: Region, AccessKey, AccessSecret
│       ├── SubDomainRecord.cs           # DTO: Id + Value
│       └── Aliyun/AliyunDnsProvider.cs  # Aliyun SDK implementation
└── src/SprinterDNS.Tests/               # xUnit project (placeholder — 1 empty test)
```

## WHERE TO LOOK

| Task | Location | Notes |
|------|----------|-------|
| Entry point + DI setup | `Program.cs` | SlimBuilder, Serilog, 3 MapGet routes |
| Route handlers | `Apis.cs` | All 3 endpoints in one 209-line static class |
| Add new DNS provider | `Providers/` | Implement `IDnsProvider`, register in `DnsProviderFactory` + DI |
| Token/auth logic | `Utils.cs` | `GetIp()` + `ComputeSecurityToken()` |
| App configuration | `appsettings.json` | Security keys, domain→provider mapping |
| CI/CD | `.github/workflows/docker-image.yml` | Docker build+push on push/PR to main |
| Container build | `Dockerfile` | Multi-stage .NET 10, exposes 80/443 |

## CONVENTIONS

- **Minimal API style**: `WebApplication.CreateSlimBuilder`, route handlers as static methods with `[FromServices]`
- **Options pattern**: `IOptionsMonitor<T>` for config binding (`SecurityOptions`, `DomainOptions`)
- **Provider pattern**: Interface + Factory for DNS backends
- **Logger**: Serilog via config section `Serilog`, or fallback to file in `logs/` (env `LOG`)
- **ImplicitUsings**: enabled globally, no explicit `using` in most files
- **Nullable**: NOT enabled in API project (only in Tests)

## ANTI-PATTERNS (THIS PROJECT)

- **Service locator**: `context.RequestServices.GetRequiredService<T>()` — used in `Apis.Update` for `IConfiguration`. Prefer `[FromServices]` parameter injection.
- **Returning null from factory**: `DnsProviderFactory.Create()` returns null for unknown provider. Should throw.
- **MD5 for security tokens**: `Utils.ComputeSecurityToken` uses `MD5.HashData`. Prefer SHA-256.
- **Dead code**: `Console.WriteLine("Bye!")` after `app.Run()` in `Program.cs` — never executes.
- **`appsettings.json` committed with secrets**: Placeholder `SecurityKey`/`AdminKey` values are in git.
- **Dockerfile `COPY . .` before restore**: Breaks layer caching. Copy `.csproj` first.

## COMMANDS

```bash
dotnet restore                           # Restore NuGet packages
dotnet build                              # Build solution
dotnet test                               # Run tests (currently 0 meaningful tests)
dotnet publish src/SprinterDNS.API -c Release -o /output  # Publish API
docker build -t sprinter-dns .            # Build Docker image
```

## NOTES

- **Only `aliyun` provider exists** — the factory returns `null` for any other provider name.
- **No tests in CI** — GitHub Actions workflow skips `dotnet test`. PR merges can silently break behavior.
- **Hardcoded Docker tag** in CI (`20251021`) — every build overwrites the same tag.
- **No `.editorconfig`, `global.json`, or `Directory.Build.props`** — no centralized build config or style enforcement.
- **`appsettings.json`** in repo is the production config template. Use env vars or `appsettings.Development.json` (gitignored) for local overrides.

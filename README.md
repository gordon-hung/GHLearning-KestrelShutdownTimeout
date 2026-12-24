# ghlearning-kestrel-shutdown-timeout-sample

[![.NET](https://github.com/gordon-hung/ghlearning-kestrel-shutdown-timeout-sample/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-kestrel-shutdown-timeout-sample/actions/workflows/dotnet.yml) [![codecov](https://codecov.io/github/gordon-hung/ghlearning-kestrel-shutdown-timeout-sample/graph/badge.svg)](https://codecov.io/github/gordon-hung/ghlearning-kestrel-shutdown-timeout-sample)

**English** | [繁體中文](README.zh-TW.md)

A small ASP.NET Core app that shows how the **host shutdown timeout** affects graceful shutdown. Background services keep working while the app stops, and `LifetimeEventsHostedService` logs the `ApplicationStarted`, `ApplicationStopping` and `ApplicationStopped` events, so you can see when running work is cut off.

## Project

| File | Role |
|---|---|
| `Program.cs` | Host setup; `UseShutdownTimeout` is left commented out so the timeout comes from `ASPNETCORE_SHUTDOWNTIMEOUTSECONDS` |
| `LifetimeEventsHostedService.cs` | Logs the `IHostApplicationLifetime` events |
| `TimeBackgroundService.cs` | Logs a counter every second; when shutdown starts it runs a final **35-second** task |
| `TimeOutBackgroundService.cs` | When shutdown starts it runs a final **45-second** task |
| `GlobalSettings.cs` | Shared `ShutdownTimeout` flag that tells the background services shutdown has started |

## Shutdown timeout

Specifies how long to wait for the web host to shut down.

- Key: `shutdownTimeoutSeconds`
- Type: `int`
- Default: 5 seconds for the web host setting; `HostOptions.ShutdownTimeout` defaults to **30 seconds** in current .NET versions (see below)
- Set with: `UseShutdownTimeout`
- Environment variable: `ASPNETCORE_SHUTDOWNTIMEOUTSECONDS`

The key accepts an `int` through `UseSetting` (for example `.UseSetting(WebHostDefaults.ShutdownTimeoutKey, "10")`), while the `UseShutdownTimeout` extension method takes a `TimeSpan`.

### During the timeout period, hosting:

- Triggers `IHostApplicationLifetime.ApplicationStopping`.
- Attempts to stop hosted services, logging any errors for services that fail to stop.

### [`HostOptions.ShutdownTimeout` default](https://source.dot.net/#Microsoft.Extensions.Hosting/HostOptions.cs)

```csharp
/// <summary>
/// Gets or sets the default timeout for <see cref="IHost.StopAsync(CancellationToken)"/>.
/// </summary>
/// <remarks>
/// This timeout also encompasses all host services implementing
/// <see cref="IHostedLifecycleService.StoppingAsync(CancellationToken)"/> and
/// <see cref="IHostedLifecycleService.StoppedAsync(CancellationToken)"/>.
/// </remarks>
public TimeSpan ShutdownTimeout { get; set; } = TimeSpan.FromSeconds(30);
```

If the timeout expires before all hosted services stop, any remaining active services are stopped when the app shuts down, even if they haven't finished processing. If services need more time to stop, increase the timeout.

### `ASPNETCORE_SHUTDOWNTIMEOUTSECONDS`

```json
"ASPNETCORE_SHUTDOWNTIMEOUTSECONDS": "40"
```

### `UseShutdownTimeout`

```csharp
builder.WebHost.UseShutdownTimeout(TimeSpan.FromSeconds(40));
```

## Getting started

Prerequisite: [.NET 11 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet test
dotnet run --project src/GHLearning.KestrelShutdownTimeoutSample.WebApp
```

The tests run the app in memory and stop it without waiting for the final 35 and 45-second tasks.

Press `Ctrl+C` and watch the log. With a 40-second timeout, the 35-second task logs `Finish` while the 45-second task is cut off before it can.

## Sources

- [Shutdown timeout (ASP.NET Core web host)](https://learn.microsoft.com/aspnet/core/fundamentals/host/web-host#shutdown-timeout)
- [HostOptions source](https://source.dot.net/#Microsoft.Extensions.Hosting/HostOptions.cs)

## For AI agents

See [AGENTS.md](AGENTS.md) for repository conventions and commands.

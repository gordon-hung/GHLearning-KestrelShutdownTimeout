# ghlearning-kestrel-shutdown-timeout-sample

[![.NET](https://github.com/gordon-hung/ghlearning-kestrel-shutdown-timeout-sample/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-kestrel-shutdown-timeout-sample/actions/workflows/dotnet.yml) [![codecov](https://codecov.io/github/gordon-hung/ghlearning-kestrel-shutdown-timeout-sample/graph/badge.svg)](https://codecov.io/github/gordon-hung/ghlearning-kestrel-shutdown-timeout-sample)

[English](README.md) | **繁體中文**

示範 **主機關機逾時** 如何影響正常關機的小型 ASP.NET Core 應用程式。應用程式停止時背景服務仍在工作，`LifetimeEventsHostedService` 會記錄 `ApplicationStarted`、`ApplicationStopping`、`ApplicationStopped` 事件，讓您觀察執行中的工作何時被中斷。

## 專案

| 檔案 | 角色 |
|---|---|
| `Program.cs` | 主機設定；`UseShutdownTimeout` 保留為註解，逾時改由 `ASPNETCORE_SHUTDOWNTIMEOUTSECONDS` 決定 |
| `LifetimeEventsHostedService.cs` | 記錄 `IHostApplicationLifetime` 事件 |
| `TimeBackgroundService.cs` | 每秒記錄一次計數；開始關機時執行最後一個 **35 秒** 的工作 |
| `TimeOutBackgroundService.cs` | 開始關機時執行最後一個 **45 秒** 的工作 |
| `GlobalSettings.cs` | 共用的 `ShutdownTimeout` 旗標，通知背景服務已開始關機 |

## 關機逾時

指定等待 Web 主機關機的時間長度。

- 索引鍵：`shutdownTimeoutSeconds`
- 類型：`int`
- 預設值：Web 主機設定為 5 秒；目前 .NET 版本的 `HostOptions.ShutdownTimeout` 預設為 **30 秒**（見下方）
- 設定方式：`UseShutdownTimeout`
- 環境變數：`ASPNETCORE_SHUTDOWNTIMEOUTSECONDS`

雖然索引鍵可透過 `UseSetting` 接受 `int`（例如 `.UseSetting(WebHostDefaults.ShutdownTimeoutKey, "10")`），`UseShutdownTimeout` 擴充方法採用的是 `TimeSpan`。

### 在逾時期間，主機會：

- 觸發 `IHostApplicationLifetime.ApplicationStopping`。
- 嘗試停止託管的服務，並記錄無法停止之服務的錯誤。

### [`HostOptions.ShutdownTimeout` 預設值](https://source.dot.net/#Microsoft.Extensions.Hosting/HostOptions.cs)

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

如果在所有託管服務停止之前逾時期限已到，應用程式關閉時會停止其餘仍在運作的服務，即使它們尚未完成處理。如果服務需要更多時間才能停止，請增加逾時。

### `ASPNETCORE_SHUTDOWNTIMEOUTSECONDS`

```json
"ASPNETCORE_SHUTDOWNTIMEOUTSECONDS": "40"
```

### `UseShutdownTimeout`

```csharp
builder.WebHost.UseShutdownTimeout(TimeSpan.FromSeconds(40));
```

## 快速開始

需求：[.NET 11 SDK](https://dotnet.microsoft.com/download)。

```bash
dotnet test
dotnet run --project src/GHLearning.KestrelShutdownTimeoutSample.WebApp
```

測試在記憶體內執行並停止應用程式，不會等待最後的 35 秒與 45 秒工作。

按下 `Ctrl+C` 觀察記錄。逾時設為 40 秒時，35 秒的工作會記錄 `Finish`，45 秒的工作則會在記錄 `Finish` 前被中斷。

## 資料來源

- [C# 關機逾時](https://learn.microsoft.com/zh-tw/aspnet/core/fundamentals/host/web-host#shutdown-timeout)
- [HostOptions](https://source.dot.net/#Microsoft.Extensions.Hosting/HostOptions.cs)

## 給 AI agent

儲存庫慣例與指令請見 [AGENTS.md](AGENTS.md)。

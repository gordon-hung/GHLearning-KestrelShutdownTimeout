using System.Net;
using System.Text.Json;
using GHLearning.KestrelShutdownTimeoutSample.WebApp;
using GHLearning.KestrelShutdownTimeoutSample.WebApp.Controllers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace GHLearning.KestrelShutdownTimeoutSample.WebAppTests;

public sealed class AppTests
{
	private sealed class AppFactory(string environment = "Development") : WebApplicationFactory<InfoController>
	{
		public RecordingLogger<LifetimeEventsHostedService> Logger { get; } = new();

		protected override void ConfigureWebHost(IWebHostBuilder builder)
			=> builder
				.UseEnvironment(environment)
				.UseSetting("ASPNETCORE_SHUTDOWNTIMEOUTSECONDS", "60")
				.ConfigureTestServices(services =>
				{
					// They hold the shutdown for 35 and 45 seconds; BackgroundServiceTests covers them.
					foreach (var descriptor in services
						.Where(x => x.ServiceType == typeof(IHostedService) && (x.ImplementationType == typeof(TimeBackgroundService) || x.ImplementationType == typeof(TimeOutBackgroundService)))
						.ToArray())
					{
						services.Remove(descriptor);
					}

					services.AddSingleton<ILogger<LifetimeEventsHostedService>>(Logger);
				});
	}

	[Fact]
	public async Task Stopping_The_App_Flags_Shutdown_And_Logs_Each_Stage()
	{
		var factory = new AppFactory();
		using var client = factory.CreateClient();
		var settings = factory.Services.GetRequiredService<GlobalSettings>();
		Assert.False(settings.ShutdownTimeout);

		await factory.DisposeAsync();

		Assert.True(settings.ShutdownTimeout);
		// The factory may stop the host twice while disposing it, so repeated entries are ignored.
		Assert.Equal(
			["OnStarted", "OnStopping", "StopAsync", "OnStopped"],
			factory.Logger.Entries.Select(x => x.Message.Split("Method:")[1].Split(' ')[0]).Distinct());
	}

	[Fact]
	public async Task Info_Shows_Configured_Shutdown_Timeout()
	{
		using var factory = new AppFactory();
		using var client = factory.CreateClient();

		using var json = JsonDocument.Parse(await client.GetStringAsync("/api/info"));

		Assert.Equal("60", json.RootElement.GetProperty("aspnetcoreShutdownTimeoutSeconds").GetString());
	}

	[Theory]
	[InlineData("Development", "/live", HttpStatusCode.OK)]
	[InlineData("Development", "/healthz", HttpStatusCode.OK)]
	[InlineData("Development", "/openapi/v1.json", HttpStatusCode.OK)]
	[InlineData("Production", "/openapi/v1.json", HttpStatusCode.NotFound)]
	public async Task Endpoint_Responds(string environment, string path, HttpStatusCode expected)
	{
		using var factory = new AppFactory(environment);
		using var client = factory.CreateClient();

		using var response = await client.GetAsync(path);

		Assert.Equal(expected, response.StatusCode);
	}
}

namespace CargoHub.IntegrationTests;

using System.Diagnostics;
using System.Net.Sockets;
using DotNetEnv;

public class CargoHubFixture : IAsyncLifetime
{
    private Process? _apiProcess;

    public HttpClient Client { get; private set; } = null!;

    public async ValueTask InitializeAsync()
    {
        var path = Path.GetFullPath(
            Path.Combine(
                AppContext.BaseDirectory,
                "../../../../../src/CargoHub.csproj"));

        using var listener = new TcpListener(
            System.Net.IPAddress.Loopback, 0);

        listener.Start();
        var port = ((System.Net.IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();

        var url = $"http://127.0.0.1:{port}";

        var envPath = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "../../../../../.env"));

        if (File.Exists(envPath))
            Env.Load(envPath);

        var connectionString = Environment.GetEnvironmentVariable("TEST_DATABASE_CONNECTION")
                               ?? Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
                               ?? throw new InvalidOperationException("TEST_DATABASE_CONNECTION is not configured.");

        var start = new ProcessStartInfo("dotnet")
        {
            WorkingDirectory = Path.GetDirectoryName(path)!,
            UseShellExecute = false
        };

        start.ArgumentList.Add("run");
        start.ArgumentList.Add("--project");
        start.ArgumentList.Add(path);
        start.ArgumentList.Add("--no-build");
        start.ArgumentList.Add("--no-launch-profile");

        start.Environment["ASPNETCORE_URLS"] = url;
        start.Environment["ASPNETCORE_ENVIRONMENT"] = "Testing";
        start.Environment["ConnectionStrings__DefaultConnection"] = connectionString;

        _apiProcess = Process.Start(start)!;
        Client = new HttpClient { BaseAddress = new Uri(url) };

        var testApiKey = Environment.GetEnvironmentVariable("TEST_API_KEY")
                         ?? throw new InvalidOperationException("TEST_API_KEY is not configured.");

        Client.DefaultRequestHeaders.Add("api", testApiKey);

        using var timeout = new CancellationTokenSource(90000);

        while (!timeout.IsCancellationRequested)
        {
            if (_apiProcess.HasExited) throw new Exception("Api has failed to start.");

            try
            {
                if ((await Client.GetAsync("/health", timeout.Token)).IsSuccessStatusCode) return;
            }
            catch (HttpRequestException) { }

            await Task.Delay(500, timeout.Token);
        }

        throw new TimeoutException("API startup has run out of time thus timed out");
    }

    public async ValueTask DisposeAsync()
    {
        Client.Dispose();

        if (_apiProcess is not null)
        {
            if (!_apiProcess.HasExited) _apiProcess.Kill();

            await _apiProcess.WaitForExitAsync();
            _apiProcess.Dispose();
        }
    }
}

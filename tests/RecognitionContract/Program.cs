using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using VoiceInput.Core.Capsule;
using VoiceInput.Core.Recognition;
using VoiceInput.Localization;
using VoiceInput.Protocol;

var root = Path.Combine(Path.GetTempPath(), "recognition-contract-" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(root);
try
{
    var audioPath = Path.Combine(root, "sample.wav");
    File.WriteAllBytes(audioPath, new byte[100]);

    var missingEngine = new CodexAsrRecognitionEngine(
        Path.Combine(root, "missing-auth.json"),
        "http://127.0.0.1:1/transcribe");
    await AssertKindAsync(missingEngine, audioPath, RecognitionErrorKind.AuthFileMissing);

    var loggingInEngine = new CodexAsrRecognitionEngine(
        Path.Combine(root, "missing-auth.json"),
        "http://127.0.0.1:1/transcribe",
        loginInProgress: () => true);
    await AssertKindAsync(loggingInEngine, audioPath, RecognitionErrorKind.LoginInProgress);

    var invalidAuthPath = Path.Combine(root, "invalid-auth.json");
    File.WriteAllText(invalidAuthPath, "{ not json");
    var invalidEngine = new CodexAsrRecognitionEngine(invalidAuthPath, "http://127.0.0.1:1/transcribe");
    await AssertKindAsync(invalidEngine, audioPath, RecognitionErrorKind.AuthFileInvalid);

    var noTokenPath = Path.Combine(root, "no-token-auth.json");
    File.WriteAllText(noTokenPath, """{"auth_mode":"chatgpt","tokens":{}}""");
    var noTokenEngine = new CodexAsrRecognitionEngine(noTokenPath, "http://127.0.0.1:1/transcribe");
    await AssertKindAsync(noTokenEngine, audioPath, RecognitionErrorKind.NoAccessToken);

    var authPath = WriteAuth(root, "auth.json");
    var authRefreshCount = 0;
    using (var server = new TestHttpServer(
    [
        (401, "Unauthorized", """{"error":"unauthorized"}"""),
        (200, "OK", """{"text":"hello after retry"}"""),
    ]))
    {
        var engine = new CodexAsrRecognitionEngine(
            authPath,
            server.Endpoint,
            refreshAuth: _ =>
            {
                authRefreshCount++;
                File.WriteAllText(authPath, File.ReadAllText(authPath));
                return Task.FromResult(true);
            });
        var result = await engine.TranscribeAsync(audioPath, new RecognitionOptions(), CancellationToken.None);
        AssertEqual("hello after retry", result.Text, "401 must refresh once and retry");
        AssertEqual(1, authRefreshCount, "refresh must be called once");
        AssertEqual(2, server.Requests, "request must be retried once");
    }

    using (var server = new TestHttpServer([(401, "Unauthorized", "denied")]))
    {
        var refreshCalls = 0;
        var engine = new CodexAsrRecognitionEngine(
            authPath,
            server.Endpoint,
            refreshAuth: _ =>
            {
                refreshCalls++;
                return Task.FromResult(false);
            });
        var error = await CaptureExceptionAsync(engine, audioPath);
        AssertEqual(RecognitionErrorKind.LoginExpired, error.Kind, "unrefreshed 401 must be login expired");
        AssertEqual(1, refreshCalls, "failed refresh must not repeat");
        AssertEqual(1, server.Requests, "failed refresh must not resend");
    }

    foreach (var (body, expectedMessageKey) in new[]
    {
        ("Country, region, or territory not supported", "RecognitionRegionBlocked"),
        ("forbidden", "RecognitionAccessDenied"),
    })
    {
        using var server = new TestHttpServer([(403, "Forbidden", body)]);
        var engine = new CodexAsrRecognitionEngine(authPath, server.Endpoint);
        var diagnostics = new List<string>();
        var controller = new CapsuleController(engine);
        controller.Diagnostic += diagnostics.Add;
        LocalizationService.Apply(LocalizationService.Russian);
        await controller.StopAndTranscribeAsync(audioPath);
        AssertEqual(CapsuleState.Error, controller.Snapshot.State, "403 must publish error state");
        AssertEqual(LocalizationService.Get(expectedMessageKey), controller.Snapshot.Message, "403 message mapping");
        AssertTrue(diagnostics.Any(line => line.Contains("kind=AccessDenied", StringComparison.Ordinal)), "diagnostic must contain error kind");
        AssertTrue(diagnostics.Any(line => line.Contains("status=403", StringComparison.Ordinal)), "diagnostic must contain HTTP status");
        AssertTrue(diagnostics.Any(line => line.Contains("host=127.0.0.1", StringComparison.Ordinal)), "diagnostic must contain request host");
        AssertTrue(diagnostics.Any(line => line.Contains("proxy=system", StringComparison.Ordinal)), "diagnostic must contain proxy source");
    }

    var networkEngine = new CodexAsrRecognitionEngine(authPath, "http://127.0.0.1:1/transcribe");
    var networkError = await CaptureExceptionAsync(networkEngine, audioPath);
    AssertEqual(RecognitionErrorKind.Network, networkError.Kind, "connection failure must map to network error");
    AssertEqual("127.0.0.1", networkError.RequestHost, "network error must record host");
    AssertEqual("system", networkError.ProxySource, "network error must record proxy source");

    var diagnosticsFromProxyError = new List<string>();
    var proxyController = new CapsuleController(new ThrowingEngine(new RecognitionException(
        RecognitionErrorKind.Network,
        "The proxy tunnel request to proxy 'http://user:secret@proxy.local:8080' failed.",
        requestHost: "chatgpt.com",
        proxySource: "HTTPS_PROXY")));
    proxyController.Diagnostic += diagnosticsFromProxyError.Add;
    LocalizationService.Apply(LocalizationService.Russian);
    await proxyController.StopAndTranscribeAsync(audioPath);
    AssertEqual(LocalizationService.Get("RecognitionNetworkFailed"), proxyController.Snapshot.Message, "network error message");
    var diagnostic = diagnosticsFromProxyError.Single();
    AssertTrue(diagnostic.Contains("://***@proxy.local:8080", StringComparison.Ordinal), "diagnostic must mask proxy credentials");
    AssertTrue(!diagnostic.Contains("secret", StringComparison.Ordinal), "diagnostic must not leak proxy password");

    Console.WriteLine("recognition-contract=pass");
}
finally
{
    try
    {
        if (Directory.Exists(root))
        {
            Directory.Delete(root, recursive: true);
        }
    }
    catch
    {
        // Best-effort cleanup.
    }
}

static string WriteAuth(string root, string name)
{
    var expiry = DateTimeOffset.UtcNow.AddHours(1);
    var payload = Convert.ToBase64String(Encoding.UTF8.GetBytes(
        JsonSerializer.Serialize(new { exp = expiry.ToUnixTimeSeconds() })))
        .TrimEnd('=').Replace('+', '-').Replace('/', '_');
    var accessToken = $"header.{payload}.signature";
    var authPath = Path.Combine(root, name);
    File.WriteAllText(authPath, JsonSerializer.Serialize(new
    {
        auth_mode = "chatgpt",
        tokens = new { access_token = accessToken, refresh_token = "refresh", account_id = "account" },
    }));
    return authPath;
}

static async Task AssertKindAsync(IRecognitionEngine engine, string audioPath, RecognitionErrorKind expected)
{
    var error = await CaptureExceptionAsync(engine, audioPath);
    AssertEqual(expected, error.Kind, "recognition error kind");
}

static async Task<RecognitionException> CaptureExceptionAsync(IRecognitionEngine engine, string audioPath)
{
    try
    {
        await engine.TranscribeAsync(audioPath, new RecognitionOptions(), CancellationToken.None);
    }
    catch (RecognitionException error)
    {
        return error;
    }

    throw new InvalidOperationException("Expected RecognitionException.");
}

static void AssertTrue(bool condition, string message)
{
    if (!condition)
    {
        throw new InvalidOperationException(message);
    }
}

static void AssertEqual<T>(T expected, T actual, string message)
{
    if (!EqualityComparer<T>.Default.Equals(expected, actual))
    {
        throw new InvalidOperationException($"{message}: expected '{expected}', got '{actual}'.");
    }
}

sealed class ThrowingEngine : IRecognitionEngine
{
    private readonly Exception error;

    public ThrowingEngine(Exception error)
    {
        this.error = error;
    }

    public string DisplayName => "test";

    public Task<RecognitionResult> TranscribeAsync(string audioPath, RecognitionOptions options, CancellationToken cancellationToken) =>
        Task.FromException<RecognitionResult>(error);
}

sealed class TestHttpServer : IDisposable
{
    private readonly TcpListener listener;
    private readonly Queue<(int Status, string Reason, string Body)> responses = new();
    private readonly object gate = new();
    private readonly CancellationTokenSource lifetime = new();
    private readonly Task loop;
    private int requests;

    public TestHttpServer(IEnumerable<(int Status, string Reason, string Body)> responses)
    {
        foreach (var response in responses)
        {
            this.responses.Enqueue(response);
        }

        listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        loop = Task.Run(AcceptLoopAsync);
    }

    public string Endpoint
    {
        get
        {
            var port = ((IPEndPoint)listener.LocalEndpoint).Port;
            return $"http://127.0.0.1:{port}/transcribe";
        }
    }

    public int Requests => Volatile.Read(ref requests);

    public void Dispose()
    {
        lifetime.Cancel();
        listener.Stop();
        try
        {
            loop.Wait(TimeSpan.FromSeconds(2));
        }
        catch
        {
            // Best-effort cleanup.
        }
        lifetime.Dispose();
    }

    private async Task AcceptLoopAsync()
    {
        while (!lifetime.IsCancellationRequested)
        {
            TcpClient client;
            try
            {
                client = await listener.AcceptTcpClientAsync(lifetime.Token);
            }
            catch
            {
                break;
            }

            _ = Task.Run(() => HandleAsync(client));
        }
    }

    private async Task HandleAsync(TcpClient client)
    {
        using (client)
        {
            try
            {
                var stream = client.GetStream();
                var buffer = new byte[8192];
                using var request = new MemoryStream();
                var headerEnd = -1;
                while (headerEnd < 0)
                {
                    var read = await stream.ReadAsync(buffer);
                    if (read <= 0)
                    {
                        return;
                    }
                    request.Write(buffer, 0, read);
                    headerEnd = FindHeaderEnd(request.GetBuffer(), (int)request.Length);
                }

                var headerText = Encoding.ASCII.GetString(request.GetBuffer(), 0, headerEnd);
                var contentLength = 0;
                foreach (var line in headerText.Split("\r\n"))
                {
                    if (line.StartsWith("Content-Length:", StringComparison.OrdinalIgnoreCase)
                        && int.TryParse(line["Content-Length:".Length..].Trim(), out var parsed))
                    {
                        contentLength = parsed;
                    }
                }

                var bodyStart = headerEnd + 4;
                while (request.Length - bodyStart < contentLength)
                {
                    var read = await stream.ReadAsync(buffer);
                    if (read <= 0)
                    {
                        break;
                    }
                    request.Write(buffer, 0, read);
                }

                Interlocked.Increment(ref requests);
                (int Status, string Reason, string Body) response;
                lock (gate)
                {
                    response = responses.Count > 0 ? responses.Dequeue() : (500, "Error", "unexpected request");
                }

                var bodyBytes = Encoding.UTF8.GetBytes(response.Body);
                var headers = $"HTTP/1.1 {response.Status} {response.Reason}\r\n"
                    + "Content-Type: application/json\r\n"
                    + $"Content-Length: {bodyBytes.Length}\r\n"
                    + "Connection: close\r\n\r\n";
                await stream.WriteAsync(Encoding.ASCII.GetBytes(headers));
                await stream.WriteAsync(bodyBytes);
                await stream.FlushAsync();
            }
            catch
            {
                // Test server errors surface as failed assertions in the client.
            }
        }
    }

    private static int FindHeaderEnd(byte[] buffer, int length)
    {
        for (var i = 0; i + 3 < length; i++)
        {
            if (buffer[i] == '\r' && buffer[i + 1] == '\n' && buffer[i + 2] == '\r' && buffer[i + 3] == '\n')
            {
                return i;
            }
        }

        return -1;
    }
}

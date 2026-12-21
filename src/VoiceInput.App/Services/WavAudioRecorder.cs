using System.Buffers.Binary;
using NAudio.Wave;
using VoiceInput.Localization;

namespace VoiceInput.App.Services;

public sealed class WavAudioRecorder : IDisposable
{
    private enum RecorderState
    {
        Idle,
        Starting,
        Recording,
        Stopping,
    }

    private readonly string tempDirectory;
    private readonly int deviceNumber;
    private WaveInEvent? waveIn;
    private WaveFileWriter? writer;
    private string? currentPath;
    private RecorderState state = RecorderState.Idle;
    private float smoothedLevel;

    public WavAudioRecorder(int deviceNumber = 0)
    {
        tempDirectory = DefaultTempDirectory();
        Directory.CreateDirectory(tempDirectory);
        CleanupStaleRecordings(tempDirectory);
        this.deviceNumber = deviceNumber;
    }

    public string? CurrentPath => currentPath;

    public bool IsRecording => state is RecorderState.Recording or RecorderState.Stopping;

    public event Action<float>? AudioLevelChanged;

    public Task StartAsync()
    {
        if (state != RecorderState.Idle)
        {
            throw new InvalidOperationException(LocalizationService.Get("RecorderAlreadyActive"));
        }

        if (WaveIn.DeviceCount <= 0)
        {
            throw new InvalidOperationException(LocalizationService.Get("MicNotFound"));
        }

        if (deviceNumber < 0 || deviceNumber >= WaveIn.DeviceCount)
        {
            throw new InvalidOperationException(
                LocalizationService.Format("MicInvalid", deviceNumber, WaveIn.DeviceCount));
        }

        currentPath = Path.Combine(tempDirectory, $"voice-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}.wav");
        state = RecorderState.Starting;
        try
        {
            Directory.CreateDirectory(tempDirectory);
            waveIn = new WaveInEvent
            {
                DeviceNumber = deviceNumber,
                WaveFormat = new WaveFormat(16_000, 16, 1),
                BufferMilliseconds = 50,
            };
            writer = new WaveFileWriter(currentPath, waveIn.WaveFormat);
            waveIn.DataAvailable += OnDataAvailable;
            waveIn.RecordingStopped += OnRecordingStopped;
            waveIn.StartRecording();
            smoothedLevel = 0;
            state = RecorderState.Recording;
            return Task.CompletedTask;
        }
        catch (Exception error)
        {
            ResetAfterFailedStart();
            if (error is IOException or UnauthorizedAccessException)
            {
                throw new InvalidOperationException(
                    LocalizationService.Format("RecorderStorageFailed", error.Message),
                    error);
            }

            throw;
        }
    }

    public Task<string> StopAsync()
    {
        if (state != RecorderState.Recording || waveIn is null || currentPath is null)
        {
            throw new InvalidOperationException(LocalizationService.Get("RecorderNotActive"));
        }

        state = RecorderState.Stopping;
        var activeWaveIn = waveIn;
        var outputPath = currentPath;
        var completion = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        void Handler(object? sender, StoppedEventArgs args)
        {
            activeWaveIn.RecordingStopped -= Handler;
            if (args.Exception is not null)
            {
                completion.TrySetException(args.Exception);
            }
            else
            {
                completion.TrySetResult(outputPath);
            }
        }

        activeWaveIn.RecordingStopped += Handler;
        try
        {
            activeWaveIn.StopRecording();
        }
        catch (Exception error)
        {
            activeWaveIn.RecordingStopped -= Handler;
            ResetAfterStopFailure(activeWaveIn);
            completion.TrySetException(error);
        }

        return completion.Task;
    }

    public static IReadOnlyList<string> ListDevices()
    {
        var devices = new List<string>();
        for (var i = 0; i < WaveIn.DeviceCount; i++)
        {
            var caps = WaveIn.GetCapabilities(i);
            devices.Add($"{i}: {caps.ProductName}");
        }

        return devices;
    }

    public static void CleanupStaleRecordings(string? directory = null)
    {
        var targetDirectory = directory ?? DefaultTempDirectory();
        if (!Directory.Exists(targetDirectory))
        {
            return;
        }

        var cutoff = DateTime.UtcNow.AddDays(-1);
        foreach (var path in Directory.EnumerateFiles(targetDirectory, "voice-*.wav"))
        {
            try
            {
                if (File.GetLastWriteTimeUtc(path) < cutoff)
                {
                    File.Delete(path);
                }
            }
            catch
            {
                // A locked or inaccessible stale file can be retried on the next launch.
            }
        }
    }

    public void DeleteCurrentFile()
    {
        if (currentPath is { } path)
        {
            TryDeleteFile(path);
            currentPath = null;
        }
    }

    public void Dispose()
    {
        var activeWaveIn = waveIn;
        waveIn = null;
        if (activeWaveIn is not null)
        {
            activeWaveIn.DataAvailable -= OnDataAvailable;
            activeWaveIn.RecordingStopped -= OnRecordingStopped;
            try
            {
                activeWaveIn.StopRecording();
            }
            catch
            {
                // Best-effort shutdown.
            }
            try
            {
                activeWaveIn.Dispose();
            }
            catch
            {
                // Best-effort shutdown.
            }
        }

        var activeWriter = writer;
        writer = null;
        try
        {
            activeWriter?.Dispose();
        }
        catch
        {
            // Best-effort shutdown.
        }
        currentPath = null;
        state = RecorderState.Idle;
        smoothedLevel = 0;
        GC.SuppressFinalize(this);
    }

    private static string DefaultTempDirectory() =>
        Path.Combine(AppConfig.DirectoryPath, "tmp");

    private void ResetAfterFailedStart()
    {
        var failedWaveIn = waveIn;
        waveIn = null;
        var failedWriter = writer;
        writer = null;
        var failedPath = currentPath;
        currentPath = null;

        if (failedWaveIn is not null)
        {
            failedWaveIn.DataAvailable -= OnDataAvailable;
            failedWaveIn.RecordingStopped -= OnRecordingStopped;
            try
            {
                failedWaveIn.StopRecording();
            }
            catch
            {
                // Start failed before recording became active.
            }
            try
            {
                failedWaveIn.Dispose();
            }
            catch
            {
                // Best-effort cleanup.
            }
        }

        try
        {
            failedWriter?.Dispose();
        }
        catch
        {
            // Best-effort cleanup.
        }

        state = RecorderState.Idle;
        smoothedLevel = 0;
        if (failedPath is not null)
        {
            TryDeleteFile(failedPath);
        }
    }

    private void ResetAfterStopFailure(WaveInEvent activeWaveIn)
    {
        activeWaveIn.DataAvailable -= OnDataAvailable;
        activeWaveIn.RecordingStopped -= OnRecordingStopped;
        try
        {
            activeWaveIn.Dispose();
        }
        catch
        {
            // Best-effort cleanup.
        }

        if (ReferenceEquals(waveIn, activeWaveIn))
        {
            waveIn = null;
        }

        var activeWriter = writer;
        writer = null;
        try
        {
            activeWriter?.Dispose();
        }
        catch
        {
            // Best-effort cleanup.
        }

        smoothedLevel = 0;
        state = RecorderState.Idle;
        var failedPath = currentPath;
        currentPath = null;
        if (failedPath is not null)
        {
            TryDeleteFile(failedPath);
        }
    }

    private static void TryDeleteFile(string path)
    {
        try
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
        catch
        {
            // A locked or inaccessible file is retried by stale cleanup on the next launch.
        }
    }

    private void OnDataAvailable(object? sender, WaveInEventArgs args)
    {
        writer?.Write(args.Buffer, 0, args.BytesRecorded);

        double sum = 0;
        var samples = args.BytesRecorded / 2;
        for (var offset = 0; offset + 1 < args.BytesRecorded; offset += 2)
        {
            var sample = BinaryPrimitives.ReadInt16LittleEndian(args.Buffer.AsSpan(offset, 2));
            var normalized = sample / 32768f;
            sum += normalized * normalized;
        }

        if (samples > 0)
        {
            var rms = (float)Math.Sqrt(sum / samples);
            var responsiveLevel = Math.Clamp((rms - 0.004f) * 9f, 0f, 1f);
            smoothedLevel = Math.Max(responsiveLevel, smoothedLevel * 0.72f);
            AudioLevelChanged?.Invoke(smoothedLevel);
        }
    }

    private void OnRecordingStopped(object? sender, StoppedEventArgs args)
    {
        var stoppedWaveIn = sender as WaveInEvent ?? waveIn;
        if (stoppedWaveIn is not null)
        {
            stoppedWaveIn.DataAvailable -= OnDataAvailable;
            stoppedWaveIn.RecordingStopped -= OnRecordingStopped;
            try
            {
                stoppedWaveIn.Dispose();
            }
            catch
            {
                // Best-effort cleanup.
            }
        }

        if (ReferenceEquals(waveIn, stoppedWaveIn))
        {
            waveIn = null;
        }

        var activeWriter = writer;
        writer = null;
        try
        {
            activeWriter?.Dispose();
        }
        catch
        {
            // Best-effort cleanup.
        }

        smoothedLevel = 0;
        if (state is RecorderState.Recording or RecorderState.Stopping)
        {
            state = RecorderState.Idle;
        }
        AudioLevelChanged?.Invoke(0);
    }
}

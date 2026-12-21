using VoiceInput.Localization;
using VoiceInput.Core.Recognition;
using VoiceInput.Core.Text;
using VoiceInput.Protocol;

namespace VoiceInput.Core.Capsule;

public sealed class CapsuleController
{
    private readonly CancellationTokenSource lifetime = new();
    private readonly object cancellationGate = new();
    private CancellationTokenSource? activeTranscription;
    private IRecognitionEngine recognitionEngine;
    private CapsuleSnapshot snapshot = new(CapsuleState.Idle, LocalizationService.Get("CapsuleIdle"));

    public CapsuleController(IRecognitionEngine recognitionEngine)
    {
        this.recognitionEngine = recognitionEngine ?? throw new ArgumentNullException(nameof(recognitionEngine));
    }

    public event EventHandler<CapsuleSnapshot>? SnapshotChanged;

    public CapsuleSnapshot Snapshot => snapshot;

    public void UpdateRecognitionEngine(IRecognitionEngine engine)
    {
        recognitionEngine = engine ?? throw new ArgumentNullException(nameof(engine));
    }

    public void StartRecording()
    {
        Publish(new CapsuleSnapshot(CapsuleState.Recording, LocalizationService.Get("CapsuleRecording")));
    }

    public async Task StopAndTranscribeAsync(string audioPath)
    {
        Publish(new CapsuleSnapshot(CapsuleState.Transcribing, LocalizationService.Get("CapsuleTranscribing")));
        using var requestCancellation = CancellationTokenSource.CreateLinkedTokenSource(lifetime.Token);
        lock (cancellationGate)
        {
            activeTranscription = requestCancellation;
        }

        try
        {
            var result = await recognitionEngine.TranscribeAsync(
                audioPath,
                new RecognitionOptions(),
                requestCancellation.Token);

            var processed = TextPostProcessor.Process(result.Text);
            Publish(new CapsuleSnapshot(CapsuleState.Ready, LocalizationService.Get("CapsuleReady"), processed));
        }
        catch (OperationCanceledException) when (requestCancellation.IsCancellationRequested)
        {
            if (snapshot.State == CapsuleState.Transcribing)
            {
                Reset();
            }
        }
        catch (Exception error)
        {
            Publish(new CapsuleSnapshot(CapsuleState.Error, ToDisplayError(error)));
        }
        finally
        {
            lock (cancellationGate)
            {
                if (ReferenceEquals(activeTranscription, requestCancellation))
                {
                    activeTranscription = null;
                }
            }
        }
    }

    public bool CancelTranscription()
    {
        CancellationTokenSource? cancellation;
        lock (cancellationGate)
        {
            cancellation = activeTranscription;
        }

        if (cancellation is null)
        {
            return false;
        }

        cancellation.Cancel();
        return true;
    }

    public void RefreshLanguage()
    {
        var state = snapshot.State;
        var message = state switch
        {
            CapsuleState.Recording => LocalizationService.Get("CapsuleRecording"),
            CapsuleState.Transcribing => LocalizationService.Get("CapsuleTranscribing"),
            CapsuleState.Ready => LocalizationService.Get("CapsuleReady"),
            CapsuleState.Error => LocalizationService.Get("CapsuleError"),
            _ => LocalizationService.Get("CapsuleIdle"),
        };

        Publish(snapshot with { Message = message });
    }

    public void Reset() => Publish(new CapsuleSnapshot(CapsuleState.Idle, LocalizationService.Get("CapsuleIdle")));

    private void Publish(CapsuleSnapshot next)
    {
        snapshot = next;
        SnapshotChanged?.Invoke(this, next);
    }

    private static string ToDisplayError(Exception error)
    {
        var message = error.Message
            .Replace("\r", " ")
            .Replace("\n", " ")
            .Trim();
        if (message.Contains("transcribe request failed", StringComparison.OrdinalIgnoreCase)
            || message.Contains("backend-api/transcribe", StringComparison.OrdinalIgnoreCase))
        {
            return LocalizationService.Get("RecognitionLoginExpired");
        }

        if (string.IsNullOrWhiteSpace(message))
        {
            return LocalizationService.Get("RecognitionFailed");
        }

        return message.Length > 80 ? message[..80] + "..." : message;
    }
}

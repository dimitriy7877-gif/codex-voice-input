using System.Text;
using System.Text.RegularExpressions;
using VoiceInput.Localization;
using VoiceInput.Core.Recognition;
using VoiceInput.Core.Text;
using VoiceInput.Protocol;

namespace VoiceInput.Core.Capsule;

public sealed class CapsuleController
{
    private static readonly Regex ProxyCredentialsPattern = new(@"://[^/\s@]+@", RegexOptions.Compiled);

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

    public event Action<string>? Diagnostic;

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
            Diagnostic?.Invoke(DescribeError(error));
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
        if (error is RecognitionException recognition)
        {
            return recognition.Kind switch
            {
                RecognitionErrorKind.LoginExpired => LocalizationService.Get("RecognitionLoginExpired"),
                RecognitionErrorKind.AccessDenied => LocalizationService.Get(
                    recognition.IsRegionRestricted ? "RecognitionRegionBlocked" : "RecognitionAccessDenied"),
                RecognitionErrorKind.RateLimited => LocalizationService.Get("RecognitionRateLimited"),
                RecognitionErrorKind.HttpError when recognition.StatusCode is { } status =>
                    LocalizationService.Format("RecognitionHttpFailed", (int)status),
                RecognitionErrorKind.Network => LocalizationService.Get("RecognitionNetworkFailed"),
                RecognitionErrorKind.AuthFileMissing => LocalizationService.Get("RecognitionAuthFileNotFound"),
                RecognitionErrorKind.AuthFileInvalid => LocalizationService.Get("RecognitionAuthFileInvalid"),
                RecognitionErrorKind.NoAccessToken => LocalizationService.Get("RecognitionNoAccessToken"),
                RecognitionErrorKind.LoginInProgress => LocalizationService.Get("RecognitionLoginInProgress"),
                RecognitionErrorKind.InvalidResponse => LocalizationService.Format(
                    "RecognitionInvalidJson", Clip(recognition.ResponseBody ?? string.Empty, 200)),
                RecognitionErrorKind.NoSpeech => LocalizationService.Get("RecognitionNoText"),
                RecognitionErrorKind.AudioMissing => LocalizationService.Get("RecognitionAudioNotFound"),
                RecognitionErrorKind.AudioEmpty => LocalizationService.Get("RecognitionAudioEmpty"),
                _ => LocalizationService.Get("RecognitionFailed"),
            };
        }

        var message = error.Message
            .Replace("\r", " ")
            .Replace("\n", " ")
            .Trim();
        if (string.IsNullOrWhiteSpace(message))
        {
            return LocalizationService.Get("RecognitionFailed");
        }

        return message.Length > 80 ? message[..80] + "..." : message;
    }

    private static string DescribeError(Exception error)
    {
        var builder = new StringBuilder("Recognition failed:");
        var first = true;
        for (Exception? current = error; current is not null; current = current.InnerException)
        {
            if (!first)
            {
                builder.Append(" <- ");
            }

            builder.Append(current.GetType().Name).Append(": ").Append(Sanitize(current.Message));
            first = false;
        }

        if (error is RecognitionException recognition)
        {
            builder.Append($" [kind={recognition.Kind}");
            if (recognition.StatusCode is { } status)
            {
                builder.Append($", status={(int)status}");
            }
            if (!string.IsNullOrWhiteSpace(recognition.RequestHost))
            {
                builder.Append($", host={recognition.RequestHost}");
            }
            if (!string.IsNullOrWhiteSpace(recognition.ProxySource))
            {
                builder.Append($", proxy={recognition.ProxySource}");
            }
            if (!string.IsNullOrWhiteSpace(recognition.Detail)
                && !string.Equals(recognition.Detail, error.Message, StringComparison.Ordinal))
            {
                builder.Append($", detail={Clip(recognition.Detail, 300)}");
            }
            if (!string.IsNullOrWhiteSpace(recognition.ResponseBody))
            {
                builder.Append($", body={Clip(recognition.ResponseBody, 300)}");
            }
            builder.Append(']');
        }

        return builder.ToString();
    }

    private static string Sanitize(string value) =>
        ProxyCredentialsPattern.Replace(Clip(value, 400), "://***@");

    private static string Clip(string value, int maxLength)
    {
        value = value.Replace("\r", " ").Replace("\n", " ").Trim();
        return value.Length > maxLength ? value[..maxLength] + "..." : value;
    }
}

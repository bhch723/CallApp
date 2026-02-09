namespace CallApp.Services;

public class MediaShareService : IMediaShareService
{
    private const int MaxRetries = 3;

    public async Task<string> ShareMediaWithRetryAsync()
    {
        for (var attempt = 1; attempt <= MaxRetries; attempt++)
        {
            var success = await SimulateUploadAsync(attempt);
            if (success)
            {
                return $"Media shared successfully after {attempt} attempt(s).";
            }
        }

        return "Media sharing failed after retries.";
    }

    private static Task<bool> SimulateUploadAsync(int attempt)
    {
        var success = attempt >= 2;
        return Task.FromResult(success);
    }
}

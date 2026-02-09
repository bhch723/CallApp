namespace CallApp.Services;

public interface IMediaShareService
{
    Task<string> ShareMediaWithRetryAsync();
}

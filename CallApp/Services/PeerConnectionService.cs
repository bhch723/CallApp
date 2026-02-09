using CallApp.Models;

namespace CallApp.Services;

public class PeerConnectionService : IPeerConnectionService
{
    public Task<string> StartCallAsync(CallType callType)
    {
        var sessionId = $"P2P-{callType}-{Guid.NewGuid():N}";
        return Task.FromResult(sessionId);
    }
}

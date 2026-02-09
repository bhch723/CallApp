using CallApp.Models;

namespace CallApp.Services;

public interface IPeerConnectionService
{
    Task<string> StartCallAsync(CallType callType);
}

namespace CallApp.Services;

public class FirebaseAuthService : IFirebaseAuthService
{
    public Task<string?> RequestPhoneNumberAsync()
    {
        return Task.FromResult<string?>("+1 555 0100");
    }

    public Task<bool> VerifyPhoneNumberAsync(string phoneNumber)
    {
        var isValid = !string.IsNullOrWhiteSpace(phoneNumber);
        return Task.FromResult(isValid);
    }
}

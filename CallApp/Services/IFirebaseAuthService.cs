namespace CallApp.Services;

public interface IFirebaseAuthService
{
    Task<string?> RequestPhoneNumberAsync();
    Task<bool> VerifyPhoneNumberAsync(string phoneNumber);
}

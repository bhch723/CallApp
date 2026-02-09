using System.Windows.Input;
using CallApp.Models;
using CallApp.Services;

namespace CallApp.ViewModels;

public class MainViewModel
{
    private readonly IFirebaseAuthService _firebaseAuthService;
    private readonly IContactsService _contactsService;
    private readonly IPeerConnectionService _peerConnectionService;
    private readonly IMediaShareService _mediaShareService;

    public MainViewModel(
        IFirebaseAuthService firebaseAuthService,
        IContactsService contactsService,
        IPeerConnectionService peerConnectionService,
        IMediaShareService mediaShareService)
    {
        _firebaseAuthService = firebaseAuthService;
        _contactsService = contactsService;
        _peerConnectionService = peerConnectionService;
        _mediaShareService = mediaShareService;

        StartPhoneAuthCommand = new Command(async () => await StartPhoneAuthAsync());
        PickContactCommand = new Command(async () => await PickContactAsync());
        StartAudioCallCommand = new Command(async () => await StartCallAsync(CallType.Audio));
        StartVideoCallCommand = new Command(async () => await StartCallAsync(CallType.Video));
        ShareMediaCommand = new Command(async () => await ShareMediaAsync());
    }

    public ICommand StartPhoneAuthCommand { get; }
    public ICommand PickContactCommand { get; }
    public ICommand StartAudioCallCommand { get; }
    public ICommand StartVideoCallCommand { get; }
    public ICommand ShareMediaCommand { get; }

    private async Task StartPhoneAuthAsync()
    {
        var phoneNumber = await _firebaseAuthService.RequestPhoneNumberAsync();
        if (string.IsNullOrWhiteSpace(phoneNumber))
        {
            await ShowAlertAsync("Phone Verification", "Enter a phone number to continue.");
            return;
        }

        var verified = await _firebaseAuthService.VerifyPhoneNumberAsync(phoneNumber);
        await ShowAlertAsync(
            "Phone Verification",
            verified ? "Phone number verified with Firebase." : "Verification failed.");
    }

    private async Task PickContactAsync()
    {
        var contact = await _contactsService.PickContactAsync();
        if (contact is null)
        {
            await ShowAlertAsync("Contacts", "No contact selected.");
            return;
        }

        await ShowAlertAsync("Contacts", $"Selected {contact.DisplayName} ({contact.PhoneNumber}).");
    }

    private async Task StartCallAsync(CallType callType)
    {
        var sessionId = await _peerConnectionService.StartCallAsync(callType);
        await ShowAlertAsync("Peer Call", $"Started {callType} session {sessionId}.");
    }

    private async Task ShareMediaAsync()
    {
        var result = await _mediaShareService.ShareMediaWithRetryAsync();
        await ShowAlertAsync("Media Sharing", result);
    }

    private static Task ShowAlertAsync(string title, string message)
    {
        return Application.Current?.MainPage?.DisplayAlert(title, message, "OK") ?? Task.CompletedTask;
    }
}

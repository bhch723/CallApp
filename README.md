# CallApp

Peer-to-peer call and messaging app built with .NET MAUI. The project targets Android, iOS, Mac Catalyst, and Windows with a single codebase.

## Features (scaffold)
- Phone number authentication flow (Firebase placeholder).
- Peer-to-peer audio and video calls (WebRTC placeholder).
- Contact picker workflow.
- Media sharing pipeline with retry logic for image, audio, and video payloads.

## Getting started
1. Open `CallApp.sln` in Visual Studio 2022/2024 with the .NET MAUI workload installed.
2. Replace the stub services in `CallApp/Services` with concrete Firebase Auth, Firestore/Realtime Database, and WebRTC integrations.
3. Add Firebase configuration files:
   - `google-services.json` for Android.
   - `GoogleService-Info.plist` for iOS/macOS.

## Next steps
- Wire Firebase Authentication (phone provider) in `FirebaseAuthService`.
- Add signaling over Firebase (Firestore/Realtime DB) for peer-to-peer sessions.
- Replace `PeerConnectionService` with a WebRTC implementation per platform.
- Connect `ContactsService` to the platform contact APIs with permissions.
- Build a media upload service with retry policies (exponential backoff).

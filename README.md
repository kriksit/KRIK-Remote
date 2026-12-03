# KRIK-Remote

A transparent, consent-first Windows remote-support prototype.

## Current build
The current version is a **local-only demo UI**. When the user manually starts the application, a clearly branded Windows-style permission window appears immediately, with **Allow** and **Deny** choices. If the user denies, the application exits without starting a session. If the user allows, the local demo window opens with a visible status and activity log.

The dialog is an application window, not a Windows security prompt. This build does not connect to another computer, capture the screen or input, transfer files, run commands, or create a network service. No hidden startup or background launch is installed.

## Build
Requires Windows and .NET 8 SDK:

```powershell
dotnet build src/KrikRemote/KrikRemote.csproj -c Release
dotnet publish src/KrikRemote/KrikRemote.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o artifacts/KRIK-Remote
```

A GitHub Actions workflow builds the project on pushes and pull requests to `main`. Download the artifact from the completed workflow run.

## Test
See [the manual test plan](docs/TEST_PLAN.md) for launch, consent, denial, and shutdown checks.

## Safety
Every future support session must be explicitly approved by the person at the Windows device, visibly indicated throughout, and immediately revocable. See [SECURITY.md](SECURITY.md) and [the session design](docs/CONSENT_AND_SESSION_DESIGN.md).

# KRIK-Remote

A transparent, consent-first Windows remote-support prototype.

## Current build
The initial version is a **local-only demo UI**. It demonstrates explicit local consent, a visible session status, a local activity log, immediate session termination, and immediate termination when consent is withdrawn. It does not connect to another computer, capture remote input, transfer files, or run a network service.

## Build
Requires Windows and .NET 8 SDK:

```powershell
dotnet build src/KrikRemote/KrikRemote.csproj -c Release
dotnet publish src/KrikRemote/KrikRemote.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o artifacts/KRIK-Remote
```

A GitHub Actions workflow builds the project on pushes and pull requests to `main`. Download the artifact from the completed workflow run.

## Test
See [the manual test plan](docs/TEST_PLAN.md) for launch, consent, revocation, and shutdown checks.

## Safety
Every future support session must be explicitly approved by the person at the Windows device, visibly indicated throughout, and immediately revocable. See [SECURITY.md](SECURITY.md) and [the session design](docs/CONSENT_AND_SESSION_DESIGN.md).
